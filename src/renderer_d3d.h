/*
 * Copyright 2011-2026 Branimir Karadzic. All rights reserved.
 * License: https://github.com/bkaradzic/bgfx/blob/master/LICENSE
 */

#ifndef BGFX_RENDERER_D3D_H_HEADER_GUARD
#define BGFX_RENDERER_D3D_H_HEADER_GUARD

#include "renderer.h"

#define DX_CHECK_EXTRA_F ""
#define DX_CHECK_EXTRA_ARGS

#ifndef DXGI_ERROR_NOT_CURRENTLY_AVAILABLE
#	define DXGI_ERROR_NOT_CURRENTLY_AVAILABLE HRESULT(0x887A0022)
#endif // DXGI_ERROR_NOT_CURRENTLY_AVAILABLE

#define DXGI_FORMAT_ASTC_4X4_TYPELESS     DXGI_FORMAT(133)
#define DXGI_FORMAT_ASTC_4X4_UNORM        DXGI_FORMAT(134)
#define DXGI_FORMAT_ASTC_4X4_UNORM_SRGB   DXGI_FORMAT(135)
#define DXGI_FORMAT_ASTC_5X4_TYPELESS     DXGI_FORMAT(137)
#define DXGI_FORMAT_ASTC_5X4_UNORM        DXGI_FORMAT(138)
#define DXGI_FORMAT_ASTC_5X4_UNORM_SRGB   DXGI_FORMAT(139)
#define DXGI_FORMAT_ASTC_5X5_TYPELESS     DXGI_FORMAT(141)
#define DXGI_FORMAT_ASTC_5X5_UNORM        DXGI_FORMAT(142)
#define DXGI_FORMAT_ASTC_5X5_UNORM_SRGB   DXGI_FORMAT(143)
#define DXGI_FORMAT_ASTC_6X5_TYPELESS     DXGI_FORMAT(145)
#define DXGI_FORMAT_ASTC_6X5_UNORM        DXGI_FORMAT(146)
#define DXGI_FORMAT_ASTC_6X5_UNORM_SRGB   DXGI_FORMAT(147)
#define DXGI_FORMAT_ASTC_6X6_TYPELESS     DXGI_FORMAT(149)
#define DXGI_FORMAT_ASTC_6X6_UNORM        DXGI_FORMAT(150)
#define DXGI_FORMAT_ASTC_6X6_UNORM_SRGB   DXGI_FORMAT(151)
#define DXGI_FORMAT_ASTC_8X5_TYPELESS     DXGI_FORMAT(153)
#define DXGI_FORMAT_ASTC_8X5_UNORM        DXGI_FORMAT(154)
#define DXGI_FORMAT_ASTC_8X5_UNORM_SRGB   DXGI_FORMAT(155)
#define DXGI_FORMAT_ASTC_8X6_TYPELESS     DXGI_FORMAT(157)
#define DXGI_FORMAT_ASTC_8X6_UNORM        DXGI_FORMAT(158)
#define DXGI_FORMAT_ASTC_8X6_UNORM_SRGB   DXGI_FORMAT(159)
#define DXGI_FORMAT_ASTC_8X8_TYPELESS     DXGI_FORMAT(161)
#define DXGI_FORMAT_ASTC_8X8_UNORM        DXGI_FORMAT(162)
#define DXGI_FORMAT_ASTC_8X8_UNORM_SRGB   DXGI_FORMAT(163)
#define DXGI_FORMAT_ASTC_10X5_TYPELESS    DXGI_FORMAT(165)
#define DXGI_FORMAT_ASTC_10X5_UNORM       DXGI_FORMAT(166)
#define DXGI_FORMAT_ASTC_10X5_UNORM_SRGB  DXGI_FORMAT(167)
#define DXGI_FORMAT_ASTC_10X6_TYPELESS    DXGI_FORMAT(169)
#define DXGI_FORMAT_ASTC_10X6_UNORM       DXGI_FORMAT(170)
#define DXGI_FORMAT_ASTC_10X6_UNORM_SRGB  DXGI_FORMAT(171)
#define DXGI_FORMAT_ASTC_10X8_TYPELESS    DXGI_FORMAT(173)
#define DXGI_FORMAT_ASTC_10X8_UNORM       DXGI_FORMAT(174)
#define DXGI_FORMAT_ASTC_10X8_UNORM_SRGB  DXGI_FORMAT(175)
#define DXGI_FORMAT_ASTC_10X10_TYPELESS   DXGI_FORMAT(177)
#define DXGI_FORMAT_ASTC_10X10_UNORM      DXGI_FORMAT(178)
#define DXGI_FORMAT_ASTC_10X10_UNORM_SRGB DXGI_FORMAT(179)
#define DXGI_FORMAT_ASTC_12X10_TYPELESS   DXGI_FORMAT(181)
#define DXGI_FORMAT_ASTC_12X10_UNORM      DXGI_FORMAT(182)
#define DXGI_FORMAT_ASTC_12X10_UNORM_SRGB DXGI_FORMAT(183)
#define DXGI_FORMAT_ASTC_12X12_TYPELESS   DXGI_FORMAT(185)
#define DXGI_FORMAT_ASTC_12X12_UNORM      DXGI_FORMAT(186)
#define DXGI_FORMAT_ASTC_12X12_UNORM_SRGB DXGI_FORMAT(187)

