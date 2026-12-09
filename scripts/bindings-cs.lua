local codegen = require "codegen"
local idl = codegen.idl "bgfx.idl"

local all_types = {}
for _, typ in ipairs(idl.types) do
	all_types[typ.name] = typ
end


-- A struct the IDL declares with no members is an opaque handle: bgfx hands out a pointer
-- and never exposes the layout. Represent it as a value type carrying that pointer, the
-- way the other handles work, rather than as a pointer to an empty struct.
local function is_opaque(typename)
	local typ = all_types[typename]
	return typ ~= nil and typ.struct ~= nil and #typ.struct == 0
end

-- An interface the application implements, CallbackI or bx::AllocatorI, with its virtual
-- functions in the order of the C vtbl, or nil when the IDL describes none of them.
local function vfuncs_of(name)
	local vfuncs = {}
	for _, func in ipairs(idl.vfuncs) do
		if func.class == name then
			vfuncs[#vfuncs+1] = func
		end
	end
	return vfuncs
end

local function interface_of(fulltype)
	local name = fulltype:match "^(.-)%s*%*$"
	local iface = name and idl.interfaces[name]
	if iface ~= nil and #vfuncs_of(iface.name) > 0 then
		return iface
	end
	return nil
end

-- C# names it as a class it derives from: without its namespace or the I, Callback.
local function interface_class(iface)
	return ((iface.name:match "([%w_]+)$"):gsub("I$", ""))
end
-- The file for .NET Framework 4.7.2, netstandard2.0 and C# 7.3.
local netfx_template = [[
/*
 * Copyright 2011-2026 Branimir Karadzic. All rights reserved.
 * License: https://github.com/bkaradzic/bgfx/blob/master/LICENSE
 */

/*
 *
 * AUTO GENERATED! DO NOT EDIT!
 *
$header
 *
 */

using System;
using System.Runtime.InteropServices;

namespace Bgfx
{
$types

/// <summary>
/// The bgfx API: the functions C++ declares in namespace `bgfx`, under their C++ names.
/// </summary>
public static partial class bgfx
{
	// A string bgfx returns: UTF-8, NUL terminated, and bgfx's to keep.
	internal static unsafe string Utf8ToString(IntPtr ptr)
	{
		if (ptr == IntPtr.Zero)
		{
			return null;
		}

		byte* str = (byte*)ptr;
		int len = 0;
		while (str[len] != 0)
		{
			++len;
		}

		return System.Text.Encoding.UTF8.GetString(str, len);
	}

	// A string bgfx passes that it never changes or frees, a source file's path: decoded the first
	// time, and kept, as there are only so many.
	internal static string LiteralToString(IntPtr ptr)
		=> ptr == IntPtr.Zero ? null : literals.GetOrAdd(ptr, decodeLiteral);

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<IntPtr, string> literals
		= new System.Collections.Concurrent.ConcurrentDictionary<IntPtr, string>();

	private static readonly Func<IntPtr, string> decodeLiteral = Utf8ToString;

	// A span copied into memory bgfx owns, for a function taking `const Memory*`. Unlike a
	// reference, the span only has to live as long as the call. bgfx can't copy nothing, and
	// only asserts so in a debug build.
	internal static unsafe Memory* CopyOf<T>(ReadOnlySpan<T> data, string paramName) where T : unmanaged
	{
		if (data.IsEmpty)
		{
			throw new ArgumentException("bgfx can't copy an empty span.", paramName);
		}

		fixed (T* ptr = data)
		{
			return Native.copy(ptr, checked((uint)((long)data.Length * sizeof(T))));
		}
	}

	// A `printf` format and its va_list as a string, formatted by the C runtime's vsnprintf: C#
	// can't read a va_list. Outside Windows a va_list can be read only once, so a message longer
	// than the buffer is cut short there; on Windows it's formatted again, at its length. With no
	// C runtime to call, it's the format as it is.
	internal static unsafe string FormatVargs(IntPtr format, IntPtr argList)
	{
		const int size = 2048;
		byte* buffer = stackalloc byte[size];
		int len;
		try
		{
			len = Crt.Vsnprintf(buffer, size, format, argList);
			if (len >= size && Crt.Windows)
			{
				byte[] longer = new byte[len + 1];
				fixed (byte* ptr = longer)
				{
					return System.Text.Encoding.UTF8.GetString(ptr, Crt.Vsnprintf(ptr, longer.Length, format, argList));
				}
			}
		}
		catch (DllNotFoundException)
		{
			return Utf8ToString(format);
		}
		catch (EntryPointNotFoundException)
		{
			return Utf8ToString(format);
		}

		return len < 0
			? Utf8ToString(format)
			: System.Text.Encoding.UTF8.GetString(buffer, Math.Min(len, size - 1));
	}

	// C99's vsnprintf, which returns the length it needs, from the C runtime of each platform.
	// A va_list is passed as a pointer on every one of them. The UCRT's vsnprintf is inline in
	// its headers, and calls what it exports with C99's behaviour and no locale.
	private static unsafe class Crt
	{
		internal static readonly bool Windows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
		private static readonly bool MacOS = RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

		private const ulong StandardSnprintfBehavior = 1UL << 1;

		// Not glibc, the C library of Android, musl and the BSDs, once it's been looked for.
		private static bool notGlibc;

		internal static int Vsnprintf(byte* buffer, int size, IntPtr format, IntPtr argList)
		{
			var count = (UIntPtr)(uint)size;
			if (Windows)
			{
				return Ucrt(StandardSnprintfBehavior, buffer, count, format, IntPtr.Zero, argList);
			}
			else if (MacOS)
			{
				return LibSystem(buffer, count, format, argList);
			}
			else if (!notGlibc)
			{
				// not found before it's called, so the va_list is still unread
				try
				{
					return Glibc(buffer, count, format, argList);
				}
				catch (DllNotFoundException)
				{
					notGlibc = true;
				}
			}

			return Libc(buffer, count, format, argList);
		}

		[DllImport("ucrtbase.dll", EntryPoint = "__stdio_common_vsprintf", CallingConvention = CallingConvention.Cdecl)]
		private static extern int Ucrt(ulong options, byte* buffer, UIntPtr count, IntPtr format, IntPtr locale, IntPtr argList);

		[DllImport("/usr/lib/libSystem.dylib", EntryPoint = "vsnprintf", CallingConvention = CallingConvention.Cdecl)]
		private static extern int LibSystem(byte* buffer, UIntPtr count, IntPtr format, IntPtr argList);

		[DllImport("libc.so.6", EntryPoint = "vsnprintf", CallingConvention = CallingConvention.Cdecl)]
		private static extern int Glibc(byte* buffer, UIntPtr count, IntPtr format, IntPtr argList);

		// "libc" is the C library by whatever name it has: the runtime resolves it to libc.so on
		// Android and musl, and libc.so.7 on FreeBSD.
		[DllImport("libc", EntryPoint = "vsnprintf", CallingConvention = CallingConvention.Cdecl)]
		private static extern int Libc(byte* buffer, UIntPtr count, IntPtr format, IntPtr argList);
	}

	$api

	/// <summary>
	/// The C API as declared, for what the API above doesn't offer. Internal, so it stays out
	/// of the public surface of a library built on these bindings, and reachable from the
	/// assembly that compiles them.
	/// </summary>
	internal static unsafe partial class Native
	{
		// UnmanagedType.LPUTF8Str by value, netstandard2.0 and .NET Framework before 4.7
		// don't name it. Marshalling it needs .NET Framework 4.7 or later, or any .NET Core
		// or .NET, and these bindings ask for .NET Framework 4.7.2 (see the top of the file).
		private const UnmanagedType LPUTF8Str = (UnmanagedType)48;

		$funcs
	}
}

$methods
$interfaces
}
]]

-- The file for .NET 10 and C# 14.
local modern_template = [[
/*
 * Copyright 2011-2026 Branimir Karadzic. All rights reserved.
 * License: https://github.com/bkaradzic/bgfx/blob/master/LICENSE
 */

/*
 *
 * AUTO GENERATED! DO NOT EDIT!
 *
$header
 *
 */

#nullable enable

using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Bgfx
{
$types

/// <summary>
/// The bgfx API: the functions C++ declares in namespace `bgfx`, under their C++ names.
/// </summary>
public static partial class bgfx
{
	// A string bgfx returns or passes: UTF-8, NUL terminated, and bgfx's to keep. bgfx never hands
	// out NULL for one, and if it did, it would be the empty string.
	internal static string Utf8ToString(nint ptr)
		=> Marshal.PtrToStringUTF8(ptr) ?? "";

	// A string bgfx passes that it never changes or frees, a source file's path: decoded the first
	// time, and kept, as there are only so many.
	internal static string LiteralToString(nint ptr)
		=> ptr == 0 ? "" : literals.GetOrAdd(ptr, Utf8ToString);

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<nint, string> literals = new();

	// A span copied into memory bgfx owns, for a function taking `const Memory*`. Unlike a
	// reference, the span only has to live as long as the call. bgfx can't copy nothing, and
	// only asserts so in a debug build.
	internal static unsafe Memory* CopyOf<T>(ReadOnlySpan<T> data, string paramName) where T : unmanaged
	{
		if (data.IsEmpty)
		{
			throw new ArgumentException("bgfx can't copy an empty span.", paramName);
		}

		fixed (T* ptr = data)
		{
			return Native.copy(ptr, checked((uint)((long)data.Length * sizeof(T))));
		}
	}

	// A `printf` format and its va_list as a string, formatted by the C runtime's vsnprintf: C#
	// can't read a va_list. Outside Windows a va_list can be read only once, so a message longer
	// than the buffer is cut short there; on Windows it's formatted again, at its length. With no
	// C runtime to call, it's the format as it is.
	[SkipLocalsInit]
	internal static unsafe string FormatVargs(nint format, nint argList)
	{
		const int size = 2048;
		byte* buffer = stackalloc byte[size];
		int len;
		try
		{
			len = Native.Crt.Vsnprintf(buffer, size, format, argList);
			if (len >= size && Native.Crt.Windows)
			{
				byte[] longer = new byte[len + 1];
				fixed (byte* ptr = longer)
				{
					return System.Text.Encoding.UTF8.GetString(ptr, Native.Crt.Vsnprintf(ptr, longer.Length, format, argList));
				}
			}
		}
		catch (DllNotFoundException)
		{
			return Utf8ToString(format);
		}
		catch (EntryPointNotFoundException)
		{
			return Utf8ToString(format);
		}

		return len < 0
			? Utf8ToString(format)
			: System.Text.Encoding.UTF8.GetString(buffer, Math.Min(len, size - 1));
	}

	$api
}

/// <summary>
/// The C API as declared, for what the API in <see cref="bgfx"/> doesn't offer. Internal, so it
/// stays out of the public surface of a library built on these bindings, and reachable from the
/// assembly that compiles them.
/// </summary>
/// <remarks>
/// Not in <see cref="bgfx"/>, as the LibraryImport generator declares the class of every method
/// it implements again, and a type named in lower case is a warning each time it's declared.
/// </remarks>
internal static unsafe partial class Native
{
	// bgfx_dllname.cs's, or the application's own.
	private const string DllName = bgfx.DllName;

	$funcs

	// C99's vsnprintf, which returns the length it needs, from the C runtime of each platform.
	// A va_list is passed as a pointer on every one of them. The UCRT's vsnprintf is inline in
	// its headers, and calls what it exports with C99's behaviour and no locale.
	internal static unsafe partial class Crt
	{
		internal static readonly bool Windows = OperatingSystem.IsWindows();
		private static readonly bool MacOS = OperatingSystem.IsMacOS();

		private const ulong StandardSnprintfBehavior = 1UL << 1;

		// Not glibc, the C library of Android, musl and the BSDs, once it's been looked for.
		private static bool notGlibc;

		internal static int Vsnprintf(byte* buffer, int size, nint format, nint argList)
		{
			var count = (nuint)size;
			if (Windows)
			{
				return Ucrt(StandardSnprintfBehavior, buffer, count, format, 0, argList);
			}
			else if (MacOS)
			{
				return LibSystem(buffer, count, format, argList);
			}
			else if (!notGlibc)
			{
				// not found before it's called, so the va_list is still unread
				try
				{
					return Glibc(buffer, count, format, argList);
				}
				catch (DllNotFoundException)
				{
					notGlibc = true;
				}
			}

			return Libc(buffer, count, format, argList);
		}

		[LibraryImport("ucrtbase.dll", EntryPoint = "__stdio_common_vsprintf")]
		[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
		private static partial int Ucrt(ulong options, byte* buffer, nuint count, nint format, nint locale, nint argList);

		[LibraryImport("/usr/lib/libSystem.dylib", EntryPoint = "vsnprintf")]
		[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
		private static partial int LibSystem(byte* buffer, nuint count, nint format, nint argList);

		[LibraryImport("libc.so.6", EntryPoint = "vsnprintf")]
		[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
		private static partial int Glibc(byte* buffer, nuint count, nint format, nint argList);

		// "libc" is the C library by whatever name it has: the runtime resolves it to libc.so on
		// Android and musl, and libc.so.7 on FreeBSD.
		[LibraryImport("libc", EntryPoint = "vsnprintf")]
		[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
		private static partial int Libc(byte* buffer, nuint count, nint format, nint argList);
	}
}

$methods
$interfaces
}
]]

local csharp_dllname_template = [[
/*
 * Copyright 2011-2026 Branimir Karadzic. All rights reserved.
 * License: https://github.com/bkaradzic/bgfx/blob/master/LICENSE
 */

/*
 *
 * AUTO GENERATED! DO NOT EDIT!
 *
 * Include this file in your build if you want to use the default DllImport
 * names of bgfx.dll and bgfx_debug.dll.  Otherwise, define your own
 * partial class like the below with an internal const DllName for your use.
 *
 */

namespace Bgfx
{
public static partial class bgfx
{
#if DEBUG
	internal const string DllName = "bgfx_debug.dll";
#else
	internal const string DllName = "bgfx.dll";
#endif
}
}
]]

-- What the bindings are written for. By default .NET 10 and C# 14, in bindings/cs/bgfx.cs; with
-- the "netfx" target, .NET Framework 4.7.2, netstandard2.0 and C# 7.3, in bindings/cs/netfx/bgfx.cs.
-- gen.gen sets it.
local netfx = false

-- Who the file is for, under its AUTO GENERATED notice.
local headers = {
	modern = {
		" * Needs .NET 10 or later, and C# 14. netfx/bgfx.cs, generated from the same IDL, is for",
		" * .NET Framework 4.7.2 and later, netstandard2.0, and C# 7.3.",
	},
	netfx = {
		" * Needs .NET Framework 4.7.2 or later, or any .NET Core or .NET, and C# 7.3 or later:",
		" * strings are marshalled as UTF-8, which .NET Framework does from 4.7. On .NET Framework",
		" * and netstandard2.0, Span<T> comes from the System.Memory package. For .NET 10 and C# 14,",
		" * use ../bgfx.cs, generated from the same IDL.",
	},
}

-- A pointer-sized integer, unsigned, and the null pointer as one: for .NET 10 nint, nuint and 0,
-- which C# 7.3 spells IntPtr, UIntPtr and IntPtr.Zero.
local function intptr()
	return netfx and "IntPtr" or "nint"
end

local function uintptr()
	return netfx and "UIntPtr" or "nuint"
end

local function nullptr()
	return netfx and "IntPtr.Zero" or "0"
end

-- For .NET 10, a struct member that doesn't change the struct says so (C# 8), so calling it on
-- a read-only one, an `in` parameter or a readonly field, doesn't copy the struct first.
local function readonly()
	return netfx and "" or "readonly "
end

-- Says what the generator left out of the bindings, where the IDL is something its rules don't
-- make sense of: stopping would stop `genie idl` generating every other binding too.
local function warn(message)
	io.stderr:write("bindings-cs: " .. message .. "\n")
end

local function hasPrefix(str, prefix)
	return prefix == "" or str:sub(1, #prefix) == prefix
end

local function hasSuffix(str, suffix)
	return suffix == "" or str:sub(-#suffix) == suffix
end

local function hasTypePrefix(ctype, prefix)
	return hasPrefix( (ctype:gsub("^const%s+", "") ), prefix)
end

-- IDL comments are prose. `&`, `<` and `>` are legal there and appear in real comments
-- ("nnnc <view name>", `Caps::supported & BGFX_CAPS_VIDEO_DECODE`), but they end up inside
-- an XML doc comment, where they have to be escaped.
local function xml_escape(text)
	return (text:gsub("&", "&amp;"):gsub("<", "&lt;"):gsub(">", "&gt;"))
end

-- IDL prose names things as C++ and C do. Assigned below, once what it looks them up in is.
local csharp_names

-- IDL prose as a doc comment says it: in C# names, and escaped. `context` is the comment the
-- text is part of, its lines or the function it documents, for the names it makes bare ones mean.
local function doc_text(text, context)
	return xml_escape(csharp_names(text, context))
end

-- A `<summary>` of IDL comment lines, or nothing when there are none. Lines the generator
-- writes `as_written`, naming the C macro a value is, keep that name.
local function yield_summary(lines, prefix, as_written)
	if lines == nil or #lines == 0 then
		return
	end

	prefix = prefix or ""
	coroutine.yield(prefix .. "/// <summary>")
	for _, line in ipairs(lines) do
		coroutine.yield(prefix .. "/// " .. (as_written and xml_escape(line) or doc_text(line, lines)))
	end
	coroutine.yield(prefix .. "/// </summary>")
end

-- codegen.lua's, which it keeps to itself.
local function to_underscorecase(name)
	local tmp = {}
	for v in name:gmatch "[_%u][%l%d]*" do
		if v:byte() == 95 then -- '_'
			v = v:sub(2)
		end
		tmp[#tmp+1] = v
	end
	return table.concat(tmp, "_")
end

-- The C macro for a flag, as codegen names it: BGFX_SAMPLER_U_CLAMP.
local function flag_macro(typ, flag)
	return "BGFX_" .. (typ.cname or to_underscorecase(typ.name):upper()) .. "_"
		.. (flag.cname or to_underscorecase(flag.name):upper())
end

-- codegen.lua's too.
local function camelcase_to_underscorecase(name)
	local tmp = {}
	for v in name:gmatch "[%u%d]+%l*" do
		tmp[#tmp+1] = v:lower()
	end
	return table.concat(tmp, "_")
end

-- The C enumerator for an enum value, as codegen names it: BGFX_FATAL_DEBUG_CHECK.
local function enum_macro(typ, item)
	local name = item.cname
	if name == nil then
		name = (typ.underscore and camelcase_to_underscorecase(item.name) or item.name):upper()
	end
	return (typ.cname:match "(.-)_t$"):upper() .. "_" .. name
end

-- bgfx takes strings as UTF-8. `LPStr` would marshal them in the system's ANSI code page on
-- Windows, and as UTF-8 everywhere else. `LPUTF8Str` is a constant the netfx template declares.
-- For .NET 10, a LibraryImport taking a string says how to marshal it, StringMarshalling.Utf8.
local function utf8_string()
	return netfx and "[MarshalAs(LPUTF8Str)] string" or "string"
end

-- Below, and called for a function pointer's arguments.
local convert_type

local function convert_type_0(arg)

	if hasTypePrefix(arg.ctype, "uint64_t") then
		return arg.ctype:gsub("uint64_t", "ulong")
	elseif hasTypePrefix(arg.ctype, "int64_t") then
		return arg.ctype:gsub("int64_t", "long")
	elseif hasTypePrefix(arg.ctype, "uint32_t") then
		return arg.ctype:gsub("uint32_t", "uint")
	elseif hasTypePrefix(arg.ctype, "int32_t") then
		return arg.ctype:gsub("int32_t", "int")
	elseif hasTypePrefix(arg.ctype, "uint16_t") then
		return arg.ctype:gsub("uint16_t", "ushort")
	elseif hasTypePrefix(arg.ctype, "int16_t") then
		return arg.ctype:gsub("int16_t", "short")
	elseif hasTypePrefix(arg.ctype, "bgfx_view_id_t") then
		return arg.ctype:gsub("bgfx_view_id_t", "ushort")
	elseif hasTypePrefix(arg.ctype, "uint8_t") then
		return arg.ctype:gsub("uint8_t", "byte")
	elseif hasTypePrefix(arg.ctype, "uintptr_t") then
		return arg.ctype:gsub("uintptr_t", uintptr())
	elseif arg.ctype == "bgfx_caps_gpu_t" then
	    return arg.ctype:gsub("bgfx_caps_gpu_t", "uint")
	elseif arg.ctype == "const char*" then
		return utf8_string()
	elseif hasPrefix(arg.ctype, "char") then
		return arg.ctype:gsub("char", "byte")
	elseif hasSuffix(arg.fulltype, "Handle") then
		return arg.fulltype
	elseif arg.ctype == "..." then
		return utf8_string() .. " args"
	elseif not netfx and all_types[arg.fulltype] ~= nil and all_types[arg.fulltype].args ~= nil then
		-- a function pointer the IDL declares, ReleaseFn, for .NET 10 typed: what an
		-- UnmanagedCallersOnly method's address is
		local typ, types = all_types[arg.fulltype], {}
		for _, a in ipairs(typ.args) do
			types[#types+1] = convert_type(a)
		end
		types[#types+1] = convert_type(typ.ret)
		return "delegate* unmanaged[Cdecl]<" .. table.concat(types, ", ") .. ">"
	elseif arg.ctype == "va_list"
		or arg.fulltype == "bx::AllocatorI*"
		or arg.fulltype == "CallbackI*"
		or arg.fulltype == "ReleaseFn" then
		return intptr()
	elseif arg.fulltype == "const ViewId*" then
		return "ushort*"
	end

	return arg.fulltype
end

function convert_type(arg)
	local ctype = convert_type_0(arg)
	ctype = ctype:gsub("::Enum", "")
	ctype = ctype:gsub("const ", "")
	ctype = ctype:gsub(" &", "*")
	ctype = ctype:gsub("&", "*")

	if is_opaque(arg.type) then
		ctype = ctype:gsub("%s*%*$", "")
	end

	return ctype
end

local function convert_struct_type(arg)
	local ctype = convert_type(arg)
	if hasTypePrefix(arg.ctype, "bool") then
		ctype = ctype:gsub("bool", "byte")
	end
	return ctype
end

local function convert_ret_type(arg)
	local ctype = convert_type(arg)
	if ctype == utf8_string() then
		return intptr()
	end
	return ctype
end

-- The IDL names arguments without the leading underscore the C and C++ headers give them, and
-- so do the bindings. `arg.name` keeps the underscore: the parsed IDL is shared by every
-- generator `genie idl` runs, so names are converted on the way out instead.
local csKeywords = {"abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator", "out", "override", "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual", "void", "volatile", "while"}

for _, keyword in ipairs(csKeywords) do
	csKeywords[keyword] = true
end

-- The name as documentation spells it: `<param name>` and prose take it without the `@`.
local function doc_name(name)
	return (name:gsub("^_", ""))
end

-- The name as code spells it, escaped where it lands on a keyword: `_enum` is `@enum`.
local function param_name(name)
	name = doc_name(name)
	if csKeywords[name] then
		return "@" .. name
	end

	return name
end

local this_name = param_name("_this")

-- Argument passed by reference: `<attribute?><modifier> <type> <name>`.
local function byref_arg(arg, modifier)
	local ctype = convert_type(arg):gsub("%s*%*$", "")

	local attrib = ""
	if ctype == "bool" then
		-- C `bool` is one byte, default marshalling for a managed `bool` is a 4 byte Win32 `BOOL`.
		attrib = "[MarshalAs(UnmanagedType.I1)] "
	end

	return attrib .. modifier .. " " .. ctype .. " " .. param_name(arg.name)
end

-- Argument in pointer form, which is what every argument used to be generated as.
local function convert_func_arg_ptr(arg)
	local ctype = convert_type(arg)

	-- an array argument is a pointer to its first element, not a value
	if arg.array then
		return ctype .. "* " .. param_name(arg.name)
	end

	-- `...` has no name, its type carries one
	if arg.name == "" then
		return ctype
	end

	return ctype .. " " .. param_name(arg.name)
end

-- Which C# modifier a by-reference argument takes.
local function byref_modifier(arg)
	if arg.out then
		return "out"
	elseif arg.fulltype:match "^const%s" then
		return "in"
	end

	return "ref"
end

-- C++ reference arguments are never null, so they can be passed with the C# `in`, `ref`
-- or `out` modifier instead of a raw pointer, and so can a pointer the IDL marks `single`.
-- Anything else stays a pointer: the IDL doesn't say whether it's optional, or how many
-- elements it points at.
local function convert_func_arg(arg)
	if arg.array or not (arg.ref or arg.single) then
		return convert_func_arg_ptr(arg)
	end

	return byref_arg(arg, byref_modifier(arg))
end



-- A span overload needs to know how many elements the pointer covers. The IDL says so two
-- ways: a fixed size array, or `count` naming the sibling argument that holds the count.
local function span_count(arg)
	return arg.array and arg.array:match "^%[(%d+)%]$"
end

local function span_element(arg)
	local ctype = convert_type(arg):gsub("%s*%*$", "")
	-- a `void*` buffer is counted in bytes
	if ctype == "void" then
		return "byte"
	end

	return ctype
end

local function span_type(arg)
	local elem = span_element(arg)
	if arg.fulltype:match "^const%s" then
		return "ReadOnlySpan<" .. elem .. "> " .. param_name(arg.name)
	end

	return "Span<" .. elem .. "> " .. param_name(arg.name)
end

-- The pointer a span wrapper pins a span argument to.
local function pinned_name(arg)
	return doc_name(arg.name) .. "Ptr"
end

-- For .NET 10, System.Numerics' types for what the IDL says a pointer argument or member points
-- at (`elem`), named as bgfx::UniformType names them: Vector4 for Vec4, Matrix4x4 for Mat4.
-- Matrix4x4 is laid out as bx's matrices are, M11 to M44 in memory order, its translation in
-- M41 to M43, so it's passed as it is. System.Numerics has no 3x3 matrix, for Mat3.
local numerics_types = { Vec4 = "Vector4", Mat4 = "Matrix4x4" }

local function elem_types(arg)
	local types = {}
	if netfx or arg.elem == nil then
		return types
	end
	for _, name in ipairs(type(arg.elem) == "table" and arg.elem or { arg.elem }) do
		types[#types+1] = numerics_types[name]
	end
	return types
end

-- For .NET 10, a fixed size array of floats is a vector: `const float[4]` is Vector4, and
-- `const float[3]` is Vector3.
local function vector_type(arg)
	if netfx or convert_type(arg) ~= "float" then
		return nil
	end
	local num = span_count(arg)
	return num == "4" and "Vector4" or num == "3" and "Vector3" or nil
end

-- What the generic span forms take. A counted pointer to what `elem` says is a span of that,
-- for .NET 10 only, and a fixed size array of floats is a vector there.
local function is_span_arg(arg)
	return (span_count(arg) ~= nil and vector_type(arg) == nil) or (arg.count ~= nil and arg.elem == nil)
end

-- The argument a `count` span supplies, so the wrapper can drop it from its signature.
local function counted_by(func)
	local counts = {}
	for _, arg in ipairs(func.args) do
		if arg.count and arg.elem == nil then
			counts["_" .. arg.count] = arg
		end
	end

	return counts
end


-- An argument the IDL defaults to NULL can be left out entirely when NULL is something a
-- derived form can't pass: a counted buffer, whose count still means something without it,
-- or a `single` pointer, which the primary declaration passes by reference.
local function is_optional(arg)
	return (arg.count or arg.single) and arg.default == "NULL"
end

local function optional_args(func)
	local optional = {}
	for _, arg in ipairs(func.args) do
		if is_optional(arg) then
			optional[arg.name] = arg
		end
	end

	return optional
end

local function has_optional_arg(func)
	return next(optional_args(func)) ~= nil
end
local function has_span_arg(func)
	for _, arg in ipairs(func.args) do
		if is_span_arg(arg) then
			return true
		end
	end

	return false
end
-- How an argument is forwarded from a wrapper to the declaration it calls.
local function forward_arg(arg, counts, pinned)
	local counted = counts and counts[arg.name]
	if counted then
		return string.format("(%s)%s.Length", convert_type(arg), param_name(counted.name))
	elseif pinned and pinned[arg.name] then
		return pinned_name(arg)
	elseif arg.array or not (arg.ref or arg.single) then
		return param_name(arg.name)
	end

	return byref_modifier(arg) .. " " .. param_name(arg.name)
end

-- `_this` is the receiver of a C++ member function, so it's never null and can be passed
-- by reference like any other argument. Not when the struct is opaque though: Encoder has
-- no members in the IDL and is a handle handed out by bgfx_encoder_begin, which returns
-- NULL when the encoder pool is spent.
local function has_byref_this(func)
	if func.this == nil then
		return false
	end

	local typ = all_types[func.this_type.type]
	return typ.struct ~= nil and #typ.struct > 0
end

local function this_arg(func, byref)
	local ctype = func.this_type.type

	if is_opaque(ctype) then
		return ctype .. " " .. this_name
	elseif not byref or not has_byref_this(func) then
		return ctype .. "* " .. this_name
	elseif func.const then
		return "in " .. ctype .. " " .. this_name
	end

	return "ref " .. ctype .. " " .. this_name
end

-- How a wrapper forwards `_this` to the declaration it calls.
local function forward_this(func)
	if has_byref_this(func) then
		return (func.const and "in " or "ref ") .. this_name
	end

	return this_name
end

local function has_arg(func, what)
	for _, arg in ipairs(func.args) do
		if arg[what] then
			return true
		end
	end
	return false
end

local converter = {}
local yield = coroutine.yield

-- IDL prose names arguments the way the C++ header does, `_name`. Spell the function's own
-- arguments the way its parameters are spelled, and leave every other word alone.
local function rename_args(func, text)
	local own = { _this = func.this ~= nil }
	for _, arg in ipairs(func.args) do
		own[arg.name] = true
	end

	return (text:gsub("%f[%w_]_(%w+)%f[^%w_]", function(name)
		if own["_" .. name] then
			return name
		end
	end))
end

-- `aliases` names the parameters an argument is split into beyond the first, each documented
-- as the argument is.
local function yield_doc(func, omit, aliases)
	if func.comments == nil then
		return
	end

	yield("/// <summary>")
	for _, line in ipairs(func.comments) do
		yield("/// " .. doc_text(rename_args(func, line), func))
	end
	yield("/// </summary>")
	yield("///")

	local hasParams = false

	for _, arg in ipairs(func.args) do
		if arg.comment ~= nil and not (omit and omit[arg.name]) then
			local comment = doc_text(rename_args(func, table.concat(arg.comment, " ")), func)

			yield("/// <param name=\"" .. doc_name(arg.name) .. "\">" .. comment .. "</param>")
			for _, alias in ipairs(aliases and aliases[arg.name] or {}) do
				yield("/// <param name=\"" .. alias .. "\">" .. comment .. "</param>")
			end

			hasParams = true
		end
	end

	if hasParams then
		yield("///")
	end
end


-- One IDL comment serves every generated form of a function, so a `Passing NULL` note
-- written for the pointer follows an optional argument onto a span or by-reference form,
-- neither of which can be null. Say which form actually does what.
local function optional_remarks(func, form)
	local names = {}
	for _, arg in ipairs(func.args) do
		if is_optional(arg) and (form == "null"
			or (form == "span" and arg.count)
			or (form == "byref" and arg.single)) then
			names[#names+1] = "<c>" .. doc_name(arg.name) .. "</c>"
		end
	end

	if #names == 0 then
		return nil
	end

	local list = table.concat(names, ", ")
	if form == "span" then
		return "The span's length supplies the count, and always passes a buffer."
			.. " Use the overload without " .. list .. " to pass NULL."
	elseif form == "byref" then
		return "Never passes NULL for " .. list .. "."
			.. " Use the overload without " .. list .. " to pass NULL."
	end

	return "Passes NULL for " .. list .. "."
end

-- A member has one `<remarks>`, whatever there is to say.
local function yield_remarks(sentences)
	if #sentences > 0 then
		yield("/// <remarks>" .. table.concat(sentences, " ") .. "</remarks>")
		yield("///")
	end
end

local function yield_optional_remarks(func, form)
	yield_remarks({ optional_remarks(func, form) })
end
-- For .NET 10 a declaration is a LibraryImport, its marshalling generated when it's compiled
-- rather than when it's first called, which trimming and NativeAOT can see. Everything it passes
-- is blittable but strings and bools, and those say how they're marshalled. Runtime marshalling
-- stays enabled, as DisableRuntimeMarshalling is an assembly's, and these bindings are compiled
-- into the application's own assembly.
local function yield_pinvoke(func, convert, byref)
	local args = {}
	if func.this ~= nil then
		args[1] = this_arg(func, byref)
	end
	for _, arg in ipairs(func.args) do
		local decl = convert(arg)
		-- a bool passed by value marshals as a 4 byte BOOL by default, and a LibraryImport has
		-- no default
		if not netfx and decl:match "^bool " then
			decl = "[MarshalAs(UnmanagedType.I1)] " .. decl
		end
		table.insert(args, decl)
	end

	local params = table.concat(args, ", ")
	if netfx then
		yield("[DllImport(DllName, EntryPoint=\"bgfx_" .. func.cname .. "\", CallingConvention = CallingConvention.Cdecl)]")
	else
		local strings = params:find("%f[%w]string%f[^%w]") and ", StringMarshalling = StringMarshalling.Utf8" or ""
		yield("[LibraryImport(DllName, EntryPoint = \"bgfx_" .. func.cname .. "\"" .. strings .. ")]")
		yield("[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]")
	end

	if func.ret.cpptype == "bool" then
		yield("[return: MarshalAs(UnmanagedType.I1)]")
	end

	local decl = convert_ret_type(func.ret) .. " " .. func.cname .. "(" .. params .. ");"

	-- `unsafe` is only needed by a declaration that actually mentions a pointer
	local unsafe = decl:find("%*") and "unsafe " or ""
	yield("public static " .. (netfx and ("extern " .. unsafe) or (unsafe .. "partial ")) .. decl)
end


-- Span<T> is a ByRefLike type and the marshaller refuses it, so a span overload can't be
-- a DllImport. It's a wrapper that pins and calls the pointer declaration next to it. An
-- argument the IDL names as a span's `count` is dropped: the span already knows it, and
-- two sources of truth can disagree. Slice the span to pass fewer elements.
local function yield_span_overload(func)
	local counts = counted_by(func)
	local args, call, pins = {}, {}, {}

	if func.this ~= nil then
		table.insert(args, this_arg(func, true))
		table.insert(call, forward_this(func))
	end

	local pinned = {}
	for _, arg in ipairs(func.args) do
		if is_span_arg(arg) then
			pinned[arg.name] = true
			table.insert(args, span_type(arg))
			table.insert(pins, string.format("fixed (%s* %s = %s)",
				span_element(arg), pinned_name(arg), param_name(arg.name)))
		elseif not counts[arg.name] then
			table.insert(args, convert_func_arg(arg))
		end
		table.insert(call, forward_arg(arg, counts, pinned))
	end

	local ret = convert_ret_type(func.ret)

	yield("public static unsafe " .. ret .. " " .. func.cname
		.. "(" .. table.concat(args, ", ") .. ")")
	yield("{")

	for _, arg in ipairs(func.args) do
		local fixed = span_count(arg)
		if fixed then
			yield(string.format(
				"\tif (%s.Length < %s) throw new ArgumentException(\"Needs at least %s elements.\", nameof(%s));",
				param_name(arg.name), fixed, fixed, param_name(arg.name)))
		end
	end

	for _, pin in ipairs(pins) do
		yield("\t" .. pin)
	end

	yield(string.format("\t\t%s%s(%s);",
		ret == "void" and "" or "return ", func.cname, table.concat(call, ", ")))
	yield("}")
end

-- Overload that leaves the optional arguments out and passes NULL for them. For a counted
-- buffer the count still carries meaning: bgfx_get_supported_renderers and
-- bgfx_get_shader_uniforms report how many there are without writing any, and
-- bgfx_set_view_order resets that many views to their default order, which no span can
-- express. For a `single` pointer it's NULL without an unsafe context: bgfx_reset leaves
-- the main window untouched, and must, when bgfx_init created no main window.
local function yield_null_overload(func)
	local optional = optional_args(func)
	local args, call = {}, {}

	if func.this ~= nil then
		table.insert(args, this_arg(func, true))
		table.insert(call, forward_this(func))
	end

	for _, arg in ipairs(func.args) do
		if optional[arg.name] then
			table.insert(call, "null")
		else
			table.insert(args, convert_func_arg(arg))
			table.insert(call, forward_arg(arg))
		end
	end

	local ret = convert_ret_type(func.ret)

	yield("public static unsafe " .. ret .. " " .. func.cname
		.. "(" .. table.concat(args, ", ") .. ")")
	yield("{")
	yield(string.format("\t%s%s(%s);",
		ret == "void" and "" or "return ", func.cname, table.concat(call, ", ")))
	yield("}")
end
local gen = {}

-- Runs a converter over every object of one kind, each object's lines separated by a blank
-- line and every line after the first indented by `indent`, which the template supplies for
-- the first.
local function gen_section(objects, convert, indent)
	local tmp = {}
	for _, object in ipairs(objects) do
		local co = coroutine.create(convert)
		local any
		while true do
			local ok, v = coroutine.resume(co, object)
			assert(ok, debug.traceback(co, v))
			if not v then
				break
			end
			table.insert(tmp, v)
			any = true
		end
		if any and tmp[#tmp] ~= "" then
			table.insert(tmp, "")
		end
	end
	return table.concat(tmp, "\n" .. indent)
end

-- Types are declared in the namespace, the API in the bgfx class, and the declarations in
-- the Native class, inside bgfx for netfx, and in the namespace for .NET 10.
local sections = {
	header = function() return table.concat(headers[netfx and "netfx" or "modern"], "\n") end,
	types = function() return gen_section(idl.types, converter.types, "") end,
	funcs = function() return gen_section(idl.funcs, converter.funcs, netfx and "\t\t" or "\t") end,
}

-- The templates and converters are written from the namespace's column, and the namespace is
-- put around them on the way out. For .NET 10 it's file-scoped. A file-scoped namespace needs C#
-- 10, so for netfx, and in bgfx_dllname.cs, which both targets use, everything in the namespace
-- is indented once.
local function namespace_parts(code)
	local head, body, tail = code:match "^(.-\nnamespace Bgfx\n{\n)(.*)(\n}%s*)$"
	assert(head, "No namespace to indent")
	return head, body:gsub("\n+$", ""), tail
end

local function indent_namespace(code)
	local head, body, tail = namespace_parts(code)
	return head .. body:gsub("[^\n]+", "\t%0") .. tail
end

local function file_scoped_namespace(code)
	local head, body = namespace_parts(code)
	return head:gsub("\n{\n$", ";\n\n") .. body .. "\n"
end

-- Starts a run of the generator afresh. Assigned at the end of the file, once what it resets is
-- declared.
local reset

-- The bindings for a target: nil for .NET 10 and C# 14, or "netfx".
function gen.gen(target)
	assert(target == nil or target == "netfx", "No C# target " .. tostring(target))
	netfx = target == "netfx"
	reset()
	local r = (netfx and netfx_template or modern_template):gsub("$(%l+)", function(what)
		return sections[what]()
	end)
	-- indenting blank lines leaves trailing whitespace, and so do empty IDL comment lines
	r = r:gsub("[ \t]+\n", "\n")
	return netfx and indent_namespace(r) or file_scoped_namespace(r)
end

function gen.gen_dllname()
	return indent_namespace(csharp_dllname_template)
end

local combined = { "State", "Stencil", "Buffer", "Texture", "Sampler", "Reset", "SwapChain" }

for _, v in ipairs(combined) do
	combined[v] = {}
end

local lastCombinedFlag

local function FlagBlock(typ)
	local format = "0x%08x"
	local enumType = " : uint"
	if typ.bits == 64 then
		format = "0x%016x"
		enumType = " : ulong"
	elseif typ.bits == 16 then
		format = "0x%04x"
		enumType = " : ushort"
	elseif typ.bits == 8 then
		-- as wide as the flags, so a uint8_t field can be typed with it
		format = "0x%02x"
		enumType = " : byte"
	end

	-- what the IDL says about the flags, or which C macros they are
	local cprefix = "BGFX_" .. (typ.cname or to_underscorecase(typ.name):upper())
	yield_summary(typ.comments or (typ.desc and { typ.desc .. "." })
		or { "`" .. cprefix .. (typ.exclusive and "_*` values." or "_*` flags.") }, nil,
		typ.comments == nil and typ.desc == nil)
	-- values to pick one of, the IDL's `exclusive`, aren't bits to combine: PciId, CubeMap
	if not typ.exclusive then
		yield("[Flags]")
	end
	yield("public enum " .. typ.name .. (typ.exclusive and "" or "Flags") .. enumType)
	yield("{")

	for idx, flag in ipairs(typ.flag) do
		if idx ~= 1 then
			yield("")
		end

		-- a flag the IDL doesn't describe is documented as the C macro it is
		yield_summary(flag.comment or { "`" .. (flag.macro or flag_macro(typ, flag)) .. "`" }, "\t", flag.comment == nil)

		local flagName = flag.name:gsub("_", "")
		yield("\t"
			.. flagName
			.. string.rep(" ", 22 - #(flagName))
			.. " = "
			.. string.format(flag.format or format, flag.value)
			.. ","
			)
	end

	if typ.shift then
		yield("\t"
			.. "Shift"
			.. string.rep(" ", 22 - #("Shift"))
			.. " = "
			.. flag.shift
			)
	end

	-- generate Mask
	if typ.mask then
		yield("\t"
			.. "Mask"
			.. string.rep(" ", 22 - #("Mask"))
			.. " = "
			.. string.format(format, flag.mask)
			)
	end

	yield("}")
end

local function lastCombinedFlagBlock()
	if lastCombinedFlag then
		local typ = combined[lastCombinedFlag]
		if typ then
			FlagBlock(combined[lastCombinedFlag])
			yield("")
		end
		lastCombinedFlag = nil
	end
end

local enum = {}

local function convert_array(member)
	if string.find(member.array, "::") then
		return string.format("[%d]", enum[member.array])
	else
		return member.array
	end
end

-- The C# enum a flag family is declared as, and its underlying type: `Clear` is ClearFlags, a
-- ushort. A family is a flag type, or the prefix combined flag types share, `State` for
-- StateWrite, StateDepthTest and the rest, the way FlagBlock groups them.
local flag_families

local function flag_family(name)
	if flag_families == nil then
		flag_families = {}
		local underlying = { [8] = "byte", [16] = "ushort", [32] = "uint", [64] = "ulong" }
		for _, typ in ipairs(idl.types) do
			if typ.bits ~= nil and typ.flag ~= nil then
				local prefix = typ.name:match "(%u%l+%u%l+)(.*)"
				if not combined[prefix] then
					prefix = typ.name:match "(%u%l+)(.*)"
				end
				local family = combined[prefix] and prefix or typ.name
				flag_families[family] = { enum = family .. (typ.exclusive and "" or "Flags"), ctype = assert(underlying[typ.bits]) }
			end
		end
	end

	return assert(flag_families[name], "No flag family " .. tostring(name))
end

-- A struct the IDL declares inside another, `struct.Limits { namespace = "Init" }`, is declared
-- in the namespace under its own name followed by its parent's: LimitsInit, and GpuCaps for
-- Caps' GPU, an acronym cased as .NET cases one. Publicly nested types aren't idiomatic .NET
-- (CA1034), and Init and Caps each have both a Limits type and a `limits` member.
local function struct_name(typ)
	if typ.namespace == nil then
		return typ.name
	end

	local name = typ.name
	if #name > 2 and name == name:upper() then
		name = name:sub(1, 1) .. name:sub(2):lower()
	end
	return name .. typ.namespace
end

-- The un-nested name of a struct a member is of, keyed by its C name, which unlike the IDL
-- name doesn't depend on where it's declared: Init's and Caps' Limits are both "Limits".
local nested_struct_names

local function nested_struct_name(ctype)
	if nested_struct_names == nil then
		nested_struct_names = {}
		for _, typ in ipairs(idl.types) do
			if typ.struct ~= nil and typ.namespace ~= nil then
				nested_struct_names[typ.cname] = struct_name(typ)
			end
		end
	end

	return nested_struct_names[ctype]
end

-- C# fields are PascalCase: numLayers is NumLayers. A field can share a name with its type,
-- `SwapChain SwapChain`, but not with a type declared in its struct, which is why the IDL's
-- nested structs are declared in the namespace.
local function field_name(name)
	return name:sub(1, 1):upper() .. name:sub(2)
end

-- An array member C# can't declare as it is, stored as a private fixed buffer and read
-- through Get<Member>(index): of structs, which fixed buffers can't hold, stored as a primitive
-- as wide as the struct, which convert_type_0 knows, `uint` for Caps' gpu; of bools, stored as
-- bytes for the reason a bool member is; or of flags, which fixed buffers can't hold as their
-- enum either. Returns the C# type of an element.
local function array_element(member)
	if member.array == nil then
		return nil
	elseif member.ctype == "bool" then
		return "bool"
	elseif member.flags then
		local family = flag_family(member.flags)
		assert(family.ctype == convert_struct_type(member), member.name .. " isn't as wide as " .. family.enum)
		return family.enum
	end
	for _, typ in ipairs(idl.types) do
		if typ.struct ~= nil and typ.cname == member.ctype then
			return struct_name(typ)
		end
	end
	return nil
end

-- The method an array member stored as primitives is read through, a plural made singular:
-- GetFormat for formats.
local function element_getter(member)
	local field = field_name(member.name)
	return "Get" .. (field:match "[^s]s$" and field:sub(1, -2) or field)
end

-- The member of a struct counting how many of an array member are filled in, numGPUs for gpu, if
-- there is one.
local function array_count(typ, member)
	local count
	for _, other in ipairs(typ.struct) do
		if other.name:lower() == "num" .. member.name:lower() .. "s" then
			count = field_name(other.name)
		end
	end
	return count
end

-- Get<Member>(index): caps->GetGpu(0), caps->GetColorSpace(ColorSpace.Hdr10),
-- caps->GetFormat(TextureFormat.RGBA8). An array the IDL sizes by an enum's Count is indexed by
-- the enum, and a plural name is made singular, formats' getter being GetFormat. A struct comes
-- back as a copy, so nothing points into the struct holding the array, which may be on the
-- managed heap.
local function yield_element_getter(typ, member)
	local element = array_element(member)
	local field = field_name(member.name)
	local getter = element_getter(member)
	local is_flags = member.flags ~= nil
	local storage = convert_struct_type(member)
	local length = tonumber(convert_array(member):match "^%[(%d+)%]$")
	if length == nil then
		warn(member.name .. " has no length C# can read, so it has no getter")
		return
	end
	local enum_index = member.array:match "^%[([%w_]+)::Count%]$"
	local at = enum_index and "(int)index" or "index"
	local count = array_count(typ, member)

	yield("\t/// <summary>")
	for _, line in ipairs(member.comment or {}) do
		yield("\t/// " .. doc_text(line, member.comment))
	end
	if element ~= "bool" and not is_flags then
		yield("\t/// The one at <paramref name=\"index\"/>. There's room for " .. length .. (count and
			(", and <see cref=\"" .. count .. "\"/> are filled in.") or "."))
	end
	yield("\t/// </summary>")
	yield("\t/// <param name=\"index\">" .. (enum_index and "Which one." or "Which one, from 0.") .. "</param>")
	yield("\t/// <returns>" .. (element == "bool" and "Whether it holds for <paramref name=\"index\"/>."
		or is_flags and "Its flags." or "A copy of it.") .. "</returns>")
	yield("\t/// <exception cref=\"ArgumentOutOfRangeException\"><paramref name=\"index\"/> isn't less than "
		.. (enum_index and ("<see cref=\"Bgfx." .. enum_index .. ".Count\"/>") or length) .. ".</exception>")
	yield("\tpublic " .. element .. " " .. getter .. "(" .. (enum_index or "int") .. " index)")
	yield("\t{")
	yield("\t\tif ((uint)index >= " .. length .. ")")
	yield("\t\t{")
	yield("\t\t\tthrow new ArgumentOutOfRangeException(nameof(index));")
	yield("\t\t}")
	yield("")
	if element == "bool" then
		yield("\t\treturn " .. field .. "[" .. at .. "] != 0;")
	elseif is_flags then
		yield("\t\treturn (" .. element .. ")" .. field .. "[" .. at .. "];")
	else
		yield("\t\tfixed (" .. storage .. "* items = " .. field .. ")")
		yield("\t\t{")
		yield("\t\t\treturn ((" .. element .. "*)items)[" .. at .. "];")
		yield("\t\t}")
	end
	yield("\t}")
end

local function convert_struct_member(member)
	if member.array then
		return "fixed " .. convert_struct_type(member) .. " " .. field_name(member.name) .. convert_array(member)
	elseif member.flags then
		-- an enum of the same width, so the layout doesn't change
		local family = flag_family(member.flags)
		assert(family.ctype == convert_struct_type(member), member.name .. " isn't as wide as " .. family.enum)
		return family.enum .. " " .. field_name(member.name)
	else
		return (nested_struct_name(member.ctype) or convert_struct_type(member)) .. " " .. field_name(member.name)
	end
end

-- For .NET 10 an array member is a public field of an inline array type (C# 12): a fixed size
-- array of anything, structs, bools and flags included, indexed with a bounds check, and a span
-- without unsafe code. An array sized by an enum's Count is of a type for that enum, which it's
-- indexed by too: TextureFormatArray<T>, caps->Formats[TextureFormat.RGBA8]. Any other is of
-- Array<N><T>, Array4<GpuCaps> for Caps' gpu. The types are generic in what they hold, so arrays
-- of one length share one. A bool array is of bools, and a struct holding one can't be passed
-- by reference through a LibraryImport (SYSLIB1051): only Caps holds one, and bgfx only hands
-- out a pointer to it.
local function inline_array_enum(member)
	return member.array:match "^%[([%w_]+)::Count%]$"
end

local function inline_array_length(member)
	return member.array:match "^%[(%d+)%]$"
end

local function is_inline_array(member)
	return not netfx and member.array ~= nil
		and (inline_array_enum(member) ~= nil or inline_array_length(member) ~= nil)
end

local function inline_array(member)
	local enum = inline_array_enum(member)
	return (enum and (enum .. "Array") or ("Array" .. inline_array_length(member)))
		.. "<" .. (array_element(member) or convert_struct_type(member)) .. ">"
end

-- The enums and lengths the IDL sizes arrays with, and the lengths whose type is declared so
-- far in this run, which is before the first struct with an array of that length.
local inline_array_sizes
local declared_lengths = {}

local function inline_array_enums()
	if inline_array_sizes == nil then
		inline_array_sizes = {}
		for _, typ in ipairs(idl.types) do
			for _, member in ipairs(typ.struct or {}) do
				if member.array ~= nil and inline_array_enum(member) then
					inline_array_sizes[inline_array_enum(member)] = true
				end
			end
		end
	end
	return inline_array_sizes
end

local function yield_inline_array_type(name, length, enum)
	yield("/// <summary>")
	if enum then
		yield("/// One <typeparamref name=\"T\"/> for each <see cref=\"" .. enum .. "\"/>, inline: a fixed size array,")
		yield("/// indexed by the enum or by its value.")
	else
		yield("/// " .. length .. " of <typeparamref name=\"T\"/>, inline: a fixed size array.")
	end
	yield("/// </summary>")
	yield("/// <typeparam name=\"T\">What it holds.</typeparam>")
	yield("[InlineArray(" .. (enum and ("(int)" .. enum .. ".Count") or length) .. ")]")
	yield("public struct " .. name .. "<T>")
	yield("{")
	yield("\tprivate T element;")
	if enum then
		yield("")
		yield("\t/// <summary>")
		yield("\t/// The one for <paramref name=\"index\"/>.")
		yield("\t/// </summary>")
		yield("\t/// <param name=\"index\">Which one.</param>")
		yield("\t/// <exception cref=\"IndexOutOfRangeException\"><paramref name=\"index\"/> isn't less than <see cref=\""
			.. enum .. ".Count\"/>.</exception>")
		yield("\tpublic T this[" .. enum .. " index]")
		yield("\t{")
		yield("\t\treadonly get => this[(int)index];")
		yield("\t\tset => this[(int)index] = value;")
		yield("\t}")
	end
	yield("}")
end


function converter.types(typ)
	if typ.handle then
		lastCombinedFlagBlock()

		-- the IDL doesn't describe handles: TextureHandle is "A texture handle."
		local what = to_underscorecase(typ.name:gsub("Handle$", "")):lower():gsub("_", " ")
		yield_summary({ "A " .. what .. " handle." })
		yield("public partial struct " .. typ.name)
		yield("{")
		yield_summary({ "Index of the " .. what .. " in bgfx's pool, `UInt16.MaxValue` for <see cref=\"Invalid\"/>." }, "\t")
		yield("\tpublic ushort Idx;")
		if typ.tagged then
			yield("")
			yield_summary({ "Which kind of buffer <see cref=\"Idx\"/> indexes." }, "\t")
			yield("\tpublic ushort Type;")
		end
		yield("")
		yield("\t/// <summary>")
		yield("\t/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.")
		yield("\t/// </summary>")
		yield("\tpublic static " .. typ.name .. " Invalid => new " .. typ.name .. " { Idx = UInt16.MaxValue };")
		yield("")
		yield("\t/// <summary>")
		yield("\t/// Whether the handle refers to something, that is, isn't <see cref=\"Invalid\"/>.")
		yield("\t/// </summary>")
		yield("\tpublic " .. readonly() .. "bool IsValid => Idx != UInt16.MaxValue;")
		yield("}")
	elseif hasSuffix(typ.name, "::Enum") then
		lastCombinedFlagBlock()

		yield_summary(typ.comments)
		yield("public enum " .. typ.typename)
		yield("{")
		for idx, enum in ipairs(typ.enum) do
			if idx ~= 1 then
				yield("")
			end

			-- a value the IDL doesn't describe is documented as the C enumerator it is
			yield_summary(enum.comment or { "`" .. enum_macro(typ, enum) .. "`" }, "\t", enum.comment == nil)
			yield("\t" .. enum.name .. ",")
		end
		yield("")
		yield("\t/// <summary>")
		yield("\t/// The number of values, and not one itself.")
		yield("\t/// </summary>")
		yield("\tCount")
		yield("}")

		enum["[" .. typ.typename .. "::Count]"] = #typ.enum

		-- the inline array type for arrays sized by it, next to it
		if not netfx and inline_array_enums()[typ.typename] then
			yield("")
			yield_inline_array_type(typ.typename .. "Array", nil, typ.typename)
		end

	elseif typ.bits ~= nil then
		local prefix, name = typ.name:match "(%u%l+%u%l+)(.*)"
		if not combined[prefix] then
			prefix, name = typ.name:match "(%u%l+)(.*)"
		end
		if prefix ~= lastCombinedFlag then
			lastCombinedFlagBlock()
			lastCombinedFlag = prefix
		end
		local combinedFlag = combined[prefix]
		if combinedFlag then
			combinedFlag.bits = typ.bits
			combinedFlag.name = prefix
			local flags = combinedFlag.flag or {}
			combinedFlag.flag = flags
			local lookup = combinedFlag.lookup or {}
			combinedFlag.lookup = lookup
			for _, flag in ipairs(typ.flag) do
				local flagName = name .. flag.name:gsub("_", "")
				local value = flag.value
				if value == nil then
					-- It's a combined flag
					value = 0
					for _, v in ipairs(flag) do
						value = value | assert(lookup[name .. v], v .. " is not defined for " .. flagName)
					end
				end
				lookup[flagName] = value
				table.insert(flags, {
					name = flagName,
					value = value,
					comment = flag.comment,
					macro = flag_macro(typ, flag),
				})
			end

			-- documented as the C header documents them, "Depth test state bit shift"
			if typ.shift then
				table.insert(flags, {
					name = name .. "Shift",
					value = typ.shift,
					format = "%d",
					comment = typ.desc and { typ.desc .. " bit shift." },
					macro = flag_macro(typ, { name = "Shift" }),
				})
			end

			if typ.mask then
				-- generate Mask
				table.insert(flags, {
					name = name .. "Mask",
					value = typ.mask,
					comment = typ.desc and { typ.desc .. " bit mask." },
					macro = flag_macro(typ, { name = "Mask" }),
				})
				lookup[name .. "Mask"] = typ.mask
			end
		else
			FlagBlock(typ)
		end
	elseif is_opaque(typ.name) then
		lastCombinedFlagBlock()

		yield_summary(typ.comments)
		yield("public partial struct " .. typ.name)
		yield("{")
		yield_summary({ "What bgfx handed out, opaque." }, "\t")
		yield("\tpublic " .. intptr() .. " Ptr;")
		yield("")
		yield("\t/// <summary>")
		yield("\t/// Whether bgfx handed one out. Not when its pool is spent.")
		yield("\t/// </summary>")
		yield("\tpublic " .. readonly() .. "bool IsValid => Ptr != " .. nullptr() .. ";")
		yield("}")
	elseif typ.struct ~= nil then
		-- the inline array types of a length no struct before it has an array of
		for _, member in ipairs(typ.struct) do
			local length = is_inline_array(member) and not inline_array_enum(member) and inline_array_length(member)
			if length and not declared_lengths[length] then
				declared_lengths[length] = true
				yield_inline_array_type("Array" .. length, length)
				yield("")
			end
		end

		yield_summary(typ.comments)
		yield("public unsafe partial struct " .. struct_name(typ))
		yield("{")
		for ii, member in ipairs(typ.struct) do
			if ii > 1 and member.comment ~= nil then
				yield("")
			end
			local count = is_inline_array(member) and array_count(typ, member)
			-- for .NET 10, a counted pointer to what `elem` says, Transform's matrices
			local elem = member.count and elem_types(member)[1]
			if count then
				-- written here, not IDL prose, so not escaped
				yield("\t/// <summary>")
				for _, line in ipairs(member.comment or {}) do
					yield("\t/// " .. doc_text(line, member.comment))
				end
				yield("\t/// The first <see cref=\"" .. count .. "\"/> are filled in.")
				yield("\t/// </summary>")
			elseif elem then
				yield("\t/// <summary>")
				yield("\t/// The " .. (elem == "Matrix4x4" and "matrices" or "vectors") .. ", <see cref=\""
					.. field_name(member.count) .. "\"/> of them, in memory bgfx owns.")
				yield("\t/// </summary>")
			else
				yield_summary(member.comment, "\t")
			end
			if member.ctype == "bool" and member.array == nil then
				-- A C bool is a byte. Kept as one, the struct stays blittable and is pinned rather
				-- than copied when it's passed; a bool field would make the marshaller copy it,
				-- and marshal it as a 4 byte BOOL unless told otherwise. The byte is private,
				-- under the IDL's name, and the property is the member. Private rather than
				-- internal: these bindings are compiled into the assembly that uses them, so
				-- internal would let its code set the byte to something other than 0 or 1.
				local storage = (csKeywords[member.name] and "@" or "") .. member.name
				yield("\tpublic bool " .. field_name(member.name))
				yield("\t{")
				yield("\t\t" .. readonly() .. "get => " .. storage .. " != 0;")
				yield("\t\tset => " .. storage .. " = value ? (byte)1 : (byte)0;")
				yield("\t}")
				yield("")
				yield("\tprivate byte " .. storage .. ";")
			elseif interface_of(member.fulltype) then
				-- A pointer to an interface C# implements, Init's callback: a property of the
				-- class, over the C interface bgfx is handed, kept private for the same reason.
				-- Null is none, and bgfx's own.
				local storage = (csKeywords[member.name] and "@" or "") .. member.name
				local class = interface_class(interface_of(member.fulltype))
				yield("\tpublic " .. class .. (netfx and "" or "?") .. " " .. field_name(member.name))
				yield("\t{")
				yield("\t\t" .. readonly() .. "get => " .. class .. ".FromInterface(" .. storage .. ");")
				yield("\t\tset => " .. storage .. " = " .. class .. ".InterfaceOf(value);")
				yield("\t}")
				yield("")
				yield("\tprivate " .. intptr() .. " " .. storage .. ";")
			elseif is_inline_array(member) then
				yield("\tpublic " .. inline_array(member) .. " " .. field_name(member.name) .. ";")
			elseif elem then
				-- a span over the pointer, which is private for the same reason
				local storage = (csKeywords[member.name] and "@" or "") .. member.name
				yield("\tpublic readonly Span<" .. elem .. "> " .. field_name(member.name) .. " => new("
					.. storage .. ", " .. field_name(member.count) .. ");")
				yield("")
				yield("\tprivate " .. convert_struct_type(member) .. " " .. storage .. ";")
			else
				-- for netfx, an array of structs, bools or flags is stored as primitives, private for
				-- the same reason, and read through a method that checks the index
				yield("\t" .. (array_element(member) and "private " or "public ") .. convert_struct_member(member) .. ";")
			end
		end
		for _, member in ipairs(typ.struct) do
			if array_element(member) and not is_inline_array(member) then
				yield("")
				yield_element_getter(typ, member)
			end
		end
		yield("}")
	end
end

function converter.funcs(func)

	if func.cpponly then
		return
	elseif func.cppinline and not func.conly then
		return
	end

	yield_doc(func)
	yield_optional_remarks(func, "byref")
	yield_pinvoke(func, convert_func_arg, true)

	-- Overloads. The signature above is the one to reach for, but the pointer form has to
	-- remain callable: it's what existing code passes, and for a `single` argument it's the
	-- only way to pass NULL. Each one repeats the documentation, an overload with a
	-- different summary to the rest reads as a mistake on hover.
	if has_arg(func, "ref") or has_arg(func, "single") or has_byref_this(func) then
		yield("")
		yield_doc(func)
		yield_pinvoke(func, convert_func_arg_ptr, false)
	end

	-- Span<T> comes from the framework on netstandard2.1 / netcoreapp2.1 and later, and from
	-- the System.Memory package on anything older.
	if has_span_arg(func) then
		yield("")
		yield_doc(func, counted_by(func))
		yield_optional_remarks(func, "span")
		yield_span_overload(func)
	end

	if has_optional_arg(func) then
		yield("")
		yield_doc(func, optional_args(func))
		yield_optional_remarks(func, "null")
		yield_null_overload(func)
	end
end

----------------------------------------------------------------------------------------------
-- The API: the C++ API's names, overloads and defaults, forwarding to the declarations
-- above, which keep the C API's.

-- Where the declarations are, qualified: a parameter can share a declaration's name, `init`
-- in `Init(in Init init)`. For .NET 10, Native is in the namespace.
local function native()
	return netfx and "bgfx.Native." or "Native."
end

local function pascal(name)
	return name:sub(1, 1):upper() .. name:sub(2)
end

-- The C# spelling of each BGFX_* flag constant, keyed by the macro codegen defines for it:
-- the enum and member FlagBlock declares for it.
local flag_exprs

local function flag_expr(macro)
	if flag_exprs == nil then
		flag_exprs = {}
		for _, typ in ipairs(idl.types) do
			if typ.bits ~= nil and typ.flag ~= nil then
				local prefix, name = typ.name:match "(%u%l+%u%l+)(.*)"
				if not combined[prefix] then
					prefix, name = typ.name:match "(%u%l+)(.*)"
				end
				local enum = typ.name .. (typ.exclusive and "" or "Flags")
				if combined[prefix] then
					enum = prefix .. "Flags"
				else
					name = ""
				end
				local cname = "BGFX_" .. (typ.cname or to_underscorecase(typ.name):upper())
				for _, flag in ipairs(typ.flag) do
					local macro = cname .. "_" .. (flag.cname or to_underscorecase(flag.name):upper())
					flag_exprs[macro] = enum .. "." .. name .. flag.name:gsub("_", "")
				end
			end
		end
	end

	return flag_exprs[macro]
end

-- The C# spelling of a family of flag constants named with a wildcard, by what comes before
-- it: the enum when it's all of the enum, `BGFX_SAMPLER_*` being SamplerFlags, or the words
-- its members all start with, `BGFX_BUFFER_COMPUTE_*` being BufferFlags.Compute*.
local function flag_wildcard(prefix)
	flag_expr("")
	local exprs = {}
	for macro, expr in pairs(flag_exprs) do
		if hasPrefix(macro, prefix .. "_") then
			exprs[#exprs+1] = expr
		end
	end
	if #exprs == 0 then
		return nil
	end

	local common = exprs[1]
	for _, expr in ipairs(exprs) do
		while not hasPrefix(expr, common) do
			common = common:sub(1, -2)
		end
	end

	-- back to where a word starts in every one of them, or to the enum
	local function at_word(expr)
		return #expr == #common or expr:sub(#common + 1, #common + 1):match "[%u%d]" ~= nil
	end
	while common:find(".", 1, true) and common:sub(-1) ~= "." do
		local all = true
		for _, expr in ipairs(exprs) do
			all = all and at_word(expr)
		end
		if all then
			return common .. "*"
		end
		common = common:sub(1, -2)
	end
	return common:sub(-1) == "." and common:sub(1, -2) or nil
end

local int_limits = {
	UINT8_MAX  = "byte.MaxValue",
	UINT16_MAX = "ushort.MaxValue",
	UINT32_MAX = "uint.MaxValue",
	INT32_MAX  = "int.MaxValue",
}

local function is_handle(arg)
	local typ = all_types[arg.type]
	return typ ~= nil and typ.handle ~= nil
end

-- A C++ overload offered for convenience, `cpponly`, has no C function to call. Where the
-- IDL says what it passes on (`passes`), the function it forwards to takes those values as
-- defaults instead, which is the same call in C#: setIndexBuffer(handle) is setIndexBuffer
-- with firstIndex 0 and numIndices UINT32_MAX. That's the function whose arguments are the
-- overload's followed by exactly the ones it passes.
local passed

local function passed_defaults(func)
	if passed == nil then
		passed = {}
		for _, cpp in ipairs(idl.funcs) do
			if cpp.cpponly and cpp.passes then
				local found
				for _, f in ipairs(idl.funcs) do
					local match = not f.cpponly and f.name == cpp.name and f.class == cpp.class
						and #f.args > #cpp.args
					for ii, arg in ipairs(match and f.args or {}) do
						if ii <= #cpp.args then
							match = match and arg.fulltype == cpp.args[ii].fulltype
						else
							match = match and cpp.passes[doc_name(arg.name)] ~= nil
						end
					end
					local num = 0
					for _ in pairs(cpp.passes) do
						num = num + 1
					end
					if match and #f.args == #cpp.args + num then
						assert(found == nil, cpp.name .. " passes on to more than one function")
						found = f
					end
				end
				assert(found, "Nothing for " .. cpp.name .. " to pass on to")
				passed[found] = {}
				for name, value in pairs(cpp.passes) do
					passed[found]["_" .. name] = value
				end
			end
		end
	end

	return passed[func] or {}
end

-- The default the IDL gives an argument, as a C# constant of the parameter's type, or nil
-- where C# has none to offer. An optional pointer is left to the overload that leaves it
-- out, a by-reference parameter can't have one, and BGFX_INVALID_HANDLE isn't a constant.
local function cs_default(arg, value)
	if value == nil or is_optional(arg) or arg.ref or arg.single or arg.out then
		return nil
	end

	value = tostring(value)
	local ctype = convert_type(arg)

	if value == "NULL" then
		if ctype:find("%*$") or ctype:match "^delegate%*" then
			return "null"
		elseif ctype == intptr() then
			return "default"
		end
		return nil
	elseif value == "BGFX_INVALID_HANDLE" then
		return nil
	elseif value == "true" or value == "false"
		or value:match "^%-?%d+$" or value:match "^0x%x+$" or value:match "^%-?%d+%.%d+f$" then
		return value
	elseif int_limits[value] then
		return int_limits[value]
	elseif value:match "^%u%w*::%u%w*$" then
		return (value:gsub("::", "."))
	end

	local terms = {}
	for macro in value:gmatch "[^|]+" do
		local expr = flag_expr(macro)
		if expr == nil then
			warn("No C# spelling for " .. macro .. ", so " .. arg.name .. " has no default")
			return nil
		end
		terms[#terms+1] = "(" .. ctype .. ")" .. expr
	end
	return table.concat(terms, " | ")
end

local function is_memory(arg)
	return arg.fulltype == "const Memory*"
end

local function has_memory(func)
	for _, arg in ipairs(func.args) do
		if is_memory(arg) then
			return true
		end
	end
	return false
end

-- Each function is offered in the forms the declarations above have: counted buffers as
-- spans where there are any, otherwise by reference where the IDL allows, and without its
-- optional arguments where it has some. A function taking `const Memory*` has each form
-- twice, the second taking a span that's copied for it, `memory`.
local function api_forms(func)
	local forms = { has_span_arg(func) and "span" or "primary" }
	if has_optional_arg(func) then
		forms[#forms+1] = "null"
	end

	local variants = {}
	for _, form in ipairs(forms) do
		variants[#variants+1] = { form = form }
		if has_memory(func) then
			variants[#variants+1] = { form = form, memory = true }
		end
	end

	-- for .NET 10, the arguments `elem` describes as each System.Numerics type they can be, by
	-- reference, and as a span too when they're counted: setUniform takes `in Vector4`,
	-- ReadOnlySpan<Vector4>, `in Matrix4x4` and ReadOnlySpan<Matrix4x4>
	local elems, counted
	for _, arg in ipairs(func.args) do
		local types = elem_types(arg)
		if #types > 0 then
			assert(elems == nil or table.concat(elems, ",") == table.concat(types, ","),
				func.name .. "'s `elem` arguments differ in what they can be")
			elems, counted = types, arg.count ~= nil
		end
	end
	for _, typ in ipairs(elems or {}) do
		variants[#variants+1] = { form = "primary", elem = { type = typ, many = #elems > 1 } }
		if counted then
			variants[#variants+1] = { form = "primary", elem = { type = typ, many = #elems > 1, span = true } }
		end
	end
	return variants
end

-- The parameters one form declares, and how each is passed on to the declaration of the
-- same shape.
-- The default of a flags parameter, spelled with the members of its family's enum. A value
-- the IDL gives as a number is cast, UINT32_MAX for setTexture's "the texture's own sampler
-- flags" included, and a family the default says nothing about gets none of its flags.
local function flag_default(value, family)
	if value == nil then
		return nil
	end

	-- no flags is the family's None, where it has one
	flag_expr("") -- fills flag_exprs
	local none = "(" .. family.enum .. ")0"
	for _, expr in pairs(flag_exprs) do
		if expr == family.enum .. ".None" then
			none = expr
		end
	end

	value = tostring(value)
	if value == "0" then
		return none
	elseif value:match "^%-?%d+$" or value:match "^0x%x+$" then
		return "(" .. family.enum .. ")" .. value
	elseif int_limits[value] then
		return "(" .. family.enum .. ")" .. int_limits[value]
	end

	local terms = {}
	for macro in value:gmatch "[^|]+" do
		local expr = assert(flag_expr(macro), "No C# spelling for the default " .. macro)
		if expr:match "^[^.]+" == family.enum then
			terms[#terms+1] = expr
		end
	end
	return #terms > 0 and table.concat(terms, " | ") or none
end

-- An argument the IDL says carries flags (`flags`) takes its family's enum. One carrying two
-- families, BGFX_TEXTURE_* and BGFX_SAMPLER_* for texture creation, is a parameter for each,
-- since C# has no `|` between two enums: `flags`, then `samplerFlags`. They're joined when
-- they're passed on, and each is documented as the argument is.
local function flag_params(arg, value)
	local families = type(arg.flags) == "table" and arg.flags or { arg.flags }
	local ctype = convert_type(arg)
	local params, fwd = {}, {}

	for ii, name in ipairs(families) do
		local family = flag_family(name)
		local pname = ii == 1 and param_name(arg.name) or (name:sub(1, 1):lower() .. name:sub(2) .. "Flags")
		if #families == 1 then
			assert(family.ctype == ctype, arg.name .. " isn't as wide as " .. family.enum)
		end
		params[#params+1] = {
			arg = arg,
			decl = family.enum .. " " .. pname,
			default = flag_default(value, family),
			alias = ii > 1 and pname or nil,
		}
		fwd[#fwd+1] = "(" .. ctype .. ")" .. pname
	end

	params[1].fwd = table.concat(fwd, " | ")
	return params
end

-- `elem`, for .NET 10, is the System.Numerics type the arguments `elem` describes are taken as,
-- and whether as a span. They're pinned (`pin`) and passed on as pointers, and what counts them
-- is the span's length, or 1, passed on without being a parameter (`hidden`). A vector, for a
-- fixed size array of floats, is pinned too.
local function form_params(func, form, memory, elem)
	local counts = form == "span" and counted_by(func) or {}
	local optional = form == "null" and optional_args(func) or {}
	local defaults = passed_defaults(func)
	local params = {}

	local elem_counts = {}
	for _, arg in ipairs(elem and func.args or {}) do
		if arg.elem and arg.count then
			elem_counts["_" .. arg.count] = arg
		end
	end

	for _, arg in ipairs(func.args) do
		-- `false` is a default too
		local value = arg.default
		if value == nil then
			value = defaults[arg.name]
		end

		if elem_counts[arg.name] then
			local counted = elem_counts[arg.name]
			params[#params+1] = { arg = arg, hidden = true, fwd = elem.span
				and ("(" .. convert_type(arg) .. ")" .. param_name(counted.name) .. ".Length") or "1" }
		elseif elem and arg.elem then
			local name = param_name(arg.name)
			params[#params+1] = { arg = arg,
				decl = (elem.span and ("ReadOnlySpan<" .. elem.type .. "> ") or ("in " .. elem.type .. " ")) .. name,
				fwd = pinned_name(arg),
				pin = { type = elem.type, name = pinned_name(arg), expr = elem.span and name or ("&" .. name) },
			}
		elseif vector_type(arg) then
			local name = param_name(arg.name)
			local modifier = arg.out and "out " or arg.fulltype:match "^const%s" and "in " or "ref "
			params[#params+1] = { arg = arg,
				decl = modifier .. vector_type(arg) .. " " .. name,
				fwd = "(float*)" .. pinned_name(arg),
				pin = { type = vector_type(arg), name = pinned_name(arg), expr = "&" .. name },
			}
		elseif arg.flags and not counts[arg.name] and not optional[arg.name] then
			for _, p in ipairs(flag_params(arg, value)) do
				params[#params+1] = p
			end
		elseif not counts[arg.name] and not optional[arg.name] then
			local name = param_name(arg.name)
			local p = { arg = arg }
			if form == "span" and is_span_arg(arg) then
				p.decl = span_type(arg)
				p.fwd = name
			elseif memory and is_memory(arg) then
				p.decl = "ReadOnlySpan<T> " .. name
				p.fwd = "bgfx.CopyOf(" .. name .. ", nameof(" .. name .. "))"
			elseif arg.default == "BGFX_INVALID_HANDLE" and is_handle(arg) then
				p.decl = arg.type .. "? " .. name
				p.fwd = name .. " ?? " .. arg.type .. ".Invalid"
				p.default = "null"
			else
				p.decl = convert_func_arg(arg)
				p.fwd = arg.ctype == "..." and "args" or forward_arg(arg)
				p.default = cs_default(arg, value)
			end
			-- marshalling is the declaration's business, a managed method has no use for it
			p.decl = p.decl:gsub("%[MarshalAs%([^%]]*%)%]%s*", "")
			params[#params+1] = p
		end
	end

	-- A string's length after it, INT32_MAX for one that's NUL terminated, isn't a parameter:
	-- it counts UTF-8 bytes, where a C# string's Length counts UTF-16 code units, and the
	-- string is passed on NUL terminated. INT32_MAX is passed on for it.
	params.omit = {}
	for ii = #params, 2, -1 do
		local arg, before = params[ii].arg, params[ii - 1]
		if arg.ctype == "int32_t" and arg.default == "INT32_MAX" and before.arg.ctype == "const char*" then
			before.fwd = before.fwd .. ", int.MaxValue"
			params.omit[arg.name] = true
			table.remove(params, ii)
		end
	end

	-- C# defaults have to come last, so a parameter without one ends the run
	local trailing = true
	for ii = #params, 1, -1 do
		if not params[ii].hidden then
			trailing = trailing and params[ii].default ~= nil
			if not trailing then
				params[ii].default = nil
			end
		end
	end

	return params
end

local function yield_returns(func)
	if func.comments ~= nil and func.ret.comment ~= nil then
		yield("/// <returns>" .. doc_text(rename_args(func, table.concat(func.ret.comment, " ")), func) .. "</returns>")
		yield("///")
	end
end

-- One form of a function as a method. `opts`:
--   static    a static method, rather than an instance one
--   prefix    how the declarations are reached from where the method is declared
--   self      what's passed in place of the first argument, which the method is called on
--   this_fwd  what's passed as `_this`, for a C++ member function
--   extension a `this ref` extension method returning its receiver: { type, name }
--   chain     for .NET 10, the struct type an instance method returns `ref this` of, which
--             [UnscopedRef] (C# 11) lets it, in place of an extension method
--   readonly  for .NET 10, a struct's instance method that doesn't change it (C# 8)
--   scope     the scope type the result is handed to, for a function a scope begins with
-- `memory` copies a span for the `const Memory*` argument, and `elem` takes the arguments the IDL
-- says point at matrices or vectors as System.Numerics types, as form_params does.
local function yield_api(func, form, name, opts, memory, elem)
	local params = form_params(func, form, memory, elem)
	local prefix = opts.prefix or native()

	local omit = params.omit
	for argname in pairs(form == "span" and counted_by(func) or {}) do
		omit[argname] = true
	end
	for argname in pairs(form == "null" and optional_args(func) or {}) do
		omit[argname] = true
	end

	local decls, call, names = {}, {}, {}
	if opts.extension then
		decls[#decls+1] = "this ref " .. opts.extension.type .. " " .. opts.extension.name
	end
	if opts.this_fwd then
		call[#call+1] = opts.this_fwd
	end
	local aliases, pins, count = {}, {}, nil
	for ii, p in ipairs(params) do
		if p.pin then
			pins[#pins+1] = p.pin
		end
		if p.hidden then
			-- passed on, but not a parameter
			omit[p.arg.name] = true
			count = doc_name(p.arg.name)
			call[#call+1] = p.fwd
		elseif ii == 1 and opts.self then
			omit[p.arg.name] = true
			call[#call+1] = opts.self
		else
			decls[#decls+1] = p.decl .. (p.default and (" = " .. p.default) or "")
			names[#names+1] = p.decl:match("[%w_@]+$")
			-- the second half of an argument split in two is passed on with the first
			if p.fwd ~= nil then
				call[#call+1] = p.fwd
			end
			if p.alias then
				aliases[p.arg.name] = aliases[p.arg.name] or {}
				table.insert(aliases[p.arg.name], p.alias)
			end
		end
	end

	local target = prefix .. func.cname .. "(" .. table.concat(call, ", ") .. ")"
	local ret = convert_ret_type(func.ret)
	-- what the method returns, where it returns what it calls
	local expr
	if convert_type(func.ret) == utf8_string() then
		ret = "string"
		expr = "bgfx.Utf8ToString(" .. target .. ")"
	elseif opts.scope then
		-- the scope begins it, given what this is given
		ret = opts.scope
		expr = "new " .. opts.scope .. "(" .. table.concat(names, ", ") .. ")"
	elseif opts.extension then
		ret = "ref " .. opts.extension.type
	elseif opts.chain then
		ret = "ref " .. opts.chain
	else
		expr = target
	end

	local signature = ret .. " " .. name .. (memory and "<T>" or "") .. "(" .. table.concat(decls, ", ") .. ")"
	-- calling a declaration that returns a pointer is unsafe even when the pointer is dropped,
	-- and so is passing one on from CopyOf, or pinning
	local unsafe = memory or #pins > 0 or signature:find("%*") or convert_ret_type(func.ret):find("%*")
	local modifiers = "public " .. (opts.static and "static " or "") .. (opts.readonly and "readonly " or "")
		.. (unsafe and "unsafe " or "")

	yield_doc(func, omit, aliases)
	if opts.extension and func.comments ~= nil then
		yield("/// <param name=\"" .. opts.extension.name .. "\">The <see cref=\"" .. opts.extension.type
			.. "\"/> to change, which is returned to chain on.</param>")
		yield("///")
	end

	local remarks = { optional_remarks(func, form == "primary" and "byref" or form) }
	if opts.scope then
		remarks[#remarks+1] = "The returned <see cref=\"" .. opts.scope .. "\"/> ends it when it's disposed,"
			.. " on this thread and once: " .. (netfx and ("<c>using (var scope = bgfx." .. name .. "())</c>.")
			or ("<c>using var scope = bgfx." .. name .. "();</c>"))
	end
	if memory and func.comments ~= nil then
		for _, p in ipairs(params) do
			if is_memory(p.arg) then
				local doc = doc_name(p.arg.name)
				yield("/// <typeparam name=\"T\">What <c>" .. doc .. "</c> is a span of.</typeparam>")
				yield("///")
				remarks[#remarks+1] = "Copies <c>" .. doc .. "</c> into memory bgfx owns, so the span only"
					.. " has to live as long as the call."
			end
		end
	end
	if elem then
		if count ~= nil then
			remarks[#remarks+1] = "Passes " .. (elem.span and "the span's length" or "1") .. " for <c>" .. count .. "</c>."
		end
		if elem.many then
			for idl_name, typ in pairs(numerics_types) do
				if typ == elem.type then
					remarks[#remarks+1] = "bgfx reads as much for each element as the uniform's <see cref=\"UniformType\"/>"
						.. " holds, so this is for a <see cref=\"UniformType." .. idl_name .. "\"/> uniform."
				end
			end
		end
		if elem.type == "Matrix4x4" then
			remarks[#remarks+1] = "<see cref=\"Matrix4x4\"/> is laid out as bgfx's matrices are, its translation in"
				.. " M41, M42 and M43, and is passed as it is."
		end
	end
	yield_returns(func)
	yield_remarks(remarks)

	if memory then
		signature = signature .. " where T : unmanaged"
	end

	if opts.chain then
		yield("[UnscopedRef]")
	end
	if #pins > 0 then
		assert(expr, name .. " pins, and returns by reference")
		yield(modifiers .. signature)
		yield("{")
		for _, pin in ipairs(pins) do
			yield("\tfixed (" .. pin.type .. "* " .. pin.name .. " = " .. pin.expr .. ")")
		end
		yield("\t{")
		yield("\t\t" .. (ret == "void" and "" or "return ") .. expr .. ";")
		yield("\t}")
		yield("}")
	elseif expr then
		yield(modifiers .. signature)
		yield("\t=> " .. expr .. ";")
	else
		yield(modifiers .. signature)
		yield("{")
		yield("\t" .. target .. ";")
		yield("\treturn ref " .. (opts.chain and "this" or opts.extension.name) .. ";")
		yield("}")
	end
end

-- Whether there's a C function to call.
local function is_exported(func)
	return not func.cpponly and not (func.cppinline and not func.conly)
end

-- A virtual function's method is named as C++ names it, unless it's passed a message rather
-- than its format: Trace, not TraceVargs.
local function vfunc_csname(func)
	local name = pascal(func.name)
	for ii, arg in ipairs(func.args) do
		local next_arg = func.args[ii + 1]
		if arg.fulltype == "const char*" and next_arg ~= nil and next_arg.fulltype == "va_list" then
			return (name:gsub("Vargs$", ""))
		end
	end
	return name
end

-- What IDL prose names, keyed by its C++ name, with the C# name for it: the functions, and
-- the types, each with its members, an enum's values, a struct's fields and methods, and an
-- interface's virtual functions. An enum's `Enum` names the enum.
local doc_types, doc_funcs

local function doc_lookups()
	if doc_types ~= nil then
		return
	end

	doc_types, doc_funcs = {}, {}
	for _, typ in ipairs(idl.types) do
		if typ.struct ~= nil then
			local t = { name = struct_name(typ), members = {}, getters = {}, struct = true }
			for _, member in ipairs(typ.struct) do
				if array_element(member) and not is_inline_array(member) then
					t.members[member.name] = element_getter(member)
					t.getters[member.name] = true
				else
					t.members[member.name] = field_name(member.name)
				end
			end
			-- Caps::Limits, declared as LimitsCaps
			doc_types[typ.namespace and (typ.namespace .. "::" .. typ.name) or typ.name] = t
		elseif hasSuffix(typ.name, "::Enum") then
			local t = { name = typ.typename, members = { Enum = "", Count = "Count" } }
			for _, enum in ipairs(typ.enum) do
				t.members[enum.name] = enum.name
			end
			doc_types[typ.typename] = t
		elseif typ.handle then
			doc_types[typ.name] = { name = typ.name, members = {} }
		end
	end
	for _, iface in ipairs(idl.interfaces) do
		local t = { name = interface_class(iface), members = {}, interface = iface.name }
		for _, func in ipairs(vfuncs_of(iface.name)) do
			t.members[func.name] = vfunc_csname(func)
		end
		doc_types[iface.name] = t
	end
	for _, func in ipairs(idl.funcs) do
		if is_exported(func) and not func.name:match "Ctor$" then
			if func.this == nil then
				-- and by its C name, for C++ docs naming an overload as if it weren't one:
				-- destroyUniform, which is destroy
				doc_funcs[func.name] = pascal(func.name)
				doc_funcs[func.cname] = pascal(func.name)
			elseif doc_types[func.this_type.type] ~= nil then
				local members = doc_types[func.this_type.type].members
				members[func.name] = members[func.name] or pascal(func.name)
			end
		end
	end
end

-- A C++ name as C# names it, `bgfx::frame` as bgfx.Frame and `Caps::Limits::maxViews` as
-- LimitsCaps.MaxViews, whether it's an array's getter, the interface it's in, if it's in one,
-- and the type whose member it names, if it names one. Nil when C# has nothing by that name,
-- as for `bgfx::ViewId`, a typedef.
local function csharp_name(name)
	doc_lookups()
	local segs = {}
	for seg in name:gmatch "[^:]+" do
		segs[#segs+1] = seg
	end
	if segs[1] == "bgfx" then
		table.remove(segs, 1)
	end

	-- the longest leading run of names that's a type
	local typ, rest
	for ii = #segs, 1, -1 do
		typ = doc_types[table.concat(segs, "::", 1, ii)]
		if typ ~= nil then
			rest = ii + 1
			break
		end
	end

	if typ == nil then
		local func = #segs == 1 and name:match "^bgfx::"
			and (doc_funcs[segs[1]] or doc_funcs[segs[1]:gsub("%u", function(c) return "_" .. c:lower() end)])
		return func and ("bgfx." .. func), false
	end

	local parts, member, getter = { typ.name }, nil, false
	for ii = rest, #segs do
		local seg = segs[ii]
		if member ~= nil then
			-- a member's member, which would need the member's type
			return nil
		elseif typ.members[seg] ~= nil then
			member = typ.members[seg]
			getter = typ.getters ~= nil and typ.getters[seg] or false
			if member ~= "" then
				parts[#parts+1] = member
			end
		elseif doc_types[seg] ~= nil then
			-- a type C++ docs name as if nested in another, Stats::ViewStats
			typ = doc_types[seg]
			parts = { typ.name }
		else
			return nil
		end
	end
	return table.concat(parts, "."), getter, typ.interface, member ~= nil and typ or nil
end

-- Prose about an interface names its virtual functions bare, `fatal`: as C# names them, `Fatal`.
local function method_names(text, class)
	doc_lookups()
	local typ = doc_types[class]
	return (text:gsub("`([%a_][%w_]*)`", function(name)
		local member = typ ~= nil and typ.members[name]
		return member and ("`" .. member .. "`")
	end))
end

-- The structs a comment names a member of, anywhere in it, `Caps::Limits::blitRowPitchAlign`
-- naming Caps::Limits, whose other members it can go on to name bare, `blitOffsetAlign`: C++
-- prose doesn't repeat what a reader just read. A function's comment is its summary and its
-- parameters' and return value's, and a bare name there that's a parameter's is the
-- parameter. Kept per comment.
local doc_scopes = setmetatable({}, { __mode = "k" })

local function doc_scope(context)
	local scope = doc_scopes[context]
	if scope ~= nil then
		return scope
	end

	scope = { types = {}, params = {} }
	local lines = {}
	local function add(comment)
		for _, line in ipairs(comment or {}) do
			lines[#lines+1] = line
		end
	end
	if context.args ~= nil then
		add(context.comments)
		for _, arg in ipairs(context.args) do
			add(arg.comment)
			scope.params[doc_name(arg.name)] = true
		end
		add(context.ret and context.ret.comment)
	else
		add(context)
	end

	local seen = {}
	for _, line in ipairs(lines) do
		for name in line:gmatch "%f[%w_]([%a_][%w_]*::[%w_:]*[%w_])" do
			local _, _, _, typ = csharp_name(name)
			if typ ~= nil and typ.struct and not seen[typ] then
				seen[typ] = true
				scope.types[#scope.types+1] = typ
			end
		end
	end
	doc_scopes[context] = scope
	return scope
end

-- A bare name in a comment as C# names it, a member of exactly one of the structs it names a
-- member of, or nil.
local function scoped_name(name, scope)
	if scope.params[name] then
		return nil
	end

	local found
	for _, typ in ipairs(scope.types) do
		if typ.members[name] ~= nil then
			if found ~= nil then
				return nil
			end
			found = typ
		end
	end
	return found and (found.name .. "." .. found.members[name])
end

-- C++ and C names in IDL prose as C# names them: `bgfx::frame` is `bgfx.Frame`, `Fatal::DeviceLost`
-- is `Fatal.DeviceLost`, `BGFX_CAPS_SWAP_CHAIN` is `CapsFlags.SwapChain`, and `BGFX_DISCARD_*` is
-- `DiscardFlags`. `Caps::codecs[]`, an array read through a getter, is `Caps.GetCodec`. Prose naming
-- an interface can go on to name its virtual functions bare, `screenShot`, and prose naming a
-- struct's member can go on to name its other members bare, `blitOffsetAlign` after
-- `Caps::Limits::blitRowPitchAlign`, anywhere in the comment `context` is. Names C# has nothing
-- for, `BGFX_INVALID_HANDLE` and the `BGFX_CONFIG_*` macros, are left alone.
csharp_names = function(text, context)
	local ifaces = {}
	text = text:gsub("%f[%w_]([%a_][%w_]*::[%w_:]*[%w_])(%[?%]?)", function(name, brackets)
		local cs, getter, iface = csharp_name(name)
		if cs == nil then
			return nil
		end
		if iface ~= nil then
			ifaces[#ifaces+1] = iface
		end
		return cs .. ((getter and brackets == "[]") and "" or brackets)
	end)
	for _, iface in ipairs(ifaces) do
		text = method_names(text, iface)
	end
	if context ~= nil then
		local scope = doc_scope(context)
		if #scope.types > 0 then
			text = text:gsub("`([%a_][%w_]*)`", function(name)
				local cs = scoped_name(name, scope)
				return cs and ("`" .. cs .. "`")
			end)
		end
	end
	text = text:gsub("%f[%w_](BGFX_[%w_]*%w)_%*", flag_wildcard)
	return (text:gsub("%f[%w_](BGFX_[%w_]*%w)%f[^%w_]", flag_expr))
end

-- An opaque struct one function hands out and another takes back on its own, Encoder from
-- bgfx_encoder_begin and bgfx_encoder_end, has a scope that ends it: a ref struct, so it can't
-- outlive the method that began it, be captured, or cross an await, and ends where it began.
-- Keyed by the beginning function and by the type.
local scope_pairs

local function scopes()
	if scope_pairs == nil then
		scope_pairs = {}
		local pairs_by_type = {}
		for _, func in ipairs(idl.funcs) do
			if is_exported(func) and func.this == nil then
				local begins = func.ret.fulltype == func.ret.type .. "*" and is_opaque(func.ret.type)
				local arg = func.args[1]
				local ends = #func.args == 1 and arg.fulltype == arg.type .. "*" and is_opaque(arg.type)
					and func.ret.fulltype == "void"
				local typename = begins and func.ret.type or ends and arg.type
				if typename then
					pairs_by_type[typename] = pairs_by_type[typename] or { type = typename, name = typename .. "Scope" }
					local pair = pairs_by_type[typename]
					local role = begins and "begin" or "finish"
					if pair[role] ~= nil then
						warn(typename .. " has more than one " .. (begins and "beginning" or "end") .. ", so no " .. pair.name)
						pair.ambiguous = true
					end
					pair[role] = func
				end
			end
		end
		for typename, pair in pairs(pairs_by_type) do
			if pair.begin and pair.finish and not pair.ambiguous then
				scope_pairs[typename] = pair
				scope_pairs[pair.begin] = pair
			end
		end
	end

	return scope_pairs
end

-- Copy is CopyOf, bgfx_copy being what CopyOf calls, so an empty span throws rather than
-- reaching bgfx, which only asserts against it in a debug build. It takes a span of anything
-- unmanaged. For netfx it takes a span of bytes too: an array converts to that, where C# before
-- 14 can't infer the generic form's T from one.
local function yield_copy(func)
	local name = param_name(func.args[1].name)
	for ii, generic in ipairs(netfx and { false, true } or { true }) do
		if ii > 1 then
			yield("")
		end
		yield_doc(func, counted_by(func))
		if generic and func.comments ~= nil then
			yield("/// <typeparam name=\"T\">What <c>" .. name .. "</c> is a span of.</typeparam>")
			yield("///")
		end
		yield_returns(func)
		yield("/// <exception cref=\"ArgumentException\"><paramref name=\"" .. name .. "\"/> is empty.</exception>")
		yield("public static unsafe " .. convert_ret_type(func.ret) .. " " .. pascal(func.name)
			.. (generic and "<T>(ReadOnlySpan<T> " or "(ReadOnlySpan<byte> ") .. name .. ")"
			.. (generic and " where T : unmanaged" or ""))
		yield("\t=> bgfx.CopyOf(" .. name .. ", nameof(" .. name .. "));")
	end
end

-- A function the IDL declares outside any type, as a static method.
function converter.api(func)
	if not is_exported(func) or func.this ~= nil then
		return
	end

	-- a struct's constructor is offered on the struct
	if func.name:match "Ctor$" then
		return
	end

	if func.cname == "copy" then
		yield_copy(func)
		return
	end

	for ii, variant in ipairs(api_forms(func)) do
		if ii > 1 then
			yield("")
		end
		yield_api(func, variant.form, pascal(func.name), { static = true }, variant.memory, variant.elem)
	end

	-- and what it begins, scoped
	local pair = scopes()[func]
	if pair then
		yield("")
		yield_api(func, "primary", pascal(func.name) .. "Scope", { static = true, scope = pair.name })
	end
end

sections.api = function() return gen_section(idl.funcs, converter.api, "\t") end

-- Drops `word` from a camelCase name where it's whole words: getShaderUniforms less Shader
-- is getUniforms, updateTexture2D less Texture is update2D, resetView less View is reset.
local function drop_word(name, word)
	local from = 2
	while true do
		local s, e = name:find(word, from, true)
		if s == nil then
			return name
		end
		local after = name:sub(e + 1, e + 1)
		if after == "" or after:match "[%u%d]" then
			return name:sub(1, s - 1) .. name:sub(e + 1)
		end
		from = s + 1
	end
end

-- Draw state is set on an encoder, or on the one the API thread uses, for the next draw: it
-- isn't something done to the handle it's given. The IDL says so two ways, an Encoder method
-- of the same name, or a Draw section.
local encoder_twins

local function is_draw_state(func)
	if encoder_twins == nil then
		encoder_twins = {}
		for _, f in ipairs(idl.funcs) do
			if f.this ~= nil and is_opaque(f.this_type.type) then
				encoder_twins[f.name] = true
			end
		end
	end

	return encoder_twins[func.name] or (func.section or ""):match "^Draw/" ~= nil
end

-- Whether an overload of a function takes two of a type, as createProgram takes a vertex and
-- a fragment shader.
local function takes_two(name, typename)
	for _, f in ipairs(idl.funcs) do
		if f.name == name and f.this == nil then
			local num = 0
			for _, arg in ipairs(f.args) do
				if arg.type == typename then
					num = num + 1
				end
			end
			if num > 1 then
				return true
			end
		end
	end
	return false
end

-- The type a function the IDL declares outside any type is also a method of: its first
-- argument's, when that's a handle, a view or an opaque struct, and the function does
-- something to it. Returns the type, the word its name says the type with, and what the
-- method passes for the argument.
local function method_of(func)
	local arg = func.args[1]
	if arg == nil or func.this ~= nil or is_draw_state(func) then
		return nil
	elseif is_handle(arg) then
		-- unless an overload takes two of the handle, where a method would read as one doing
		-- something to the other, and the wrong way round as readily: fsh.CreateProgram(vsh)
		if takes_two(func.name, arg.type) then
			return nil
		end
		return arg.type, (arg.type:gsub("Handle$", "")), "this"
	elseif arg.fulltype == "ViewId" then
		return "View", "View", "Id"
	elseif is_opaque(arg.type) then
		return arg.type, arg.type, "this"
	end
end

-- Runs a generator, indenting what it yields.
local function yield_indented(fn, ...)
	local co = coroutine.create(fn)
	local args = table.pack(...)
	while true do
		local ok, v = coroutine.resume(co, table.unpack(args, 1, args.n))
		assert(ok, debug.traceback(co, v))
		if v == nil then
			break
		end
		yield(v == "" and "" or ("\t" .. v))
	end
end

local view_template = [[
/// <summary>
/// A view, `bgfx::ViewId`. It converts to and from its id, so either can be passed where the
/// other is taken: `bgfx.Touch(view)`, `View main = 0`.
/// </summary>
public readonly partial struct View
{
	/// <summary>
	/// The view's id.
	/// </summary>
	public readonly ushort Id;

	/// <summary>
	/// The view with this id.
	/// </summary>
	public View(ushort id)
	{
		Id = id;
	}

	/// <summary>
	/// The view with this id.
	/// </summary>
	public static implicit operator View(ushort id) => new View(id);

	/// <summary>
	/// The view's id.
	/// </summary>
	public static implicit operator ushort(View view) => view.Id;

	/// <inheritdoc/>
	public override string ToString() => Id.ToString();
}]]

-- The scope a scoped opaque struct has: it holds what the beginning function handed out, has
-- the struct's methods but the ending one, and its Dispose is the ending function. Dispose is
-- the only way to end it: `using` calls it once, and a using variable is read-only, so a scope
-- couldn't remember being ended by anything else, and bgfx's encoder bookkeeping doesn't
-- survive ending one twice. What it holds is private, so nothing ends that either, and the
-- scope begins it itself rather than being handed one: these bindings are compiled into the
-- assembly that uses them, where an internal constructor taking one would let that code
-- scope an encoder from bgfx.Begin and end it with Encoder.End as well. It's a readonly
-- struct, since what it holds never changes: calling a method on a read-only variable of a
-- struct that isn't copies the struct first, and a using variable is read-only.
local function yield_scope(pair, methods)
	local name, typename, finish = pair.name, pair.type, pair.finish
	local begin = pascal(pair.begin.name) .. "Scope"
	local field = typename:sub(1, 1):lower() .. typename:sub(2)
	-- written here, not IDL prose, so not escaped
	yield("/// <summary>")
	yield("/// A <see cref=\"" .. typename .. "\"/> for the length of a scope, ended when the scope is")
	yield("/// disposed: once, and on the thread that began it. A ref struct, so it can't be kept in a")
	yield("/// field, captured by a lambda, or carried across an await. It has the methods of what it")
	yield("/// holds, but not the one that ends it, which is <see cref=\"Dispose\"/>.")
	yield("/// </summary>")
	if netfx then
		yield("/// <remarks>")
		yield("/// <c>using (var scope = bgfx." .. begin .. "())</c> needs C# 8 or later. With C# 7.3,")
		yield("/// call <see cref=\"Dispose\"/> in a <c>finally</c>.")
		yield("/// </remarks>")
	end
	yield("public readonly ref struct " .. name)
	yield("{")
	yield("\tprivate readonly " .. typename .. " " .. field .. ";")
	yield("")
	-- the beginning function's primary form, without its defaults, which Begin<Type>Scope has
	local decls, call = {}, {}
	for _, p in ipairs(form_params(pair.begin, "primary")) do
		decls[#decls+1] = p.decl
		if p.fwd ~= nil then
			call[#call+1] = p.fwd
		end
	end
	local signature = name .. "(" .. table.concat(decls, ", ") .. ")"
	yield("\t// Begins what it holds, so it never holds one that something else can end.")
	yield("\tinternal " .. (signature:find("%*") and "unsafe " or "") .. signature)
	yield("\t{")
	yield("\t\t" .. field .. " = " .. native() .. pair.begin.cname .. "(" .. table.concat(call, ", ") .. ");")
	yield("\t}")
	yield("")
	yield("\t/// <summary>")
	yield("\t/// Whether bgfx handed one out. Not when its pool is spent, and then the scope's methods")
	yield("\t/// mustn't be called, and disposing it ends nothing.")
	yield("\t/// </summary>")
	yield("\tpublic bool IsValid => " .. field .. ".IsValid;")
	yield("")
	if finish.comments ~= nil then
		local lines = {}
		for _, line in ipairs(finish.comments) do
			lines[#lines+1] = rename_args(finish, line)
		end
		yield_summary(lines, "\t")
	end
	yield("\t/// <remarks>")
	yield("\t/// Ends nothing when bgfx handed out nothing. Call it once, which <c>using</c> does.")
	yield("\t/// </remarks>")
	yield("\tpublic void Dispose()")
	yield("\t{")
	yield("\t\tif (" .. field .. ".IsValid)")
	yield("\t\t{")
	yield("\t\t\t" .. native() .. finish.cname .. "(" .. field .. ");")
	yield("\t\t}")
	yield("\t}")
	for _, method in ipairs(methods) do
		if method.func ~= finish then
			-- called on what the scope holds
			local opts = {}
			for k, v in pairs(method.opts) do
				opts[k] = v == "this" and field or v
			end
			-- what a readonly struct's members are already
			opts.readonly = nil
			for _, variant in ipairs(api_forms(method.func)) do
				yield("")
				yield_indented(yield_api, method.func, variant.form, method.name, opts, variant.memory, variant.elem)
			end
		end
	end
	yield("}")
end

-- The methods the IDL's functions make on the types they belong to: an opaque struct's member
-- functions, and the functions outside any type that do something to a handle, view or opaque
-- struct.
sections.methods = function()
	local methods, order = {}, {}
	local function add(typename, method)
		if methods[typename] == nil then
			methods[typename] = {}
			order[#order+1] = typename
		end
		table.insert(methods[typename], method)
	end

	-- A C++ member function returning its struct by reference is chained, layout.begin().add(). In
	-- C# 7.3 a struct member can't return `ref this`, so for netfx it's an extension method on
	-- `this ref`. For .NET 10 it's a member, which [UnscopedRef] lets return `ref this`.
	local extensions, extension_order = {}, {}
	local function add_extension(typename, method)
		if extensions[typename] == nil then
			extensions[typename] = {}
			extension_order[#extension_order+1] = typename
		end
		table.insert(extensions[typename], method)
	end

	-- A struct's constructor, `initCtor` for Init, is its parameterless constructor (C# 10), so
	-- `new Init()` is what `bgfx::Init init;` is in C++. C# 7.3 has none, so for netfx it's Default.
	local defaults = {}

	for _, func in ipairs(idl.funcs) do
		if is_exported(func) then
			-- for .NET 10 an instance method that doesn't change its struct says so, `readonly`:
			-- one passing it by value, or `in`, for a C++ member function that's const
			if func.this ~= nil and is_opaque(func.this_type.type) then
				add(func.this_type.type, { func = func, name = pascal(func.name), opts = {
					this_fwd = "this",
					readonly = not netfx,
				} })
			elseif func.this ~= nil then
				local typename = func.this_type.type
				if func.ret.fulltype == typename .. "&" and netfx then
					local receiver = typename:sub(1, 1):lower() .. typename:sub(2)
					add_extension(typename, { func = func, name = pascal(func.name), opts = {
						static = true,
						extension = { type = typename, name = receiver },
						this_fwd = "ref " .. receiver,
					} })
				elseif func.ret.fulltype == typename .. "&" then
					add(typename, { func = func, name = pascal(func.name), opts = {
						this_fwd = "ref this",
						chain = typename,
					} })
				else
					add(typename, { func = func, name = pascal(func.name), opts = {
						this_fwd = func.const and "in this" or "ref this",
						readonly = func.const and not netfx,
					} })
				end
			elseif func.name:match "Ctor$" and #func.args == 1 and func.args[1].single then
				local typename = func.args[1].type
				if methods[typename] == nil then
					methods[typename] = {}
					order[#order+1] = typename
				end
				defaults[typename] = func
			else
				local typename, word, self = method_of(func)
				if typename then
					-- a handle or an opaque struct, passed by value; View's members are readonly already
					add(typename, { func = func, name = pascal(drop_word(func.name, word)), opts = {
						self = self,
						readonly = self == "this" and not netfx,
					} })
				end
			end
		end
	end

	local function yield_default(func, typename)
		if func.comments ~= nil then
			yield("/// <summary>")
			for _, line in ipairs(func.comments) do
				yield("/// " .. doc_text(rename_args(func, line), func))
			end
			yield("/// </summary>")
		end
		if not netfx then
			-- written here, not IDL prose, so not escaped
			yield("/// <remarks>")
			yield("/// <c>default(" .. typename .. ")</c>, and the elements of a new array, aren't constructed, and are zero.")
			yield("/// </remarks>")
			yield("public " .. typename .. "()")
			yield("{")
			yield("\t" .. native() .. func.cname .. "(ref this);")
			yield("}")
			return
		end
		yield("public static " .. typename .. " Default")
		yield("{")
		yield("\tget")
		yield("\t{")
		yield("\t\tvar value = new " .. typename .. "();")
		yield("\t\t" .. native() .. func.cname .. "(ref value);")
		yield("\t\treturn value;")
		yield("\t}")
		yield("}")
	end

	local function yield_methods(list)
		for ii, method in ipairs(list) do
			for jj, variant in ipairs(api_forms(method.func)) do
				if ii > 1 or jj > 1 then
					yield("")
				end
				yield_indented(yield_api, method.func, variant.form, method.name, method.opts, variant.memory, variant.elem)
			end
		end
	end

	local lines = {}
	local co = coroutine.wrap(function()
		yield(view_template)
		yield("")
		for _, typename in ipairs(order) do
			-- every part of a partial type has to agree on `readonly`
			yield("public " .. (typename == "View" and "readonly " or "") .. "partial struct " .. typename)
			yield("{")
			if defaults[typename] then
				yield_indented(yield_default, defaults[typename], typename)
				if #methods[typename] > 0 then
					yield("")
				end
			end
			yield_methods(methods[typename])
			yield("}")
			yield("")
		end
		for _, typename in ipairs(extension_order) do
			yield("/// <summary>")
			yield("/// The member functions of <see cref=\"" .. typename .. "\"/> that return it, to chain as in C++.")
			yield("/// </summary>")
			yield("public static class " .. typename .. "Extensions")
			yield("{")
			yield_methods(extensions[typename])
			yield("}")
			yield("")
		end
		for _, typ in ipairs(idl.types) do
			local pair = scopes()[typ.name]
			if pair then
				yield_scope(pair, methods[typ.name] or {})
				yield("")
			end
		end
	end)
	for line in co do
		lines[#lines+1] = line
	end

	return table.concat(lines, "\n")
end

-- The C# types of what bgfx passes a virtual function, as the delegate its thunk is called
-- through declares them: blittable, so nothing is marshalled. A C bool is a byte.
local vfunc_primitives = {
	int8_t = "sbyte", int16_t = "short", int32_t = "int", int64_t = "long",
	uint8_t = "byte", uint16_t = "ushort", uint32_t = "uint", uint64_t = "ulong",
	float = "float", double = "double", size_t = "UIntPtr", bool = "byte", void = "void",
}

local function vfunc_native_type(arg)
	if arg.fulltype == "size_t" then
		return uintptr()
	elseif vfunc_primitives[arg.fulltype] then
		return vfunc_primitives[arg.fulltype]
	elseif hasSuffix(arg.fulltype, "::Enum") then
		return (arg.fulltype:gsub("::Enum$", ""))
	elseif hasSuffix(arg.fulltype, "*") or arg.fulltype == "va_list" or arg.fulltype == "JobFn" then
		return intptr()
	end
	return nil
end

-- Drops the full stop a sentence of IDL prose ends with, to go on with it.
local function unstop(text)
	return (text:gsub("%.$", ""))
end

-- The parameters of a virtual function's method, each with the expression its thunk passes for
-- it. Most arguments are a parameter each. A buffer and its size are a span, a `printf` format
-- and its va_list the message they format, and a job function and its user data a Job.
local function vfunc_params(func)
	local params = {}
	local args = func.args
	local ii = 1
	while ii <= #args do
		local arg, next_arg = args[ii], args[ii + 1]
		local name = param_name(arg.name)
		local comment = arg.comment and table.concat(arg.comment, " ")
		local p
		if (arg.fulltype == "void*" or arg.fulltype == "const void*") and next_arg ~= nil
			and next_arg.name == "_size" and next_arg.fulltype == "uint32_t" then
			local span = arg.fulltype == "void*" and "Span<byte>" or "ReadOnlySpan<byte>"
			local size = next_arg.comment and table.concat(next_arg.comment, " ")
			p = { type = span, name = name, consumes = 2,
				expr = "new " .. span .. "((void*)" .. name .. ", checked((int)" .. param_name(next_arg.name) .. "))",
				doc = comment and size and (unstop(comment) .. "; its length is the "
					.. unstop(size):gsub("^%u", string.lower) .. ".") or comment }
		elseif arg.fulltype == "const char*" and next_arg ~= nil and next_arg.fulltype == "va_list" then
			p = { type = "string", name = "message", consumes = 2,
				expr = "bgfx.FormatVargs(" .. name .. ", " .. param_name(next_arg.name) .. ")",
				doc = "The message, formatted by the C runtime's `vsnprintf`." }
		elseif arg.fulltype == "JobFn" and next_arg ~= nil and next_arg.fulltype == "void*" then
			p = { type = "Job", name = "job", consumes = 2,
				expr = "new Job(" .. name .. ", " .. param_name(next_arg.name) .. ")",
				doc = comment and (unstop(comment) .. ", with its user data.") }
		elseif arg.fulltype == "const char*" then
			-- a source file's path, the IDL's `literal`, is decoded once, not on every call
			p = { type = "string", name = name, doc = comment,
				expr = "bgfx." .. (arg.literal and "LiteralToString" or "Utf8ToString") .. "(" .. name .. ")" }
		elseif arg.fulltype == "bool" then
			p = { type = "bool", name = name, expr = name .. " != 0", doc = comment }
		elseif vfunc_native_type(arg) ~= nil and arg.fulltype ~= "va_list" and arg.fulltype ~= "JobFn" then
			p = { type = vfunc_native_type(arg), name = name, expr = name, doc = comment }
		else
			warn("No C# type for " .. arg.fulltype .. ", so " .. func.class .. " isn't implemented in C#")
			return nil
		end
		p.arg = arg
		params[#params+1] = p
		ii = ii + (p.consumes or 1)
	end
	return params
end

-- A virtual function's method returns what C does, a C bool as a bool.
local function vfunc_return_type(func)
	return func.ret.fulltype == "bool" and "bool" or vfunc_native_type(func.ret)
end

local function yield_vfunc_doc(func, params)
	if func.comments == nil then
		return
	end

	-- IDL prose names arguments `_name`: spelled as the parameter they're passed as
	local renamed = {}
	for _, arg in ipairs(func.args) do
		renamed[arg.name] = doc_name(arg.name)
	end
	for _, p in ipairs(params) do
		renamed[p.arg.name] = doc_name(p.name)
	end
	local function rename(text)
		return doc_text(method_names((text:gsub("%f[%w_]_(%w+)%f[^%w_]", function(name)
			return renamed["_" .. name]
		end)), func.class), func)
	end

	yield("/// <summary>")
	for _, line in ipairs(func.comments) do
		yield("/// " .. rename(line))
	end
	yield("/// </summary>")
	yield("///")
	local any = false
	for _, p in ipairs(params) do
		if p.doc ~= nil then
			yield("/// <param name=\"" .. doc_name(p.name) .. "\">" .. rename(p.doc) .. "</param>")
			any = true
		end
	end
	if any then
		yield("///")
	end
	if func.ret.comment ~= nil then
		yield("/// <returns>" .. rename(table.concat(func.ret.comment, " ")) .. "</returns>")
		yield("///")
	end
end

-- An abstract method for each virtual function C++ requires, and a virtual one with C++'s
-- default for each the IDL marks optional: 0, false, nothing done, or for parallelFor, the
-- job run over all `num` elements on the calling thread. bgfx does the same without calling
-- the method when a class doesn't override it, so the default is there for an override's base
-- call.
local function job_params(params)
	local job, num
	for _, p in ipairs(params) do
		job = job or (p.type == "Job" and p.name)
		num = num or (p.arg.name == "_num" and p.name)
	end
	return job, num
end

-- Whether a virtual function's method has a default: it's optional, and a job it's handed has
-- a `num` to run over.
local function has_default(func, params)
	local job, num = job_params(params)
	return func.optional and (not job or num) and true or false
end

local function yield_vfunc_method(func, params)
	local decls = {}
	for _, p in ipairs(params) do
		decls[#decls+1] = p.type .. " " .. p.name
	end
	local job, num = job_params(params)

	local ret = vfunc_return_type(func)
	local signature = ret .. " " .. params.csname .. "(" .. table.concat(decls, ", ") .. ")"
	yield_vfunc_doc(func, params)
	if not has_default(func, params) then
		if func.optional then
			warn(func.class .. "." .. func.name .. " has no `num` to run its job over, so it has no default")
		end
		yield("protected abstract " .. signature .. ";")
		return
	end

	yield("protected virtual " .. signature)
	if job then
		yield("\t=> " .. job .. ".Invoke(0, " .. num .. ");")
	elseif ret == "void" then
		yield("{")
		yield("}")
	else
		yield("\t=> " .. (ret == "bool" and "false" or ret == intptr() and nullptr() or "0") .. ";")
	end
end

-- The delegate a virtual function is called through, and the thunk it calls: the method, on the
-- object the C interface holds.
local function yield_vfunc_thunk(func, params)
	local natives, args = { intptr() .. " self" }, {}
	for _, arg in ipairs(func.args) do
		natives[#natives+1] = vfunc_native_type(arg) .. " " .. param_name(arg.name)
	end
	for _, p in ipairs(params) do
		args[#args+1] = p.expr
	end

	local ret = vfunc_native_type(func.ret)
	local native = "(" .. table.concat(natives, ", ") .. ")"
	local call = "Of(self)." .. params.csname .. "(" .. table.concat(args, ", ") .. ")"
	if func.ret.fulltype == "bool" then
		call = "return " .. call .. " ? (byte)1 : (byte)0"
	elseif ret ~= "void" then
		call = "return " .. call
	end

	-- For .NET 10 the thunk is called by its address, which a delegate kept alive gave before
	if netfx then
		yield("[UnmanagedFunctionPointer(CallingConvention.Cdecl)]")
		yield("private delegate " .. ret .. " " .. pascal(func.name) .. "Fn" .. native .. ";")
		yield("")
	else
		yield("[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]")
	end
	yield("private static " .. ret .. " " .. pascal(func.name) .. "Thunk" .. native)
	yield("{")
	yield("\ttry")
	yield("\t{")
	yield("\t\t" .. call .. ";")
	yield("\t}")
	yield("\tcatch (Exception exception)")
	yield("\t{")
	yield("\t\tThrew(exception);")
	if ret ~= "void" then
		yield("\t\treturn default;")
	end
	yield("\t}")
	yield("}")
end

-- The struct the interface is handed to bgfx through, for the class's remarks: Init.Callback.
local function interface_member(iface)
	for _, typ in ipairs(idl.types) do
		for _, member in ipairs(typ.struct or {}) do
			if interface_of(member.fulltype) == iface then
				return struct_name(typ) .. "." .. field_name(member.name)
			end
		end
	end
	return nil
end

local job_template = [[
/// <summary>
/// The work bgfx hands <see cref="Callback.ParallelFor"/>: a job function, `bgfx::JobFn`, and the
/// user data it's called with.
/// </summary>
public readonly unsafe struct Job
{
	private readonly IntPtr fn;
	private readonly IntPtr userData;

	internal Job(IntPtr fn, IntPtr userData)
	{
		this.fn = fn;
		this.userData = userData;
	}

	/// <summary>
	/// Processes elements in range [begin, end). Call it from any thread, once for each piece
	/// of the range.
	/// </summary>
	/// <param name="begin">First element of range.</param>
	/// <param name="end">One past last element of range.</param>
	/// <exception cref="InvalidOperationException">The job is <c>default</c>, not one bgfx handed out.</exception>
	public void Invoke(uint begin, uint end)
	{
		if (fn == IntPtr.Zero)
		{
			throw new InvalidOperationException("The job is default, not one bgfx handed out, and has nothing to run.");
		}

		var last = lastFn;
		if (last == null || last.Item1 != fn)
		{
			last = Tuple.Create(fn, Marshal.GetDelegateForFunctionPointer<JobFn>(fn));
			lastFn = last;
		}

		last.Item2(begin, end, userData);
	}

	// JobFn is opaque to the IDL, which would otherwise declare it in the C header a second
	// time. bgfx has few job functions, so the delegate for the last one called is kept.
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void JobFn(uint begin, uint end, IntPtr userData);

	private static Tuple<IntPtr, JobFn> lastFn;
}]]

-- For .NET 10, the job function is called through a function pointer.
local job_template_modern = [[
/// <summary>
/// The work bgfx hands <see cref="Callback.ParallelFor"/>: a job function, `bgfx::JobFn`, and the
/// user data it's called with.
/// </summary>
public readonly unsafe struct Job
{
	// JobFn is opaque to the IDL, which would otherwise declare it in the C header a second time.
	private readonly delegate* unmanaged[Cdecl]<uint, uint, void*, void> fn;
	private readonly void* userData;

	internal Job(nint fn, nint userData)
	{
		this.fn = (delegate* unmanaged[Cdecl]<uint, uint, void*, void>)fn;
		this.userData = (void*)userData;
	}

	/// <summary>
	/// Processes elements in range [begin, end). Call it from any thread, once for each piece
	/// of the range.
	/// </summary>
	/// <param name="begin">First element of range.</param>
	/// <param name="end">One past last element of range.</param>
	/// <exception cref="InvalidOperationException">The job is <c>default</c>, not one bgfx handed out.</exception>
	public void Invoke(uint begin, uint end)
	{
		if (fn == null)
		{
			throw new InvalidOperationException("The job is default, not one bgfx handed out, and has nothing to run.");
		}

		fn(begin, end, userData);
	}
}]]

-- For .NET 10, the C interface of an interface the application implements, and how it's made: a
-- vtbl of function pointers, each the address of an UnmanagedCallersOnly thunk, or null for an
-- optional method the class doesn't override, and the object as a GCHandle<T>, in native memory.
-- Nothing has to be kept alive for the thunks to be called. Whether a class overrides a method
-- is the declaring type of the method a delegate for it is made for, as in the netfx bindings,
-- with the delegate's type the compiler's.
local function yield_interface_vtbl(class, vfuncs, all_params, any_default)
	yield("// The C vtbl: a thunk for each virtual function, in its order.")
	yield("private struct Vtbl")
	yield("{")
	for _, func in ipairs(vfuncs) do
		local types = { "nint" }
		for _, arg in ipairs(func.args) do
			types[#types+1] = vfunc_native_type(arg)
		end
		types[#types+1] = vfunc_native_type(func.ret)
		yield("\tpublic delegate* unmanaged[Cdecl]<" .. table.concat(types, ", ") .. "> "
			.. (csKeywords[func.name] and "@" or "") .. func.name .. ";")
	end
	yield("}")
	yield("")
	yield("// The vtbl of each class derived from this one, by the class.")
	yield("private static readonly System.Collections.Generic.Dictionary<Type, nint> vtbls = new();")
	yield("")
	yield("private static Vtbl* VtblOf(" .. class .. " value)")
	yield("{")
	yield("\tlock (vtbls)")
	yield("\t{")
	yield("\t\tif (!vtbls.TryGetValue(value.GetType(), out nint found))")
	yield("\t\t{")
	yield("\t\t\tvar vtbl = (Vtbl*)NativeMemory.Alloc((nuint)sizeof(Vtbl));")
	for ii, func in ipairs(vfuncs) do
		local entry = "&" .. pascal(func.name) .. "Thunk"
		if has_default(func, all_params[ii]) then
			entry = "Overrides(value." .. all_params[ii].csname .. ") ? " .. entry .. " : null"
		end
		yield("\t\t\tvtbl->" .. (csKeywords[func.name] and "@" or "") .. func.name .. " = " .. entry .. ";")
	end
	yield("\t\t\tfound = (nint)vtbl;")
	yield("\t\t\tvtbls.Add(value.GetType(), found);")
	yield("\t\t}")
	yield("")
	yield("\t\treturn (Vtbl*)found;")
	yield("\t}")
	yield("}")
	yield("")
	if any_default then
		yield("// Whether the method a delegate was made for, which is the override when there's one, is")
		yield("// declared by a class derived from this one.")
		yield("private static bool Overrides(Delegate method)")
		yield("\t=> method.Method.DeclaringType != typeof(" .. class .. ");")
		yield("")
	end
	yield("// The C interface bgfx is handed: the vtbl, and then this object.")
	yield("private struct Interface")
	yield("{")
	yield("\tpublic Vtbl* Vtbl;")
	yield("\tpublic GCHandle<" .. class .. "> Object;")
	yield("}")
	yield("")
	yield("private nint self;")
	yield("")
	yield("internal static nint InterfaceOf(" .. class .. "? value)")
	yield("{")
	yield("\tif (value == null)")
	yield("\t{")
	yield("\t\treturn 0;")
	yield("\t}")
	yield("")
	yield("\tif (value.self == 0)")
	yield("\t{")
	yield("\t\tvar created = (Interface*)NativeMemory.Alloc((nuint)sizeof(Interface));")
	yield("\t\tcreated->Vtbl = VtblOf(value);")
	yield("\t\tcreated->Object = new GCHandle<" .. class .. ">(value);")
	yield("\t\tif (System.Threading.Interlocked.CompareExchange(ref value.self, (nint)created, 0) != 0)")
	yield("\t\t{")
	yield("\t\t\tcreated->Object.Dispose();")
	yield("\t\t\tNativeMemory.Free(created);")
	yield("\t\t}")
	yield("\t}")
	yield("")
	yield("\treturn value.self;")
	yield("}")
	yield("")
	yield("// The object a C interface holds, or null when this class didn't make the C interface, and")
	yield("// it holds no object: its vtbl isn't one of this class's.")
	yield("internal static " .. class .. "? FromInterface(nint self)")
	yield("{")
	yield("\tif (self == 0)")
	yield("\t{")
	yield("\t\treturn null;")
	yield("\t}")
	yield("")
	yield("\tlock (vtbls)")
	yield("\t{")
	yield("\t\tif (!vtbls.ContainsValue((nint)((Interface*)self)->Vtbl))")
	yield("\t\t{")
	yield("\t\t\treturn null;")
	yield("\t\t}")
	yield("\t}")
	yield("")
	yield("\treturn Of(self);")
	yield("}")
	yield("")
	yield("// The object the C interface bgfx called through holds, which this class made.")
	yield("private static " .. class .. " Of(nint self)")
	yield("\t=> ((Interface*)self)->Object.Target;")
	yield("")
	yield("// An exception can't unwind through bgfx, which called the thunk.")
	yield("private static void Threw(Exception exception)")
	yield("\t=> Environment.FailFast(\"A bgfx " .. class .. " threw \" + exception.GetType() + \": \" + exception.Message, exception);")
end

-- An interface the application implements, CallbackI, as an abstract class C# derives from,
-- Callback. bgfx calls it through a C interface: a vtbl pointer, here followed by the object's
-- GCHandle. The vtbl is the class's thunks, in static fields so they're never collected, each
-- calling the method of the object the C interface holds. Each class derived from it has a
-- vtbl of its own, where an optional method the class doesn't override has no entry: bgfx then
-- does what C++ does by default, without calling C#. The C interface is allocated the first
-- time the object is handed to bgfx, and kept with it for as long as the process runs: bgfx
-- keeps it until shutdown, and can be initialized again with it.
local function yield_interface(iface)
	local class = interface_class(iface)
	local vfuncs, all_params = vfuncs_of(iface.name), {}
	local any_default = false
	for ii, func in ipairs(vfuncs) do
		all_params[ii] = vfunc_params(func)
		if all_params[ii] == nil then
			return
		end
		all_params[ii].csname = vfunc_csname(func)
		any_default = any_default or has_default(func, all_params[ii])
	end

	local lines = {}
	for _, line in ipairs(iface.comments or {}) do
		lines[#lines+1] = method_names(line, iface.name)
	end
	yield_summary(lines)
	-- written here, not IDL prose, so not escaped
	yield("/// <remarks>")
	local member = interface_member(iface)
	if member ~= nil then
		yield("/// Derive from it, and hand it to bgfx with <see cref=\"" .. member .. "\"/>.")
	end
	if any_default then
		yield("/// A virtual method the class doesn't override isn't called: bgfx does what it would.")
	end
	yield("/// bgfx calls it from native code, which an exception thrown from one of its methods can't")
	yield("/// unwind through: it ends the process with <see cref=\"Environment.FailFast(string, Exception)\"/>.")
	yield("/// Once handed to bgfx, it's kept for as long as the process runs.")
	yield("/// </remarks>")
	yield("public abstract unsafe class " .. class)
	yield("{")
	for ii, func in ipairs(vfuncs) do
		yield_indented(yield_vfunc_method, func, all_params[ii])
		yield("")
	end
	for ii, func in ipairs(vfuncs) do
		yield_indented(yield_vfunc_thunk, func, all_params[ii])
		yield("")
	end
	if not netfx then
		yield_indented(yield_interface_vtbl, class, vfuncs, all_params, any_default)
		yield("}")
		return
	end
	yield("\t// The thunks, in the order of the C vtbl, in fields so they're never collected.")
	for _, func in ipairs(vfuncs) do
		yield("\tprivate static readonly " .. pascal(func.name) .. "Fn " .. (csKeywords[func.name] and "@" or "") .. func.name .. " = " .. pascal(func.name) .. "Thunk;")
	end
	yield("")
	if any_default then
		yield("\t// The virtual methods, for telling whether a class overrides one.")
		for ii, func in ipairs(vfuncs) do
			if has_default(func, all_params[ii]) then
				local decls = {}
				for _, p in ipairs(all_params[ii]) do
					decls[#decls+1] = p.type .. " " .. p.name
				end
				yield("\tprivate delegate " .. vfunc_return_type(func) .. " " .. all_params[ii].csname .. "Method("
					.. table.concat(decls, ", ") .. ");")
			end
		end
		yield("")
	end
	yield("\t// The vtbl of each class derived from this one, by the class.")
	yield("\tprivate static readonly System.Collections.Generic.Dictionary<Type, IntPtr> vtbls")
	yield("\t\t= new System.Collections.Generic.Dictionary<Type, IntPtr>();")
	yield("")
	yield("\tprivate static IntPtr VtblOf(" .. class .. " value)")
	yield("\t{")
	yield("\t\tlock (vtbls)")
	yield("\t\t{")
	yield("\t\t\tif (!vtbls.TryGetValue(value.GetType(), out IntPtr vtbl))")
	yield("\t\t\t{")
	yield("\t\t\t\tvar entries = (IntPtr*)Marshal.AllocHGlobal(" .. #vfuncs .. " * sizeof(IntPtr));")
	for ii, func in ipairs(vfuncs) do
		local field = (csKeywords[func.name] and "@" or "") .. func.name
		local entry = "Marshal.GetFunctionPointerForDelegate(" .. field .. ")"
		if has_default(func, all_params[ii]) then
			local csname = all_params[ii].csname
			entry = "Overrides(new " .. csname .. "Method(value." .. csname .. ")) ? " .. entry .. " : IntPtr.Zero"
		end
		yield("\t\t\t\tentries[" .. (ii - 1) .. "] = " .. entry .. ";")
	end
	yield("\t\t\t\tvtbl = (IntPtr)entries;")
	yield("\t\t\t\tvtbls.Add(value.GetType(), vtbl);")
	yield("\t\t\t}")
	yield("")
	yield("\t\t\treturn vtbl;")
	yield("\t\t}")
	yield("\t}")
	yield("")
	if any_default then
		yield("\t// Whether the method a delegate was made for, which is the override when there's one, is")
		yield("\t// declared by a class derived from this one.")
		yield("\tprivate static bool Overrides(Delegate method)")
		yield("\t\t=> method.Method.DeclaringType != typeof(" .. class .. ");")
		yield("")
	end
	yield("\t// The C interface bgfx is handed: the vtbl, and then this object's GCHandle.")
	yield("\tprivate IntPtr self;")
	yield("")
	yield("\tinternal static IntPtr InterfaceOf(" .. class .. " value)")
	yield("\t{")
	yield("\t\tif (value == null)")
	yield("\t\t{")
	yield("\t\t\treturn IntPtr.Zero;")
	yield("\t\t}")
	yield("")
	yield("\t\tif (value.self == IntPtr.Zero)")
	yield("\t\t{")
	yield("\t\t\tvar created = (IntPtr*)Marshal.AllocHGlobal(2 * sizeof(IntPtr));")
	yield("\t\t\tcreated[0] = VtblOf(value);")
	yield("\t\t\tcreated[1] = GCHandle.ToIntPtr(GCHandle.Alloc(value));")
	yield("\t\t\tif (System.Threading.Interlocked.CompareExchange(ref value.self, (IntPtr)created, IntPtr.Zero) != IntPtr.Zero)")
	yield("\t\t\t{")
	yield("\t\t\t\tGCHandle.FromIntPtr(created[1]).Free();")
	yield("\t\t\t\tMarshal.FreeHGlobal((IntPtr)created);")
	yield("\t\t\t}")
	yield("\t\t}")
	yield("")
	yield("\t\treturn value.self;")
	yield("\t}")
	yield("")
	yield("\t// The object a C interface holds, or null when this class didn't make the C interface, and")
	yield("\t// it holds no object: its vtbl isn't one of this class's.")
	yield("\tinternal static " .. class .. " FromInterface(IntPtr self)")
	yield("\t{")
	yield("\t\tif (self == IntPtr.Zero)")
	yield("\t\t{")
	yield("\t\t\treturn null;")
	yield("\t\t}")
	yield("")
	yield("\t\tlock (vtbls)")
	yield("\t\t{")
	yield("\t\t\tif (!vtbls.ContainsValue(*(IntPtr*)self))")
	yield("\t\t\t{")
	yield("\t\t\t\treturn null;")
	yield("\t\t\t}")
	yield("\t\t}")
	yield("")
	yield("\t\treturn Of(self);")
	yield("\t}")
	yield("")
	yield("\t// The object the C interface bgfx called through holds, which this class made.")
	yield("\tprivate static " .. class .. " Of(IntPtr self)")
	yield("\t\t=> (" .. class .. ")GCHandle.FromIntPtr(((IntPtr*)self)[1]).Target;")
	yield("")
	yield("\t// An exception can't unwind through bgfx, which called the thunk.")
	yield("\tprivate static void Threw(Exception exception)")
	yield("\t\t=> Environment.FailFast(\"A bgfx " .. class .. " threw \" + exception.GetType() + \": \" + exception.Message, exception);")
	yield("}")
end

-- Whether a virtual function is handed a job function, which C# calls through a Job.
local function uses_job()
	for _, func in ipairs(idl.vfuncs) do
		for _, arg in ipairs(func.args) do
			if arg.fulltype == "JobFn" then
				return true
			end
		end
	end
	return false
end

sections.interfaces = function()
	local lines = {}
	local co = coroutine.wrap(function()
		if uses_job() then
			yield(netfx and job_template or job_template_modern)
			yield("")
		end
		for _, iface in ipairs(idl.interfaces) do
			if #vfuncs_of(iface.name) > 0 then
				yield_interface(iface)
				yield("")
			end
		end
	end)
	for line in co do
		lines[#lines+1] = line
	end

	return table.concat(lines, "\n")
end

-- What one run of the generator works out as it goes, started afresh for the next: the flag
-- types FlagBlock combines, and the names doc comments are written with, which depend on the
-- target.
reset = function()
	for _, v in ipairs(combined) do
		combined[v] = {}
	end
	lastCombinedFlag = nil
	doc_types, doc_funcs = nil, nil
	declared_lengths = {}
	doc_scopes = setmetatable({}, { __mode = "k" })
end

-- printtable("idl types", idl.types)
-- printtable("idl funcs", idl.funcs)

function gen.write(codes, outputfile)
	local out = assert(io.open(outputfile, "wb"))
	out:write(codes)
	out:close()
	print("Generating: " .. outputfile)
end

local target = ...
if target == nil or target == "netfx" then
	-- run `lua bindings-cs.lua`, or `lua bindings-cs.lua netfx`, in command line
	print(gen.gen(target))
end

return gen