namespace bgfx
{
#if BX_PLATFORM_LINUX || BX_PLATFORM_WINDOWS || BX_PLATFORM_WINRT
	typedef ::IUnknown IUnknown;
#else
	typedef ::IGraphicsUnknown IUnknown;
#endif // BX_PLATFORM_WINDOWS || BX_PLATFORM_WINRT

	inline constexpr uint32_t toPixColor(uint32_t _abgr)
	{
		// ABGR -> BGRA
		return (_abgr >> 8) | (_abgr << 24);
	}

	inline bool isDebuggerAttached()
	{
#if BX_PLATFORM_WINDOWS || BX_PLATFORM_WINRT
		return !!::IsDebuggerPresent();
#else
		return false;
#endif // BX_PLATFORM_WINDOWS || BX_PLATFORM_WINRT
	}

	/// Returns the length of `_str` less a UTF-8 sequence cut short at its end, as truncating
	/// it to fit a buffer can leave one, or the length of `_str` when it doesn't end in one.
	inline int32_t trimUtf8Tail(const bx::StringView& _str)
	{
		const uint8_t* ptr = (const uint8_t*)_str.getPtr();
		const int32_t  len = _str.getLength();

		for (int32_t ii = len-1, num = 1; 0 <= ii && 4 > num; --ii, ++num)
		{
			const uint8_t ch = ptr[ii];

			if (0x80 != (ch & 0xc0) )
			{
				// The lead byte, and the length of the sequence it begins.
				const int32_t seqLen = 0xc0 == (ch & 0xe0) ? 2
					: 0xe0 == (ch & 0xf0) ? 3
					: 0xf0 == (ch & 0xf8) ? 4
					: 1
					;

				return seqLen > num ? ii : len;
			}
		}

		return len;
	}

	/// Converts UTF-8 to the NUL terminated wide string D3D debug names and annotations take.
	/// When `_str` isn't valid UTF-8 its bytes are taken as Latin-1, which is how `mbstowcs`
	/// read them in the C runtime's default locale, unless all that's wrong is a sequence cut
	/// short at the end and what's before it is UTF-8 that isn't plain ASCII: then the cut
	/// sequence is dropped. `_max` must be greater than the length of `_str`. Returns the
	/// number of wide characters written, not counting the terminator.
	inline int32_t utf8ToWide(wchar_t* _out, int32_t _max, const bx::StringView& _str)
	{
		BX_ASSERT(_max > _str.getLength(), "Wide string buffer is too small (%d), needs %d.", _max, _str.getLength()+1);

		uint16_t* utf16 = sizeof(wchar_t) == sizeof(uint16_t)
			? reinterpret_cast<uint16_t*>(_out)
			: (uint16_t*)BX_STACK_ALLOC(_max*sizeof(uint16_t) )
			;

		int32_t len = bx::toUtf16(utf16, _max, _str) - 1;

		if (0 > len)
		{
			// A name truncated to fit a buffer can end part way through a sequence. Plain ASCII
			// before it doesn't make the name UTF-8, Latin-1 has it too.
			const bx::StringView head(_str.getPtr(), trimUtf8Tail(_str) );
			const uint8_t* ptr = (const uint8_t*)head.getPtr();

			bool ascii = true;
			for (int32_t ii = 0; ii < head.getLength() && ascii; ++ii)
			{
				ascii = 0x80 > ptr[ii];
			}

			if (!ascii
			&&  head.getLength() < _str.getLength() )
			{
				len = bx::toUtf16(utf16, _max, head) - 1;
			}
		}

		if (0 > len)
		{
			const uint8_t* ptr = (const uint8_t*)_str.getPtr();
			len = bx::min(_str.getLength(), _max-1);

			for (int32_t ii = 0; ii < len; ++ii)
			{
				_out[ii] = wchar_t(ptr[ii]);
			}

			_out[len] = L'\0';
		}
		else if constexpr (sizeof(wchar_t) != sizeof(uint16_t) )
		{
			// wchar_t is UTF-32 here (Linux), join surrogate pairs.
			len = 0;

			for (const uint16_t* ptr = utf16; 0 != *ptr; ++ptr)
			{
				uint32_t codePoint = *ptr;

				if (codePoint >= 0xd800
				&&  codePoint <= 0xdbff)
				{
					codePoint = 0x10000 + ( (codePoint - 0xd800) << 10) + (*++ptr - 0xdc00);
				}

				_out[len++] = wchar_t(codePoint);
			}

			_out[len] = L'\0';
		}

		return len;
	}

#define _DX_CHECK(_call)                                                                   \
			BX_MACRO_BLOCK_BEGIN                                                           \
				HRESULT __hr__ = _call;                                                    \
				BX_ASSERT(SUCCEEDED(__hr__), #_call " FAILED 0x%08x" DX_CHECK_EXTRA_F "\n" \
					, (uint32_t)__hr__                                                     \
					DX_CHECK_EXTRA_ARGS                                                    \
					);                                                                     \
			BX_MACRO_BLOCK_END

#define _DX_RELEASE(_ptr, _expected, _check)                                                                                                                 \
			BX_MACRO_BLOCK_BEGIN                                                                                                                             \
				if (NULL != (_ptr) )                                                                                                                         \
				{                                                                                                                                            \
					ULONG count = (_ptr)->Release();                                                                                                         \
					_check(isGraphicsDebuggerPresent() || _expected == count, "%p RefCount is %d (expected %d).", _ptr, count, _expected); BX_UNUSED(count); \
					_ptr = NULL;                                                                                                                             \
				}                                                                                                                                            \
			BX_MACRO_BLOCK_END

#define _DX_CHECK_REFCOUNT(_ptr, _expected)                                                                                               \
			BX_MACRO_BLOCK_BEGIN                                                                                                          \
				ULONG count = getRefCount(_ptr);                                                                                          \
				BX_ASSERT(isGraphicsDebuggerPresent() || _expected == count, "%p RefCount is %d (expected %d).", _ptr, count, _expected); \
			BX_MACRO_BLOCK_END

#define _DX_NAME(_ptr, _format, ...) setDebugObjectName(_ptr, _format, ##__VA_ARGS__)

#if BGFX_CONFIG_DEBUG
#	define DX_CHECK(_call) _DX_CHECK(_call)
#	define DX_CHECK_REFCOUNT(_ptr, _expected) _DX_CHECK_REFCOUNT(_ptr, _expected)
#else
#	define DX_CHECK(_call) _call
#	define DX_CHECK_REFCOUNT(_ptr, _expected)
#endif // BGFX_CONFIG_DEBUG

#if BGFX_CONFIG_DEBUG_OBJECT_NAME
#	define DX_NAME(_ptr, _format, ...) _DX_NAME(_ptr, _format, ##__VA_ARGS__)
#else
#	define DX_NAME(_ptr, _format, ...)
#endif // BGFX_CONFIG_DEBUG_OBJECT_NAME

#define DX_RELEASE(_ptr, _expected) _DX_RELEASE(_ptr, _expected, BX_ASSERT)
#define DX_RELEASE_W(_ptr, _expected) _DX_RELEASE(_ptr, _expected, BX_WARN)
#define DX_RELEASE_I(_ptr) _DX_RELEASE(_ptr, 0, BX_NOOP)

	typedef int     (WINAPI* PFN_D3DPERF_BEGIN_EVENT)(DWORD _color, LPCWSTR _name);
	typedef int     (WINAPI* PFN_D3DPERF_END_EVENT)();
	typedef void    (WINAPI* PFN_D3DPERF_SET_MARKER)(DWORD _color, LPCWSTR _name);
	typedef void    (WINAPI* PFN_D3DPERF_SET_REGION)(DWORD _color, LPCWSTR _name);
	typedef BOOL    (WINAPI* PFN_D3DPERF_QUERY_REPEAT_FRAME)();
	typedef void    (WINAPI* PFN_D3DPERF_SET_OPTIONS)(DWORD _options);
	typedef DWORD   (WINAPI* PFN_D3DPERF_GET_STATUS)();

#define _PIX_SETMARKER(_color, _name)    D3DPERF_SetMarker(_color, _name)
#define _PIX_BEGINEVENT(_color, _name)   D3DPERF_BeginEvent(_color, _name)
#define _PIX_ENDEVENT()                  D3DPERF_EndEvent()

#if BGFX_CONFIG_DEBUG_ANNOTATION
#	define PIX_SETMARKER(_color, _name)  _PIX_SETMARKER(_color, _name)
#	define PIX_BEGINEVENT(_color, _name) _PIX_BEGINEVENT(_color, _name)
#	define PIX_ENDEVENT()                _PIX_ENDEVENT()
#else
#	define PIX_SETMARKER(_color, _name)  BX_UNUSED(_name)
#	define PIX_BEGINEVENT(_color, _name) BX_UNUSED(_name)
#	define PIX_ENDEVENT()
#endif // BGFX_CONFIG_DEBUG_ANNOTATION

	inline bool isType(IUnknown* _interface, const GUID& _id)
	{
		IUnknown* out;
		HRESULT hr = _interface->QueryInterface(_id, (void**)&out);
		if (FAILED(hr) )
		{
			return false;
		}

		out->Release();
		return true;
	}

	inline int getRefCount(IUnknown* _interface)
	{
		_interface->AddRef();
		return _interface->Release();
	}

	template<typename Ty>
	struct StateCacheFuncT<Ty*>
	{
		static void evict(Ty* _ptr)
		{
			DX_RELEASE_W(_ptr, 0);
		}

		static void validate(Ty* _ptr, uint64_t _key)
		{
			BX_UNUSED(_ptr, _key);
			BX_ASSERT(isGraphicsDebuggerPresent()
				|| 1 == getRefCount(_ptr), "Interface ref count %d, hash %" PRIx64 "."
				, getRefCount(_ptr)
				, _key
				);
		}
	};

	template<>
	inline void release<IUnknown*>(IUnknown* _ptr)
	{
		DX_RELEASE(_ptr, 0);
	}

} // namespace bgfx

#endif // BGFX_RENDERER_D3D_H_HEADER_GUARD
