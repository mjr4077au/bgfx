/*
 * Copyright 2011-2026 Branimir Karadzic. All rights reserved.
 * License: https://github.com/bkaradzic/bgfx/blob/master/LICENSE
 */

/*
 *
 * AUTO GENERATED! DO NOT EDIT!
 *
 * Needs .NET Framework 4.7.2 or later, or any .NET Core or .NET: strings are marshalled as
 * UTF-8, which .NET Framework does from 4.7. On .NET Framework and netstandard2.0, Span<T>
 * comes from the System.Memory package.
 *
 */

using System;
using System.Runtime.InteropServices;

namespace Bgfx
{
	[Flags]
	public enum StateFlags : ulong
	{
		/// <summary>
		/// Enable R write.
		/// </summary>
		WriteR                 = 0x0000000000000001,

		/// <summary>
		/// Enable G write.
		/// </summary>
		WriteG                 = 0x0000000000000002,

		/// <summary>
		/// Enable B write.
		/// </summary>
		WriteB                 = 0x0000000000000004,

		/// <summary>
		/// Enable alpha write.
		/// </summary>
		WriteA                 = 0x0000000000000008,

		/// <summary>
		/// Enable depth write.
		/// </summary>
		WriteZ                 = 0x0000004000000000,

		/// <summary>
		/// Enable RGB write.
		/// </summary>
		WriteRgb               = 0x0000000000000007,

		/// <summary>
		/// Write all channels mask.
		/// </summary>
		WriteMask              = 0x000000400000000f,

		/// <summary>
		/// Enable depth test, less.
		/// </summary>
		DepthTestLess          = 0x0000000000000010,

		/// <summary>
		/// Enable depth test, less or equal.
		/// </summary>
		DepthTestLequal        = 0x0000000000000020,

		/// <summary>
		/// Enable depth test, equal.
		/// </summary>
		DepthTestEqual         = 0x0000000000000030,

		/// <summary>
		/// Enable depth test, greater or equal.
		/// </summary>
		DepthTestGequal        = 0x0000000000000040,

		/// <summary>
		/// Enable depth test, greater.
		/// </summary>
		DepthTestGreater       = 0x0000000000000050,

		/// <summary>
		/// Enable depth test, not equal.
		/// </summary>
		DepthTestNotequal      = 0x0000000000000060,

		/// <summary>
		/// Enable depth test, never.
		/// </summary>
		DepthTestNever         = 0x0000000000000070,

		/// <summary>
		/// Enable depth test, always.
		/// </summary>
		DepthTestAlways        = 0x0000000000000080,
		DepthTestShift         = 4,
		DepthTestMask          = 0x00000000000000f0,

		/// <summary>
		/// 0, 0, 0, 0
		/// </summary>
		BlendZero              = 0x0000000000001000,

		/// <summary>
		/// 1, 1, 1, 1
		/// </summary>
		BlendOne               = 0x0000000000002000,

		/// <summary>
		/// Rs, Gs, Bs, As
		/// </summary>
		BlendSrcColor          = 0x0000000000003000,

		/// <summary>
		/// 1-Rs, 1-Gs, 1-Bs, 1-As
		/// </summary>
		BlendInvSrcColor       = 0x0000000000004000,

		/// <summary>
		/// As, As, As, As
		/// </summary>
		BlendSrcAlpha          = 0x0000000000005000,

		/// <summary>
		/// 1-As, 1-As, 1-As, 1-As
		/// </summary>
		BlendInvSrcAlpha       = 0x0000000000006000,

		/// <summary>
		/// Ad, Ad, Ad, Ad
		/// </summary>
		BlendDstAlpha          = 0x0000000000007000,

		/// <summary>
		/// 1-Ad, 1-Ad, 1-Ad ,1-Ad
		/// </summary>
		BlendInvDstAlpha       = 0x0000000000008000,

		/// <summary>
		/// Rd, Gd, Bd, Ad
		/// </summary>
		BlendDstColor          = 0x0000000000009000,

		/// <summary>
		/// 1-Rd, 1-Gd, 1-Bd, 1-Ad
		/// </summary>
		BlendInvDstColor       = 0x000000000000a000,

		/// <summary>
		/// f, f, f, 1; f = min(As, 1-Ad)
		/// </summary>
		BlendSrcAlphaSat       = 0x000000000000b000,

		/// <summary>
		/// Blend factor
		/// </summary>
		BlendFactor            = 0x000000000000c000,

		/// <summary>
		/// 1-Blend factor
		/// </summary>
		BlendInvFactor         = 0x000000000000d000,
		BlendShift             = 12,
		BlendMask              = 0x000000000ffff000,

		/// <summary>
		/// Blend add: src + dst.
		/// </summary>
		BlendEquationAdd       = 0x0000000000000000,

		/// <summary>
		/// Blend subtract: src - dst.
		/// </summary>
		BlendEquationSub       = 0x0000000010000000,

		/// <summary>
		/// Blend reverse subtract: dst - src.
		/// </summary>
		BlendEquationRevsub    = 0x0000000020000000,

		/// <summary>
		/// Blend min: min(src, dst).
		/// </summary>
		BlendEquationMin       = 0x0000000030000000,

		/// <summary>
		/// Blend max: max(src, dst).
		/// </summary>
		BlendEquationMax       = 0x0000000040000000,
		BlendEquationShift     = 28,
		BlendEquationMask      = 0x00000003f0000000,

		/// <summary>
		/// Cull clockwise triangles.
		/// </summary>
		CullCw                 = 0x0000001000000000,

		/// <summary>
		/// Cull counter-clockwise triangles.
		/// </summary>
		CullCcw                = 0x0000002000000000,
		CullShift              = 36,
		CullMask               = 0x0000003000000000,
		AlphaRefShift          = 40,
		AlphaRefMask           = 0x0000ff0000000000,

		/// <summary>
		/// Tristrip.
		/// </summary>
		PtTristrip             = 0x0001000000000000,

		/// <summary>
		/// Lines.
		/// </summary>
		PtLines                = 0x0002000000000000,

		/// <summary>
		/// Line strip.
		/// </summary>
		PtLinestrip            = 0x0003000000000000,

		/// <summary>
		/// Points.
		/// </summary>
		PtPoints               = 0x0004000000000000,
		PtShift                = 48,
		PtMask                 = 0x0007000000000000,
		PointSizeShift         = 52,
		PointSizeMask          = 0x00f0000000000000,

		/// <summary>
		/// Enable MSAA rasterization.
		/// </summary>
		Msaa                   = 0x0100000000000000,

		/// <summary>
		/// Enable line AA rasterization.
		/// </summary>
		Lineaa                 = 0x0200000000000000,

		/// <summary>
		/// Enable conservative rasterization.
		/// </summary>
		ConservativeRaster     = 0x0400000000000000,

		/// <summary>
		/// No state.
		/// </summary>
		None                   = 0x0000000000000000,

		/// <summary>
		/// Front counter-clockwise (default is clockwise).
		/// </summary>
		FrontCcw               = 0x0000008000000000,

		/// <summary>
		/// Enable blend independent.
		/// </summary>
		BlendIndependent       = 0x0000000400000000,

		/// <summary>
		/// Enable alpha to coverage.
		/// </summary>
		BlendAlphaToCoverage   = 0x0000000800000000,

		/// <summary>
		/// Default state is write to RGB, alpha, and depth with depth test less enabled, with clockwise
		/// culling and MSAA (when writing into MSAA frame buffer, otherwise this flag is ignored).
		/// </summary>
		Default                = 0x010000500000001f,
		Mask                   = 0xffffffffffffffff,
		ReservedShift          = 61,
		ReservedMask           = 0xe000000000000000,
	}

	[Flags]
	public enum StencilFlags : uint
	{
		FuncRefShift           = 0,
		FuncRefMask            = 0x000000ff,
		FuncRmaskShift         = 8,
		FuncRmaskMask          = 0x0000ff00,

		/// <summary>
		/// No stencil test.
		/// </summary>
		None                   = 0x0000ff00,

		/// <summary>
		/// Stencil front or back mask.
		/// </summary>
		Mask                   = 0xffffffff,

		/// <summary>
		/// Enable stencil test, less.
		/// </summary>
		TestLess               = 0x00010000,

		/// <summary>
		/// Enable stencil test, less or equal.
		/// </summary>
		TestLequal             = 0x00020000,

		/// <summary>
		/// Enable stencil test, equal.
		/// </summary>
		TestEqual              = 0x00030000,

		/// <summary>
		/// Enable stencil test, greater or equal.
		/// </summary>
		TestGequal             = 0x00040000,

		/// <summary>
		/// Enable stencil test, greater.
		/// </summary>
		TestGreater            = 0x00050000,

		/// <summary>
		/// Enable stencil test, not equal.
		/// </summary>
		TestNotequal           = 0x00060000,

		/// <summary>
		/// Enable stencil test, never.
		/// </summary>
		TestNever              = 0x00070000,

		/// <summary>
		/// Enable stencil test, always.
		/// </summary>
		TestAlways             = 0x00080000,
		TestShift              = 16,
		TestMask               = 0x000f0000,

		/// <summary>
		/// Zero.
		/// </summary>
		OpFailSZero            = 0x00000000,

		/// <summary>
		/// Keep.
		/// </summary>
		OpFailSKeep            = 0x00100000,

		/// <summary>
		/// Replace.
		/// </summary>
		OpFailSReplace         = 0x00200000,

		/// <summary>
		/// Increment and wrap.
		/// </summary>
		OpFailSIncr            = 0x00300000,

		/// <summary>
		/// Increment and clamp.
		/// </summary>
		OpFailSIncrsat         = 0x00400000,

		/// <summary>
		/// Decrement and wrap.
		/// </summary>
		OpFailSDecr            = 0x00500000,

		/// <summary>
		/// Decrement and clamp.
		/// </summary>
		OpFailSDecrsat         = 0x00600000,

		/// <summary>
		/// Invert.
		/// </summary>
		OpFailSInvert          = 0x00700000,
		OpFailSShift           = 20,
		OpFailSMask            = 0x00f00000,

		/// <summary>
		/// Zero.
		/// </summary>
		OpFailZZero            = 0x00000000,

		/// <summary>
		/// Keep.
		/// </summary>
		OpFailZKeep            = 0x01000000,

		/// <summary>
		/// Replace.
		/// </summary>
		OpFailZReplace         = 0x02000000,

		/// <summary>
		/// Increment and wrap.
		/// </summary>
		OpFailZIncr            = 0x03000000,

		/// <summary>
		/// Increment and clamp.
		/// </summary>
		OpFailZIncrsat         = 0x04000000,

		/// <summary>
		/// Decrement and wrap.
		/// </summary>
		OpFailZDecr            = 0x05000000,

		/// <summary>
		/// Decrement and clamp.
		/// </summary>
		OpFailZDecrsat         = 0x06000000,

		/// <summary>
		/// Invert.
		/// </summary>
		OpFailZInvert          = 0x07000000,
		OpFailZShift           = 24,
		OpFailZMask            = 0x0f000000,

		/// <summary>
		/// Zero.
		/// </summary>
		OpPassZZero            = 0x00000000,

		/// <summary>
		/// Keep.
		/// </summary>
		OpPassZKeep            = 0x10000000,

		/// <summary>
		/// Replace.
		/// </summary>
		OpPassZReplace         = 0x20000000,

		/// <summary>
		/// Increment and wrap.
		/// </summary>
		OpPassZIncr            = 0x30000000,

		/// <summary>
		/// Increment and clamp.
		/// </summary>
		OpPassZIncrsat         = 0x40000000,

		/// <summary>
		/// Decrement and wrap.
		/// </summary>
		OpPassZDecr            = 0x50000000,

		/// <summary>
		/// Decrement and clamp.
		/// </summary>
		OpPassZDecrsat         = 0x60000000,

		/// <summary>
		/// Invert.
		/// </summary>
		OpPassZInvert          = 0x70000000,
		OpPassZShift           = 28,
		OpPassZMask            = 0xf0000000,
	}

	[Flags]
	public enum ClearFlags : ushort
	{
		/// <summary>
		/// No clear flags.
		/// </summary>
		None                   = 0x0000,

		/// <summary>
		/// Clear color.
		/// </summary>
		Color                  = 0x0001,

		/// <summary>
		/// Clear depth.
		/// </summary>
		Depth                  = 0x0002,

		/// <summary>
		/// Clear stencil.
		/// </summary>
		Stencil                = 0x0004,

		/// <summary>
		/// Discard frame buffer attachment 0.
		/// </summary>
		DiscardColor0          = 0x0008,

		/// <summary>
		/// Discard frame buffer attachment 1.
		/// </summary>
		DiscardColor1          = 0x0010,

		/// <summary>
		/// Discard frame buffer attachment 2.
		/// </summary>
		DiscardColor2          = 0x0020,

		/// <summary>
		/// Discard frame buffer attachment 3.
		/// </summary>
		DiscardColor3          = 0x0040,

		/// <summary>
		/// Discard frame buffer attachment 4.
		/// </summary>
		DiscardColor4          = 0x0080,

		/// <summary>
		/// Discard frame buffer attachment 5.
		/// </summary>
		DiscardColor5          = 0x0100,

		/// <summary>
		/// Discard frame buffer attachment 6.
		/// </summary>
		DiscardColor6          = 0x0200,

		/// <summary>
		/// Discard frame buffer attachment 7.
		/// </summary>
		DiscardColor7          = 0x0400,

		/// <summary>
		/// Discard frame buffer depth attachment.
		/// </summary>
		DiscardDepth           = 0x0800,

		/// <summary>
		/// Discard frame buffer stencil attachment.
		/// </summary>
		DiscardStencil         = 0x1000,
		DiscardColorMask       = 0x07f8,
		DiscardMask            = 0x1ff8,
	}

	[Flags]
	public enum DiscardFlags : byte
	{
		/// <summary>
		/// Preserve everything.
		/// </summary>
		None                   = 0x00,

		/// <summary>
		/// Discard texture sampler and buffer bindings.
		/// </summary>
		Bindings               = 0x01,

		/// <summary>
		/// Discard index buffer.
		/// </summary>
		IndexBuffer            = 0x02,

		/// <summary>
		/// Discard instance data.
		/// </summary>
		InstanceData           = 0x04,

		/// <summary>
		/// Discard state and uniform bindings.
		/// </summary>
		State                  = 0x08,

		/// <summary>
		/// Discard transform.
		/// </summary>
		Transform              = 0x10,

		/// <summary>
		/// Discard vertex streams.
		/// </summary>
		VertexStreams          = 0x20,

		/// <summary>
		/// Discard all states.
		/// </summary>
		All                    = 0xff,
	}

	[Flags]
	public enum DebugFlags : uint
	{
		/// <summary>
		/// No debug.
		/// </summary>
		None                   = 0x00000000,

		/// <summary>
		/// Enable wireframe for all primitives.
		/// </summary>
		Wireframe              = 0x00000001,

		/// <summary>
		/// Enable infinitely fast hardware test. No draw calls will be submitted to driver.
		/// It's useful when profiling to quickly assess bottleneck between CPU and GPU.
		/// </summary>
		Ifh                    = 0x00000002,

		/// <summary>
		/// Enable statistics display.
		/// </summary>
		Stats                  = 0x00000004,

		/// <summary>
		/// Enable debug text display.
		/// </summary>
		Text                   = 0x00000008,

		/// <summary>
		/// Enable profiler. This causes per-view statistics to be collected, available through `bgfx::Stats::ViewStats`. This is unrelated to the profiler functions in `bgfx::CallbackI`.
		/// </summary>
		Profiler               = 0x00000010,
	}

	[Flags]
	public enum DiagnosticFlags : uint
	{
		/// <summary>
		/// No diagnostics.
		/// </summary>
		None                   = 0x00000000,

		/// <summary>
		/// Report informational debug layer messages, not only warnings and errors.
		/// Requires `Init::debug`.
		/// </summary>
		Verbose                = 0x00000001,

		/// <summary>
		/// Enable GPU-based validation (D3D12 GPU-based validation, Vulkan GPU-assisted
		/// validation). Requires `Init::debug`.
		/// </summary>
		GpuValidation          = 0x00000002,

		/// <summary>
		/// Enable queue synchronization validation (D3D12 synchronized command queue
		/// validation, Vulkan synchronization validation). Requires `Init::debug`.
		/// </summary>
		SyncValidation         = 0x00000004,

		/// <summary>
		/// Wait for the GPU to finish each submitted command buffer before recording
		/// the next one.
		/// </summary>
		Serialize              = 0x00000008,

		/// <summary>
		/// Check that the type of every fragment shader output a draw call writes matches
		/// the frame buffer attachment it's written to. Requires `Init::debug`.
		/// </summary>
		DrawValidation         = 0x00000010,
	}

	[Flags]
	public enum BufferFlags : ushort
	{
		None                   = 0x0000,

		/// <summary>
		/// Buffer will be read by shader.
		/// </summary>
		ComputeRead            = 0x0100,

		/// <summary>
		/// Buffer will be used for writing.
		/// </summary>
		ComputeWrite           = 0x0200,

		/// <summary>
		/// Buffer will be used for storing draw indirect commands.
		/// </summary>
		DrawIndirect           = 0x0400,

		/// <summary>
		/// Allow dynamic index/vertex buffer resize during update.
		/// </summary>
		AllowResize            = 0x0800,

		/// <summary>
		/// Index buffer contains 32-bit indices.
		/// </summary>
		Index32                = 0x1000,
		ComputeReadWrite       = 0x0300,
	}

	[Flags]
	public enum TextureFlags : ulong
	{
		None                   = 0x0000000000000000,

		/// <summary>
		/// Texture will be used for MSAA sampling.
		/// </summary>
		MsaaSample             = 0x0000000800000000,

		/// <summary>
		/// Render target no MSAA.
		/// </summary>
		Rt                     = 0x0000001000000000,

		/// <summary>
		/// Texture will be used for compute write.
		/// </summary>
		ComputeWrite           = 0x0000100000000000,

		/// <summary>
		/// Sample texture as sRGB.
		/// </summary>
		Srgb                   = 0x0000200000000000,

		/// <summary>
		/// Texture will be used as blit destination.
		/// </summary>
		BlitDst                = 0x0000400000000000,

		/// <summary>
		/// Texture will be used for read back from GPU.
		/// </summary>
		ReadBack               = 0x0000800000000000,

		/// <summary>
		/// Render target's contents are kept only within a render pass:
		/// not loaded, not stored (a multisampled one is still resolved).
		/// Its memory is not allocated where the renderer can do without it.
		/// </summary>
		RtTransient            = 0x0000010000000000,

		/// <summary>
		/// Texture is shared with other device or other process.
		/// </summary>
		ExternalShared         = 0x0001000000000000,

		/// <summary>
		/// Texture may be sampled and rendered with either sRGB-ness,
		/// not just the one implied by its format. Every bind and
		/// attachment must then state the encoding it wants (see
		/// `BGFX_SAMPLER_SRGB`, `BGFX_ATTACHMENT_SRGB`). Costs nothing
		/// until used, but may disable texture compression on some
		/// hardware.
		/// </summary>
		SrgbMutable            = 0x0040000000000000,
		ReservedShift          = 60,
		ReservedMask           = 0xf000000000000000,

		/// <summary>
		/// Render target MSAAx2 mode.
		/// </summary>
		RtMsaaX2               = 0x0000002000000000,

		/// <summary>
		/// Render target MSAAx4 mode.
		/// </summary>
		RtMsaaX4               = 0x0000003000000000,

		/// <summary>
		/// Render target MSAAx8 mode.
		/// </summary>
		RtMsaaX8               = 0x0000004000000000,

		/// <summary>
		/// Render target MSAAx16 mode.
		/// </summary>
		RtMsaaX16              = 0x0000005000000000,
		RtMsaaShift            = 36,
		RtMsaaMask             = 0x0000007000000000,

		/// <summary>
		/// Render target will be used for writing
		/// </summary>
		RtWriteOnly            = 0x0000008000000000,
		RtShift                = 36,
		RtMask                 = 0x000000f000000000,
		MipCountShift          = 49,
		MipCountMask           = 0x003e000000000000,
	}

	[Flags]
	public enum SamplerFlags : uint
	{
		/// <summary>
		/// Wrap U mode: Mirror
		/// </summary>
		UMirror                = 0x00000001,

		/// <summary>
		/// Wrap U mode: Clamp
		/// </summary>
		UClamp                 = 0x00000002,

		/// <summary>
		/// Wrap U mode: Border
		/// </summary>
		UBorder                = 0x00000003,
		UShift                 = 0,
		UMask                  = 0x00000003,

		/// <summary>
		/// Wrap V mode: Mirror
		/// </summary>
		VMirror                = 0x00000004,

		/// <summary>
		/// Wrap V mode: Clamp
		/// </summary>
		VClamp                 = 0x00000008,

		/// <summary>
		/// Wrap V mode: Border
		/// </summary>
		VBorder                = 0x0000000c,
		VShift                 = 2,
		VMask                  = 0x0000000c,

		/// <summary>
		/// Wrap W mode: Mirror
		/// </summary>
		WMirror                = 0x00000010,

		/// <summary>
		/// Wrap W mode: Clamp
		/// </summary>
		WClamp                 = 0x00000020,

		/// <summary>
		/// Wrap W mode: Border
		/// </summary>
		WBorder                = 0x00000030,
		WShift                 = 4,
		WMask                  = 0x00000030,

		/// <summary>
		/// Min sampling mode: Point
		/// </summary>
		MinPoint               = 0x00000040,

		/// <summary>
		/// Min sampling mode: Anisotropic
		/// </summary>
		MinAnisotropic         = 0x00000080,
		MinShift               = 6,
		MinMask                = 0x000000c0,

		/// <summary>
		/// Mag sampling mode: Point
		/// </summary>
		MagPoint               = 0x00000100,

		/// <summary>
		/// Mag sampling mode: Anisotropic
		/// </summary>
		MagAnisotropic         = 0x00000200,
		MagShift               = 8,
		MagMask                = 0x00000300,

		/// <summary>
		/// Mip sampling mode: Point
		/// </summary>
		MipPoint               = 0x00000400,
		MipShift               = 10,
		MipMask                = 0x00000400,

		/// <summary>
		/// Compare when sampling depth texture: less.
		/// </summary>
		CompareLess            = 0x00010000,

		/// <summary>
		/// Compare when sampling depth texture: less or equal.
		/// </summary>
		CompareLequal          = 0x00020000,

		/// <summary>
		/// Compare when sampling depth texture: equal.
		/// </summary>
		CompareEqual           = 0x00030000,

		/// <summary>
		/// Compare when sampling depth texture: greater or equal.
		/// </summary>
		CompareGequal          = 0x00040000,

		/// <summary>
		/// Compare when sampling depth texture: greater.
		/// </summary>
		CompareGreater         = 0x00050000,

		/// <summary>
		/// Compare when sampling depth texture: not equal.
		/// </summary>
		CompareNotequal        = 0x00060000,

		/// <summary>
		/// Compare when sampling depth texture: never.
		/// </summary>
		CompareNever           = 0x00070000,

		/// <summary>
		/// Compare when sampling depth texture: always.
		/// </summary>
		CompareAlways          = 0x00080000,
		CompareShift           = 16,
		CompareMask            = 0x000f0000,
		BorderColorShift       = 24,
		BorderColorMask        = 0x0f000000,
		ReservedShift          = 28,
		ReservedMask           = 0xf0000000,
		None                   = 0x00000000,

		/// <summary>
		/// Sample stencil instead of depth.
		/// </summary>
		SampleStencil          = 0x00100000,

		/// <summary>
		/// Sample with sRGB conversion; absence of this flag samples
		/// without it. Only affects textures created
		/// `BGFX_TEXTURE_SRGB_MUTABLE`, which must state the encoding
		/// explicitly on every bind; ignored for any other texture.
		/// </summary>
		Srgb                   = 0x00200000,
		Point                  = 0x00000540,
		UvwMirror              = 0x00000015,
		UvwClamp               = 0x0000002a,
		UvwBorder              = 0x0000003f,
		BitsMask               = 0x000f07ff,
	}

	[Flags]
	public enum ResetFlags : uint
	{
		/// <summary>
		/// Enable 2x MSAA.
		/// </summary>
		MsaaX2                 = 0x00000010,

		/// <summary>
		/// Enable 4x MSAA.
		/// </summary>
		MsaaX4                 = 0x00000020,

		/// <summary>
		/// Enable 8x MSAA.
		/// </summary>
		MsaaX8                 = 0x00000030,

		/// <summary>
		/// Enable 16x MSAA.
		/// </summary>
		MsaaX16                = 0x00000040,
		MsaaShift              = 4,
		MsaaMask               = 0x00000070,

		/// <summary>
		/// No reset flags.
		/// </summary>
		None                   = 0x00000000,

		/// <summary>
		/// Not supported yet.
		/// </summary>
		Fullscreen             = 0x00000001,

		/// <summary>
		/// Enable V-Sync.
		/// </summary>
		Vsync                  = 0x00000080,

		/// <summary>
		/// Turn on/off max anisotropy.
		/// </summary>
		Maxanisotropy          = 0x00000100,

		/// <summary>
		/// Begin screen capture.
		/// </summary>
		Capture                = 0x00000200,

		/// <summary>
		/// Flush rendering after submitting to GPU.
		/// </summary>
		FlushAfterRender       = 0x00002000,

		/// <summary>
		/// This flag specifies where flip occurs. Default behaviour is that flip occurs
		/// before rendering new frame. This flag only has effect when `BGFX_CONFIG_MULTITHREADED=0`.
		/// </summary>
		FlipAfterRender        = 0x00004000,

		/// <summary>
		/// Enable sRGB backbuffer.
		/// </summary>
		SrgbBackbuffer         = 0x00008000,

		/// <summary>
		/// Enable HDR10 rendering.
		/// </summary>
		Hdr10                  = 0x00010000,

		/// <summary>
		/// Enable HiDPI rendering.
		/// </summary>
		Hidpi                  = 0x00020000,

		/// <summary>
		/// Suspend rendering.
		/// </summary>
		Suspend                = 0x00080000,

		/// <summary>
		/// Transparent backbuffer. Availability depends on: `BGFX_CAPS_TRANSPARENT_BACKBUFFER`.
		/// </summary>
		TransparentBackbuffer  = 0x00100000,

		/// <summary>
		/// Enable low latency mode (NVIDIA Reflex). Availability depends on: `BGFX_CAPS_LOW_LATENCY`.
		/// </summary>
		LowLatencyOn           = 0x00000400,

		/// <summary>
		/// Enable low latency mode, and keep GPU clocks high even when GPU is mostly idle. Availability depends on: `BGFX_CAPS_LOW_LATENCY`.
		/// </summary>
		LowLatencyBoost        = 0x00000800,
		LowLatencyShift        = 10,
		LowLatencyMask         = 0x00000c00,
		FullscreenShift        = 0,
		FullscreenMask         = 0x00000001,
		ReservedShift          = 31,
		ReservedMask           = 0x80000000,
	}

	[Flags]
	public enum SwapChainFlags : uint
	{
		/// <summary>
		/// Enable 2x MSAA.
		/// </summary>
		MsaaX2                 = 0x00000010,

		/// <summary>
		/// Enable 4x MSAA.
		/// </summary>
		MsaaX4                 = 0x00000020,

		/// <summary>
		/// Enable 8x MSAA.
		/// </summary>
		MsaaX8                 = 0x00000030,

		/// <summary>
		/// Enable 16x MSAA.
		/// </summary>
		MsaaX16                = 0x00000040,
		MsaaShift              = 4,
		MsaaMask               = 0x00000070,

		/// <summary>
		/// No swap chain flags.
		/// </summary>
		None                   = 0x00000000,

		/// <summary>
		/// Not supported yet.
		/// </summary>
		Fullscreen             = 0x00000001,

		/// <summary>
		/// Enable sRGB backbuffer.
		/// </summary>
		SrgbBackbuffer         = 0x00008000,

		/// <summary>
		/// Enable HDR10 rendering.
		/// </summary>
		Hdr10                  = 0x00010000,

		/// <summary>
		/// Enable HiDPI rendering.
		/// </summary>
		Hidpi                  = 0x00020000,

		/// <summary>
		/// Transparent backbuffer. Availability depends on: `BGFX_CAPS_TRANSPARENT_BACKBUFFER`.
		/// </summary>
		TransparentBackbuffer  = 0x00100000,
		FullscreenShift        = 0,
		FullscreenMask         = 0x00000001,
	}

	[Flags]
	public enum CapsFlags : ulong
	{
		/// <summary>
		/// Blend independent is supported.
		/// </summary>
		BlendIndependent       = 0x0000000000000001,

		/// <summary>
		/// Compute shaders are supported.
		/// </summary>
		Compute                = 0x0000000000000002,

		/// <summary>
		/// Conservative rasterization is supported.
		/// </summary>
		ConservativeRaster     = 0x0000000000000004,

		/// <summary>
		/// Draw indirect is supported.
		/// </summary>
		DrawIndirect           = 0x0000000000000008,

		/// <summary>
		/// Draw indirect with indirect count is supported.
		/// </summary>
		DrawIndirectCount      = 0x0000000000000010,

		/// <summary>
		/// Fragment ordering is available in fragment shader.
		/// </summary>
		FragmentOrdering       = 0x0000000000000020,

		/// <summary>
		/// Graphics debugger is present.
		/// </summary>
		GraphicsDebugger       = 0x0000000000000040,

		/// <summary>
		/// HDR10 rendering is supported.
		/// </summary>
		Hdr10                  = 0x0000000000000080,

		/// <summary>
		/// Image Read/Write is supported.
		/// </summary>
		ImageRw                = 0x0000000000000100,

		/// <summary>
		/// 32-bit indices are supported.
		/// </summary>
		Index32                = 0x0000000000000200,

		/// <summary>
		/// Low latency mode (NVIDIA Reflex) is supported.
		/// </summary>
		LowLatency             = 0x0000000000000400,

		/// <summary>
		/// PrimitiveID is available in fragment shader.
		/// </summary>
		PrimitiveId            = 0x0000000000000800,

		/// <summary>
		/// Renderer is on separate thread.
		/// </summary>
		RendererMultithreaded  = 0x0000000000001000,

		/// <summary>
		/// 16-bit floats are supported in shaders.
		/// </summary>
		ShaderF16              = 0x0000000000002000,

		/// <summary>
		/// Multiple windows are supported.
		/// </summary>
		SwapChain              = 0x0000000000004000,

		/// <summary>
		/// Transient textures whose uses don't overlap share memory.
		/// </summary>
		TextureAliasing        = 0x0000000000008000,

		/// <summary>
		/// Cubemap texture array is supported.
		/// </summary>
		TextureCubeArray       = 0x0000000000010000,

		/// <summary>
		/// CPU direct access to GPU texture memory.
		/// </summary>
		TextureDirectAccess    = 0x0000000000020000,

		/// <summary>
		/// External texture is supported.
		/// </summary>
		TextureExternal        = 0x0000000000040000,

		/// <summary>
		/// External shared texture is supported.
		/// </summary>
		TextureExternalShared  = 0x0000000000080000,

		/// <summary>
		/// Transparent back buffer supported.
		/// </summary>
		TransparentBackbuffer  = 0x0000000000100000,

		/// <summary>
		/// Variable Rate Shading
		/// </summary>
		VariableRateShading    = 0x0000000000200000,

		/// <summary>
		/// Vertex attribute 10_10_10_2 is supported.
		/// </summary>
		VertexAttribUint10     = 0x0000000000400000,

		/// <summary>
		/// Hardware video decode is supported.
		/// </summary>
		VideoDecode            = 0x0000000000800000,

		/// <summary>
		/// Viewport layer is available in vertex shader.
		/// </summary>
		ViewportLayerArray     = 0x0000000001000000,
	}

	[Flags]
	public enum CapsFormatFlags : uint
	{
		/// <summary>
		/// Texture format is not supported.
		/// </summary>
		TextureNone            = 0x00000000,

		/// <summary>
		/// Texture format is supported.
		/// </summary>
		Texture2d              = 0x00000001,

		/// <summary>
		/// Texture as sRGB format is supported.
		/// </summary>
		Texture2dSrgb          = 0x00000002,

		/// <summary>
		/// Texture format is emulated.
		/// </summary>
		Texture2dEmulated      = 0x00000004,

		/// <summary>
		/// Texture format is supported.
		/// </summary>
		Texture3d              = 0x00000008,

		/// <summary>
		/// Texture as sRGB format is supported.
		/// </summary>
		Texture3dSrgb          = 0x00000010,

		/// <summary>
		/// Texture format is emulated.
		/// </summary>
		Texture3dEmulated      = 0x00000020,

		/// <summary>
		/// Texture format is supported.
		/// </summary>
		TextureCube            = 0x00000040,

		/// <summary>
		/// Texture as sRGB format is supported.
		/// </summary>
		TextureCubeSrgb        = 0x00000080,

		/// <summary>
		/// Texture format is emulated.
		/// </summary>
		TextureCubeEmulated    = 0x00000100,

		/// <summary>
		/// Texture format can be used from vertex shader.
		/// </summary>
		TextureVertex          = 0x00000200,

		/// <summary>
		/// Texture format can be used as image and read from.
		/// </summary>
		TextureImageRead       = 0x00000400,

		/// <summary>
		/// Texture format can be used as image and written to.
		/// </summary>
		TextureImageWrite      = 0x00000800,

		/// <summary>
		/// Texture format can be used as frame buffer.
		/// </summary>
		TextureFramebuffer     = 0x00001000,

		/// <summary>
		/// Texture can be sampled as MSAA.
		/// </summary>
		TextureMsaa            = 0x00002000,

		/// <summary>
		/// Texture format supports auto-generated mips.
		/// </summary>
		TextureMipAutogen      = 0x00004000,

		/// <summary>
		/// Texture format can be used as back buffer format.
		/// </summary>
		TextureBackbuffer      = 0x00008000,

		/// <summary>
		/// Texture format can be used as video decode destination.
		/// </summary>
		TextureVideoDecodeDst  = 0x00010000,

		/// <summary>
		/// Texture format can be used as MSAA frame buffer with 2 samples.
		/// </summary>
		TextureFramebufferMsaaX2 = 0x00020000,

		/// <summary>
		/// Texture format can be used as MSAA frame buffer with 4 samples.
		/// </summary>
		TextureFramebufferMsaaX4 = 0x00040000,

		/// <summary>
		/// Texture format can be used as MSAA frame buffer with 8 samples.
		/// </summary>
		TextureFramebufferMsaaX8 = 0x00080000,

		/// <summary>
		/// Texture format can be used as MSAA frame buffer with 16 samples.
		/// </summary>
		TextureFramebufferMsaaX16 = 0x00100000,

		/// <summary>
		/// Texture format can be used as MSAA frame buffer with any sample count.
		/// </summary>
		TextureFramebufferMsaa = 0x001e0000,
	}

	[Flags]
	public enum CapsVideoCodecFlags : uint
	{
		/// <summary>
		/// Video codec is not supported.
		/// </summary>
		None                   = 0x00000000,

		/// <summary>
		/// 8-bit sample depth is supported.
		/// </summary>
		Bit8                   = 0x00000001,

		/// <summary>
		/// 10-bit sample depth is supported.
		/// </summary>
		Bit10                  = 0x00000002,

		/// <summary>
		/// 12-bit sample depth is supported.
		/// </summary>
		Bit12                  = 0x00000004,

		/// <summary>
		/// 4:2:0 chroma subsampling is supported.
		/// </summary>
		Chroma420              = 0x00000008,

		/// <summary>
		/// 4:2:2 chroma subsampling is supported.
		/// </summary>
		Chroma422              = 0x00000010,

		/// <summary>
		/// 4:4:4 chroma subsampling is supported.
		/// </summary>
		Chroma444              = 0x00000020,
	}

	[Flags]
	public enum VideoDecoderInitFlags : byte
	{
		/// <summary>
		/// No flags.
		/// </summary>
		None                   = 0x00,

		/// <summary>
		/// Cache submitted access units in driver-managed memory keyed by `ptsUs` so the
		/// presentation clock can revisit / loop without re-streaming. The cache is
		/// unbounded: the app picks the total cache size implicitly by choosing how
		/// many access units to submit. Without this flag access units are decoded once
		/// and dropped (streaming default).
		/// </summary>
		Retain                 = 0x01,
	}

	[Flags]
	public enum VideoDecodeFrameFlags : byte
	{
		/// <summary>
		/// No flags.
		/// </summary>
		None                   = 0x00,

		/// <summary>
		/// First batch after a position change. The first access unit must be a clean IDR.
		/// Driver flushes its DPB, queued access units, and reorder pool before decoding;
		/// subsequent `presentationTimeUs` values may land anywhere (monotonicity is only
		/// required between non-`Set` ticks).
		/// </summary>
		Set                    = 0x01,

		/// <summary>
		/// Skip the picker dispatch for this call. Useful while bulk-loading access units
		/// so the displayed picture isn't churned mid-load.
		/// </summary>
		NoBlit                 = 0x02,

		/// <summary>
		/// Marks the last access unit of the clip; permits eager pre-decode in idle time
		/// and lets the picker emit the final frame without lookahead stalling.
		/// </summary>
		Final                  = 0x04,

		/// <summary>
		/// When `presentationTimeUs` runs past the highest cached `ptsUs`, the picker
		/// wraps modulo the cached pts range. Without this flag the picker freezes on
		/// the last displayable picture.
		/// </summary>
		Loop                   = 0x08,
	}

	[Flags]
	public enum AttachmentFlags : byte
	{
		/// <summary>
		/// No attachment flags.
		/// </summary>
		None                   = 0x00,

		/// <summary>
		/// Auto-generate mip maps on resolve.
		/// </summary>
		AutoGenMips            = 0x01,

		/// <summary>
		/// Bind the depth aspect read-only (read-only depth-stencil view) so the
		/// attachment can be sampled as a texture in the same pass.
		/// </summary>
		ReadOnlyDepth          = 0x02,

		/// <summary>
		/// Bind the stencil aspect read-only.
		/// </summary>
		ReadOnlyStencil        = 0x04,

		/// <summary>
		/// Render with sRGB conversion; absence of this flag renders without
		/// it. Only affects textures created `BGFX_TEXTURE_SRGB_MUTABLE`,
		/// which must state the encoding explicitly on every attachment;
		/// ignored for any other texture.
		/// </summary>
		Srgb                   = 0x08,
	}

	public enum PciId : ushort
	{
		/// <summary>
		/// Autoselect adapter.
		/// </summary>
		None                   = 0x0000,

		/// <summary>
		/// Software rasterizer.
		/// </summary>
		SoftwareRasterizer     = 0x0001,

		/// <summary>
		/// AMD adapter.
		/// </summary>
		Amd                    = 0x1002,

		/// <summary>
		/// Apple adapter.
		/// </summary>
		Apple                  = 0x106b,

		/// <summary>
		/// ARM adapter.
		/// </summary>
		Arm                    = 0x13b5,

		/// <summary>
		/// Google adapter.
		/// </summary>
		Google                 = 0x1ae0,

		/// <summary>
		/// Imagination adapter.
		/// </summary>
		Imagination            = 0x1010,

		/// <summary>
		/// Intel adapter.
		/// </summary>
		Intel                  = 0x8086,

		/// <summary>
		/// Microsoft adapter.
		/// </summary>
		Microsoft              = 0x1414,

		/// <summary>
		/// NVIDIA adapter.
		/// </summary>
		Nvidia                 = 0x10de,

		/// <summary>
		/// Qualcomm adapter.
		/// </summary>
		Qualcomm               = 0x5143,
	}

	public enum CubeMap : byte
	{
		/// <summary>
		/// Cubemap +x.
		/// </summary>
		PositiveX              = 0x00,

		/// <summary>
		/// Cubemap -x.
		/// </summary>
		NegativeX              = 0x01,

		/// <summary>
		/// Cubemap +y.
		/// </summary>
		PositiveY              = 0x02,

		/// <summary>
		/// Cubemap -y.
		/// </summary>
		NegativeY              = 0x03,

		/// <summary>
		/// Cubemap +z.
		/// </summary>
		PositiveZ              = 0x04,

		/// <summary>
		/// Cubemap -z.
		/// </summary>
		NegativeZ              = 0x05,
	}

	[Flags]
	public enum FrameFlags : byte
	{
		/// <summary>
		/// No frame flags.
		/// </summary>
		None                   = 0x00,

		/// <summary>
		/// Capture frame with graphics debugger.
		/// </summary>
		DebugCapture           = 0x01,

		/// <summary>
		/// Discard all draw calls.
		/// </summary>
		Discard                = 0x02,

		/// <summary>
		/// Execute all rendering commands without presenting the backbuffer.
		/// </summary>
		Flush                  = 0x04,
	}

	public enum Fatal
	{
		DebugCheck,
		InvalidShader,
		UnableToInitialize,
		UnableToCreateTexture,
		DeviceLost,

		Count
	}

	public enum RendererType
	{
		/// <summary>
		/// No rendering.
		/// </summary>
		Noop,

		/// <summary>
		/// AGC
		/// </summary>
		Agc,

		/// <summary>
		/// Direct3D 11.0
		/// </summary>
		Direct3D11,

		/// <summary>
		/// Direct3D 12.0
		/// </summary>
		Direct3D12,

		/// <summary>
		/// GNM
		/// </summary>
		Gnm,

		/// <summary>
		/// Metal
		/// </summary>
		Metal,

		/// <summary>
		/// NVN
		/// </summary>
		Nvn,

		/// <summary>
		/// OpenGL ES 3.0+
		/// </summary>
		OpenGLES,

		/// <summary>
		/// OpenGL 4.3+
		/// </summary>
		OpenGL,

		/// <summary>
		/// Vulkan
		/// </summary>
		Vulkan,

		/// <summary>
		/// WebGPU
		/// </summary>
		WebGPU,

		Count
	}

	public enum Access
	{
		/// <summary>
		/// Read.
		/// </summary>
		Read,

		/// <summary>
		/// Write.
		/// </summary>
		Write,

		/// <summary>
		/// Read and write.
		/// </summary>
		ReadWrite,

		Count
	}

	public enum Attrib
	{
		/// <summary>
		/// a_position
		/// </summary>
		Position,

		/// <summary>
		/// a_normal
		/// </summary>
		Normal,

		/// <summary>
		/// a_tangent
		/// </summary>
		Tangent,

		/// <summary>
		/// a_bitangent
		/// </summary>
		Bitangent,

		/// <summary>
		/// a_color0
		/// </summary>
		Color0,

		/// <summary>
		/// a_color1
		/// </summary>
		Color1,

		/// <summary>
		/// a_color2
		/// </summary>
		Color2,

		/// <summary>
		/// a_color3
		/// </summary>
		Color3,

		/// <summary>
		/// a_indices
		/// </summary>
		Indices,

		/// <summary>
		/// a_weight
		/// </summary>
		Weight,

		/// <summary>
		/// a_texcoord0
		/// </summary>
		TexCoord0,

		/// <summary>
		/// a_texcoord1
		/// </summary>
		TexCoord1,

		/// <summary>
		/// a_texcoord2
		/// </summary>
		TexCoord2,

		/// <summary>
		/// a_texcoord3
		/// </summary>
		TexCoord3,

		/// <summary>
		/// a_texcoord4
		/// </summary>
		TexCoord4,

		/// <summary>
		/// a_texcoord5
		/// </summary>
		TexCoord5,

		/// <summary>
		/// a_texcoord6
		/// </summary>
		TexCoord6,

		/// <summary>
		/// a_texcoord7
		/// </summary>
		TexCoord7,

		/// <summary>
		/// a_texcoord8
		/// </summary>
		TexCoord8,

		/// <summary>
		/// a_texcoord9
		/// </summary>
		TexCoord9,

		/// <summary>
		/// a_texcoord10
		/// </summary>
		TexCoord10,

		/// <summary>
		/// a_texcoord11
		/// </summary>
		TexCoord11,

		/// <summary>
		/// a_texcoord12
		/// </summary>
		TexCoord12,

		/// <summary>
		/// a_texcoord13
		/// </summary>
		TexCoord13,

		/// <summary>
		/// a_texcoord14
		/// </summary>
		TexCoord14,

		/// <summary>
		/// a_texcoord15
		/// </summary>
		TexCoord15,

		Count
	}

	public enum AttribType
	{
		/// <summary>
		/// Int8
		/// </summary>
		Int8,

		/// <summary>
		/// Uint8
		/// </summary>
		Uint8,

		/// <summary>
		/// Uint10, availability depends on: `BGFX_CAPS_VERTEX_ATTRIB_UINT10`.
		/// </summary>
		Uint10,

		/// <summary>
		/// Int16
		/// </summary>
		Int16,

		/// <summary>
		/// Uint16
		/// </summary>
		Uint16,

		/// <summary>
		/// Half.
		/// </summary>
		Half,

		/// <summary>
		/// Float
		/// </summary>
		Float,

		/// <summary>
		/// Int32
		/// </summary>
		Int32,

		/// <summary>
		/// Uint32
		/// </summary>
		Uint32,

		Count
	}

	public enum TextureFormat
	{
		/// <summary>
		/// Block Compression 1. 5-bit R, 6-bit G, 5-bit B, 1-bit A. 4 BPP.
		/// </summary>
		BC1,

		/// <summary>
		/// Block Compression 2. 5-bit R, 6-bit G, 5-bit B, 4-bit explicit A. 8 BPP.
		/// </summary>
		BC2,

		/// <summary>
		/// Block Compression 3. 5-bit R, 6-bit G, 5-bit B, 8-bit interpolated A. 8 BPP.
		/// </summary>
		BC3,

		/// <summary>
		/// Block Compression 4. Single 8-bit red channel, unsigned normalized. 4 BPP.
		/// </summary>
		BC4,

		/// <summary>
		/// Block Compression 4. Single 8-bit red channel, signed normalized. 4 BPP.
		/// </summary>
		BC4S,

		/// <summary>
		/// Block Compression 5. Two 8-bit channels (RG), unsigned normalized. 8 BPP.
		/// </summary>
		BC5,

		/// <summary>
		/// Block Compression 5. Two 8-bit channels (RG), signed normalized. 8 BPP.
		/// </summary>
		BC5S,

		/// <summary>
		/// Block Compression 6H. Three 16-bit floating-point channels (RGB), HDR. 8 BPP.
		/// </summary>
		BC6H,

		/// <summary>
		/// Block Compression 6H. Three 16-bit unsigned floating-point channels (RGB), HDR. 8 BPP.
		/// </summary>
		BC6HU,

		/// <summary>
		/// RGB 4-7 bits per color channel, 0-8 bits alpha. Block Compression 7. High-quality RGBA, 4-7 bits per color, 0-8 bits alpha. 8 BPP.
		/// </summary>
		BC7,

		/// <summary>
		/// Ericsson Texture Compression 1. 8-bit per channel RGB. 4 BPP.
		/// </summary>
		ETC1,

		/// <summary>
		/// Ericsson Texture Compression 2. 8-bit per channel RGB. 4 BPP.
		/// </summary>
		ETC2,

		/// <summary>
		/// Ericsson Texture Compression 2 with full alpha. 8-bit per channel RGBA. 8 BPP.
		/// </summary>
		ETC2A,

		/// <summary>
		/// Ericsson Texture Compression 2 with 1-bit punch-through alpha. 4 BPP.
		/// </summary>
		ETC2A1,

		/// <summary>
		/// ETC2 Alpha Compression, single 11-bit red channel, unsigned normalized. 4 BPP.
		/// </summary>
		EACR11,

		/// <summary>
		/// ETC2 Alpha Compression, single 11-bit red channel, signed normalized. 4 BPP.
		/// </summary>
		EACR11S,

		/// <summary>
		/// ETC2 Alpha Compression, two 11-bit channels (RG), unsigned normalized. 8 BPP.
		/// </summary>
		EACRG11,

		/// <summary>
		/// ETC2 Alpha Compression, two 11-bit channels (RG), signed normalized. 8 BPP.
		/// </summary>
		EACRG11S,

		/// <summary>
		/// PowerVR Texture Compression v1. 3-channel RGB. 2 BPP.
		/// </summary>
		PTC12,

		/// <summary>
		/// PowerVR Texture Compression v1. 3-channel RGB. 4 BPP.
		/// </summary>
		PTC14,

		/// <summary>
		/// PowerVR Texture Compression v1. 4-channel RGBA. 2 BPP.
		/// </summary>
		PTC12A,

		/// <summary>
		/// PowerVR Texture Compression v1. 4-channel RGBA. 4 BPP.
		/// </summary>
		PTC14A,

		/// <summary>
		/// PowerVR Texture Compression v2. 4-channel RGBA. 2 BPP.
		/// </summary>
		PTC22,

		/// <summary>
		/// PowerVR Texture Compression v2. 4-channel RGBA. 4 BPP.
		/// </summary>
		PTC24,

		/// <summary>
		/// AMD Texture Compression. 3-channel RGB. 4 BPP.
		/// </summary>
		ATC,

		/// <summary>
		/// AMD Texture Compression with explicit alpha. 4-channel RGBA. 8 BPP.
		/// </summary>
		ATCE,

		/// <summary>
		/// AMD Texture Compression with interpolated alpha. 4-channel RGBA. 8 BPP.
		/// </summary>
		ATCI,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 4x4 block, RGBA. 8.00 BPP.
		/// </summary>
		ASTC4x4,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 5x4 block, RGBA. 6.40 BPP.
		/// </summary>
		ASTC5x4,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 5x5 block, RGBA. 5.12 BPP.
		/// </summary>
		ASTC5x5,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 6x5 block, RGBA. 4.27 BPP.
		/// </summary>
		ASTC6x5,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 6x6 block, RGBA. 3.56 BPP.
		/// </summary>
		ASTC6x6,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 8x5 block, RGBA. 3.20 BPP.
		/// </summary>
		ASTC8x5,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 8x6 block, RGBA. 2.67 BPP.
		/// </summary>
		ASTC8x6,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 8x8 block, RGBA. 2.00 BPP.
		/// </summary>
		ASTC8x8,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 10x5 block, RGBA. 2.56 BPP.
		/// </summary>
		ASTC10x5,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 10x6 block, RGBA. 2.13 BPP.
		/// </summary>
		ASTC10x6,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 10x8 block, RGBA. 1.60 BPP.
		/// </summary>
		ASTC10x8,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 10x10 block, RGBA. 1.28 BPP.
		/// </summary>
		ASTC10x10,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 12x10 block, RGBA. 1.07 BPP.
		/// </summary>
		ASTC12x10,

		/// <summary>
		/// Adaptive Scalable Texture Compression, 12x12 block, RGBA. 0.89 BPP.
		/// </summary>
		ASTC12x12,

		/// <summary>
		/// Compressed formats above.
		/// </summary>
		Unknown,

		/// <summary>
		/// 1-bit single-channel red. Monochrome, 1-bit per pixel. 1 BPP.
		/// </summary>
		R1,

		/// <summary>
		/// 8-bit single-channel alpha, unsigned normalized. 8 BPP.
		/// </summary>
		A8,

		/// <summary>
		/// 8-bit single-channel red, unsigned normalized. 8 BPP.
		/// </summary>
		R8,

		/// <summary>
		/// 8-bit single-channel red, signed integer. 8 BPP.
		/// </summary>
		R8I,

		/// <summary>
		/// 8-bit single-channel red, unsigned integer. 8 BPP.
		/// </summary>
		R8U,

		/// <summary>
		/// 8-bit single-channel red, signed normalized. 8 BPP.
		/// </summary>
		R8S,

		/// <summary>
		/// 16-bit single-channel red, unsigned normalized. 16 BPP.
		/// </summary>
		R16,

		/// <summary>
		/// 16-bit single-channel red, signed integer. 16 BPP.
		/// </summary>
		R16I,

		/// <summary>
		/// 16-bit single-channel red, unsigned integer. 16 BPP.
		/// </summary>
		R16U,

		/// <summary>
		/// 16-bit single-channel red, half-precision floating point. 16 BPP.
		/// </summary>
		R16F,

		/// <summary>
		/// 16-bit single-channel red, signed normalized. 16 BPP.
		/// </summary>
		R16S,

		/// <summary>
		/// 32-bit single-channel red, signed integer. 32 BPP.
		/// </summary>
		R32I,

		/// <summary>
		/// 32-bit single-channel red, unsigned integer. 32 BPP.
		/// </summary>
		R32U,

		/// <summary>
		/// 32-bit single-channel red, full-precision floating point. 32 BPP.
		/// </summary>
		R32F,

		/// <summary>
		/// Two 8-bit channels (red, green), unsigned normalized. 16 BPP.
		/// </summary>
		RG8,

		/// <summary>
		/// Two 8-bit channels (red, green), signed integer. 16 BPP.
		/// </summary>
		RG8I,

		/// <summary>
		/// Two 8-bit channels (red, green), unsigned integer. 16 BPP.
		/// </summary>
		RG8U,

		/// <summary>
		/// Two 8-bit channels (red, green), signed normalized. 16 BPP.
		/// </summary>
		RG8S,

		/// <summary>
		/// Two 16-bit channels (red, green), unsigned normalized. 32 BPP.
		/// </summary>
		RG16,

		/// <summary>
		/// Two 16-bit channels (red, green), signed integer. 32 BPP.
		/// </summary>
		RG16I,

		/// <summary>
		/// Two 16-bit channels (red, green), unsigned integer. 32 BPP.
		/// </summary>
		RG16U,

		/// <summary>
		/// Two 16-bit channels (red, green), half-precision floating point. 32 BPP.
		/// </summary>
		RG16F,

		/// <summary>
		/// Two 16-bit channels (red, green), signed normalized. 32 BPP.
		/// </summary>
		RG16S,

		/// <summary>
		/// Two 32-bit channels (red, green), signed integer. 64 BPP.
		/// </summary>
		RG32I,

		/// <summary>
		/// Two 32-bit channels (red, green), unsigned integer. 64 BPP.
		/// </summary>
		RG32U,

		/// <summary>
		/// Two 32-bit channels (red, green), full-precision floating point. 64 BPP.
		/// </summary>
		RG32F,

		/// <summary>
		/// Three 8-bit channels (red, green, blue), unsigned normalized. 24 BPP.
		/// </summary>
		RGB8,

		/// <summary>
		/// Three 8-bit channels (red, green, blue), signed integer. 24 BPP.
		/// </summary>
		RGB8I,

		/// <summary>
		/// Three 8-bit channels (red, green, blue), unsigned integer. 24 BPP.
		/// </summary>
		RGB8U,

		/// <summary>
		/// Three 8-bit channels (red, green, blue), signed normalized. 24 BPP.
		/// </summary>
		RGB8S,

		/// <summary>
		/// Shared-exponent RGB. 9 bits per RGB channel with a shared 5-bit exponent, floating point. 32 BPP.
		/// </summary>
		RGB9E5F,

		/// <summary>
		/// Four 8-bit channels (blue, green, red, alpha), unsigned normalized. BGRA byte order. 32 BPP.
		/// </summary>
		BGRA8,

		/// <summary>
		/// Four 8-bit channels (red, green, blue, alpha), unsigned normalized. 32 BPP.
		/// </summary>
		RGBA8,

		/// <summary>
		/// Four 8-bit channels (red, green, blue, alpha), signed integer. 32 BPP.
		/// </summary>
		RGBA8I,

		/// <summary>
		/// Four 8-bit channels (red, green, blue, alpha), unsigned integer. 32 BPP.
		/// </summary>
		RGBA8U,

		/// <summary>
		/// Four 8-bit channels (red, green, blue, alpha), signed normalized. 32 BPP.
		/// </summary>
		RGBA8S,

		/// <summary>
		/// Four 16-bit channels (red, green, blue, alpha), unsigned normalized. 64 BPP.
		/// </summary>
		RGBA16,

		/// <summary>
		/// Four 16-bit channels (red, green, blue, alpha), signed integer. 64 BPP.
		/// </summary>
		RGBA16I,

		/// <summary>
		/// Four 16-bit channels (red, green, blue, alpha), unsigned integer. 64 BPP.
		/// </summary>
		RGBA16U,

		/// <summary>
		/// Four 16-bit channels (red, green, blue, alpha), half-precision floating point. 64 BPP.
		/// </summary>
		RGBA16F,

		/// <summary>
		/// Four 16-bit channels (red, green, blue, alpha), signed normalized. 64 BPP.
		/// </summary>
		RGBA16S,

		/// <summary>
		/// Four 32-bit channels (red, green, blue, alpha), signed integer. 128 BPP.
		/// </summary>
		RGBA32I,

		/// <summary>
		/// Four 32-bit channels (red, green, blue, alpha), unsigned integer. 128 BPP.
		/// </summary>
		RGBA32U,

		/// <summary>
		/// Four 32-bit channels (red, green, blue, alpha), full-precision floating point. 128 BPP.
		/// </summary>
		RGBA32F,

		/// <summary>
		/// Packed 16-bit, 5-bit blue, 6-bit green, 5-bit red. BGR byte order, unsigned normalized. 16 BPP.
		/// </summary>
		B5G6R5,

		/// <summary>
		/// Packed 16-bit, 5-bit red, 6-bit green, 5-bit blue. RGB byte order, unsigned normalized. 16 BPP.
		/// </summary>
		R5G6B5,

		/// <summary>
		/// Packed 16-bit, 4-bit per channel (blue, green, red, alpha). BGRA byte order, unsigned normalized. 16 BPP.
		/// </summary>
		BGRA4,

		/// <summary>
		/// Packed 16-bit, 4-bit per channel (red, green, blue, alpha), unsigned normalized. 16 BPP.
		/// </summary>
		RGBA4,

		/// <summary>
		/// Packed 16-bit, 5-bit blue, 5-bit green, 5-bit red, 1-bit alpha. BGRA byte order, unsigned normalized. 16 BPP.
		/// </summary>
		BGR5A1,

		/// <summary>
		/// Packed 16-bit, 5-bit red, 5-bit green, 5-bit blue, 1-bit alpha, unsigned normalized. 16 BPP.
		/// </summary>
		RGB5A1,

		/// <summary>
		/// Packed 32-bit, 10-bit red, 10-bit green, 10-bit blue, 2-bit alpha, unsigned normalized. 32 BPP.
		/// </summary>
		RGB10A2,

		/// <summary>
		/// Packed 32-bit, 10-bit red, 10-bit green, 10-bit blue, 2-bit alpha, unsigned integer. 32 BPP.
		/// </summary>
		RGB10A2U,

		/// <summary>
		/// Packed 32-bit, 11-bit red, 11-bit green, 10-bit blue, unsigned floating point. No alpha. 32 BPP.
		/// </summary>
		RG11B10F,

		/// <summary>
		/// Depth formats below.
		/// </summary>
		UnknownDepth,

		/// <summary>
		/// 16-bit depth, unsigned normalized. 16 BPP.
		/// </summary>
		D16,

		/// <summary>
		/// 24-bit depth, unsigned normalized (stored as 32-bit with 8 bits unused). 32 BPP.
		/// </summary>
		D24,

		/// <summary>
		/// 24-bit depth, unsigned normalized, with 8-bit stencil. 32 BPP.
		/// </summary>
		D24S8,

		/// <summary>
		/// 32-bit depth, unsigned normalized. 32 BPP.
		/// </summary>
		D32,

		/// <summary>
		/// 16-bit depth, floating point. 16 BPP.
		/// </summary>
		D16F,

		/// <summary>
		/// 24-bit depth, floating point (stored as 32-bit). 32 BPP.
		/// </summary>
		D24F,

		/// <summary>
		/// 32-bit depth, floating point. 32 BPP.
		/// </summary>
		D32F,

		/// <summary>
		/// 32-bit depth, floating point, with 8-bit stencil (stored as 64-bit). 64 BPP.
		/// </summary>
		D32FS8,

		/// <summary>
		/// 8-bit stencil only, no depth. 8 BPP.
		/// </summary>
		D0S8,

		Count
	}

	public enum UniformType
	{
		/// <summary>
		/// Sampler.
		/// </summary>
		Sampler,

		/// <summary>
		/// Reserved, do not use.
		/// </summary>
		End,

		/// <summary>
		/// 4 floats vector.
		/// </summary>
		Vec4,

		/// <summary>
		/// 3x3 matrix.
		/// </summary>
		Mat3,

		/// <summary>
		/// 4x4 matrix.
		/// </summary>
		Mat4,

		Count
	}

	public enum UniformFreq
	{
		/// <summary>
		/// Changing per draw call.
		/// </summary>
		Draw,

		/// <summary>
		/// Changing per view.
		/// </summary>
		View,

		/// <summary>
		/// Changing per frame.
		/// </summary>
		Frame,

		Count
	}

	public enum ColorSpace
	{
		/// <summary>
		/// sRGB: BT.709 primaries, sRGB transfer function.
		/// </summary>
		Srgb,

		/// <summary>
		/// Display P3: P3 primaries, D65 white point, sRGB transfer function.
		/// </summary>
		DisplayP3,

		/// <summary>
		/// scRGB: BT.709 primaries, linear. 1.0 is SDR white, values above it are
		/// brighter (HDR), values below 0.0 are colors outside of BT.709 gamut.
		/// Needs floating point color format (`TextureFormat::RGBA16F`).
		/// </summary>
		ScRgb,

		/// <summary>
		/// HDR10: BT.2020 primaries, SMPTE ST 2084 (PQ) transfer function. 1.0 is
		/// 10000 cd/m^2. Needs at least 10-bit color format (`TextureFormat::RGB10A2`).
		/// </summary>
		Bt2100Pq,

		/// <summary>
		/// HLG: BT.2020 primaries, ARIB STD-B67 (HLG) transfer function. Needs at
		/// least 10-bit color format (`TextureFormat::RGB10A2`).
		/// </summary>
		Bt2100Hlg,

		Count
	}

	public enum BackbufferRatio
	{
		/// <summary>
		/// Equal to the main window's backbuffer.
		/// </summary>
		Equal,

		/// <summary>
		/// One half size of the main window's backbuffer.
		/// </summary>
		Half,

		/// <summary>
		/// One quarter size of the main window's backbuffer.
		/// </summary>
		Quarter,

		/// <summary>
		/// One eighth size of the main window's backbuffer.
		/// </summary>
		Eighth,

		/// <summary>
		/// One sixteenth size of the main window's backbuffer.
		/// </summary>
		Sixteenth,

		/// <summary>
		/// Double size of the main window's backbuffer.
		/// </summary>
		Double,

		Count
	}

	public enum OcclusionQueryResult
	{
		/// <summary>
		/// Query failed test.
		/// </summary>
		Invisible,

		/// <summary>
		/// Query passed test.
		/// </summary>
		Visible,

		/// <summary>
		/// Query result is not available yet.
		/// </summary>
		NoResult,

		Count
	}

	public enum VideoCodec
	{
		/// <summary>
		/// H.264 / AVC.
		/// </summary>
		H264,

		/// <summary>
		/// H.265 / HEVC.
		/// </summary>
		H265,

		/// <summary>
		/// AV1.
		/// </summary>
		AV1,

		Count
	}

	public enum Topology
	{
		/// <summary>
		/// Triangle list.
		/// </summary>
		TriList,

		/// <summary>
		/// Triangle strip.
		/// </summary>
		TriStrip,

		/// <summary>
		/// Line list.
		/// </summary>
		LineList,

		/// <summary>
		/// Line strip.
		/// </summary>
		LineStrip,

		/// <summary>
		/// Point list.
		/// </summary>
		PointList,

		Count
	}

	public enum TopologyConvert
	{
		/// <summary>
		/// Flip winding order of triangle list.
		/// </summary>
		TriListFlipWinding,

		/// <summary>
		/// Flip winding order of triangle strip.
		/// </summary>
		TriStripFlipWinding,

		/// <summary>
		/// Convert triangle list to line list.
		/// </summary>
		TriListToLineList,

		/// <summary>
		/// Convert triangle strip to triangle list.
		/// </summary>
		TriStripToTriList,

		/// <summary>
		/// Convert line strip to line list.
		/// </summary>
		LineStripToLineList,

		Count
	}

	public enum TopologySort
	{
		DirectionFrontToBackMin,
		DirectionFrontToBackAvg,
		DirectionFrontToBackMax,
		DirectionBackToFrontMin,
		DirectionBackToFrontAvg,
		DirectionBackToFrontMax,
		DistanceFrontToBackMin,
		DistanceFrontToBackAvg,
		DistanceFrontToBackMax,
		DistanceBackToFrontMin,
		DistanceBackToFrontAvg,
		DistanceBackToFrontMax,

		Count
	}

	public enum ViewMode
	{
		/// <summary>
		/// Default sort order.
		/// </summary>
		Default,

		/// <summary>
		/// Sort in the same order in which submit calls were called.
		/// </summary>
		Sequential,

		/// <summary>
		/// Sort draw call depth in ascending order.
		/// </summary>
		DepthAscending,

		/// <summary>
		/// Sort draw call depth in descending order.
		/// </summary>
		DepthDescending,

		Count
	}

	public enum ViewStatsType
	{
		/// <summary>
		/// Blits submitted to the view.
		/// </summary>
		Blit,

		/// <summary>
		/// Compute dispatches submitted to the view.
		/// </summary>
		Compute,

		/// <summary>
		/// Draw calls submitted to the view.
		/// </summary>
		Draw,

		Count
	}

	public enum MemoryType
	{
		/// <summary>
		/// Textures, not render targets.
		/// </summary>
		Texture,

		/// <summary>
		/// Render target and depth stencil textures, their samples and resolved copies.
		/// </summary>
		RenderTarget,

		/// <summary>
		/// Vertex, index, dynamic, compute, indirect and transient buffers.
		/// </summary>
		Buffer,

		/// <summary>
		/// Uniform (constant) buffers.
		/// </summary>
		UniformBuffer,

		/// <summary>
		/// Upload and read back memory.
		/// </summary>
		Staging,

		/// <summary>
		/// Swap chains' back buffers.
		/// </summary>
		SwapChain,

		/// <summary>
		/// Descriptor heaps, query heaps, scratch, allocators' free and cached memory, and other renderer internals.
		/// </summary>
		Internal,

		Count
	}

	public enum ShadingRate
	{
		/// <summary>
		/// 1x1
		/// </summary>
		Rate1x1,

		/// <summary>
		/// 1x2
		/// </summary>
		Rate1x2,

		/// <summary>
		/// 2x1
		/// </summary>
		Rate2x1,

		/// <summary>
		/// 2x2
		/// </summary>
		Rate2x2,

		/// <summary>
		/// 2x4
		/// </summary>
		Rate2x4,

		/// <summary>
		/// 4x2
		/// </summary>
		Rate4x2,

		/// <summary>
		/// 4x4
		/// </summary>
		Rate4x4,

		Count
	}

	public enum NativeWindowHandleType
	{
		/// <summary>
		/// Platform default handle type (X11 on Linux).
		/// </summary>
		Default,

		/// <summary>
		/// Wayland.
		/// </summary>
		Wayland,

		Count
	}

	public enum RenderFrame
	{
		/// <summary>
		/// Renderer context is not created yet.
		/// </summary>
		NoContext,

		/// <summary>
		/// Renderer context is created and rendering.
		/// </summary>
		Render,

		/// <summary>
		/// Renderer context wait for main thread signal timed out without rendering.
		/// </summary>
		Timeout,

		/// <summary>
		/// Renderer context is getting destroyed.
		/// </summary>
		Exiting,

		Count
	}

	public unsafe partial struct Caps
	{
		public unsafe partial struct GPU
		{
			public PciId vendorId;
			public ushort deviceId;
		}

		public unsafe partial struct Limits
		{
			public uint maxDrawCalls;
			public uint maxBlits;
			public uint maxTextureSize;
			public uint maxTextureLayers;
			public uint maxViews;
			public uint maxFrameBuffers;
			public uint maxFBAttachments;
			public uint maxPrograms;
			public uint maxShaders;
			public uint maxTextures;
			public uint maxTextureSamplers;
			public uint maxComputeBindings;
			public uint maxVertexLayouts;
			public uint maxVertexStreams;
			public uint maxVertexAttributes;
			public uint maxInstanceData;
			public uint maxIndexBuffers;
			public uint maxVertexBuffers;
			public uint maxDynamicIndexBuffers;
			public uint maxDynamicVertexBuffers;
			public uint maxUniforms;
			public uint maxOcclusionQueries;
			public uint maxEncoders;
			public uint minResourceCbSize;
			public uint minTransientVbSize;
			public uint minTransientIbSize;
			public uint minUniformBufferSize;
			public uint minUniformCacheSize;
			public uint blitRowPitchAlign;
			public uint blitOffsetAlign;
		}

		public RendererType rendererType;
		public CapsFlags supported;
		public PciId vendorId;
		public ushort deviceId;
		public byte homogeneousDepth;
		public byte originBottomLeft;
		public byte numGPUs;
		public fixed uint gpu[4];
		public Limits limits;
		public fixed byte colorSpace[5];
		public fixed uint formats[105];
		public fixed uint codecs[3];
	}

	public unsafe partial struct InternalData
	{
		public Caps* caps;
		public void* context;
		public void* queue;
	}

	public unsafe partial struct PlatformData
	{
		public void* context;
		public void* queue;
		public NativeWindowHandleType type;
	}

	public unsafe partial struct SwapChain
	{
		public void* nwh;
		public void* ndt;
		public uint width;
		public uint height;
		public SwapChainFlags flags;
		public TextureFormat formatColor;
		public ColorSpace colorSpace;
		public TextureFormat formatDepthStencil;
		public TextureHandle depth;
		public byte numBackBuffers;
		public byte maxFrameLatency;
	}

	public unsafe partial struct Init
	{
		public unsafe partial struct Limits
		{
			public ushort maxEncoders;
			public uint numDrawCalls;
			public uint numDrawCallPeakFrames;
			public uint minViews;
			public uint minResourceCbSize;
			public uint minTransientVbSize;
			public uint minTransientIbSize;
			public uint minUniformBufferSize;
			public uint minUniformCacheSize;
			public uint numTransientKeepFrames;
		}

		public RendererType type;
		public RendererType backendType;
		public PciId vendorId;
		public ushort deviceId;
		public CapsFlags capabilities;
		public byte debug;
		public DiagnosticFlags diagnostics;
		public byte profile;
		public byte fallback;
		public byte videoDecode;
		public PlatformData platformData;
		public SwapChain swapChain;
		public ResetFlags reset;
		public Limits limits;
		public IntPtr callback;
		public IntPtr allocator;
	}

	public unsafe partial struct Memory
	{
		public byte* data;
		public uint size;
	}

	public unsafe partial struct TransientIndexBuffer
	{
		public byte* data;
		public uint size;
		public uint startIndex;
		public IndexBufferHandle handle;
		public byte isIndex16;
	}

	public unsafe partial struct TransientVertexBuffer
	{
		public byte* data;
		public uint size;
		public uint startVertex;
		public ushort stride;
		public VertexBufferHandle handle;
		public VertexLayoutHandle layoutHandle;
	}

	public unsafe partial struct InstanceDataBuffer
	{
		public byte* data;
		public uint size;
		public uint offset;
		public uint num;
		public ushort stride;
		public VertexBufferHandle handle;
	}

	public unsafe partial struct TextureRegion
	{
		public TextureHandle handle;
		public byte mip;
		public ushort x;
		public ushort y;
		public ushort z;
		public ushort width;
		public ushort height;
		public ushort depth;
	}

	public unsafe partial struct BufferRegion
	{
		public BufferHandle handle;
		public uint offset;
		public uint size;
		public uint rowPitch;
		public uint slicePitch;
	}

	public unsafe partial struct TextureInfo
	{
		public TextureFormat format;
		public uint storageSize;
		public ushort width;
		public ushort height;
		public ushort depth;
		public ushort numLayers;
		public byte numMips;
		public byte bitsPerPixel;
		public byte cubeMap;
	}

	public unsafe partial struct VideoDecoderInit
	{
		public uint magic;
		public VideoCodec codec;
		public byte* parameterSets;
		public uint parameterSetsSize;
		public uint cachedAuBytes;
		public VideoDecoderInitFlags flags;
	}

	public unsafe partial struct VideoDecoderAu
	{
		public uint size;
		public long ptsUs;
	}

	public unsafe partial struct VideoDecoderFrame
	{
		public uint magic;
		public byte* bitstream;
		public VideoDecoderAu* aus;
		public uint numAus;
		public long presentationTimeUs;
		public VideoDecodeFrameFlags flags;
	}

	public unsafe partial struct UniformInfo
	{
		public fixed byte name[256];
		public UniformType type;
		public ushort num;
	}

	public unsafe partial struct Attachment
	{
		public Access access;
		public TextureHandle handle;
		public ushort mip;
		public ushort layer;
		public ushort numLayers;
		public AttachmentFlags flags;
	}

	public unsafe partial struct Transform
	{
		public float* data;
		public ushort num;
	}

	public unsafe partial struct ViewStats
	{
		public fixed byte name[256];
		public ushort view;
		public ViewStatsType type;
		public long cpuTimeBegin;
		public long cpuTimeEnd;
		public long gpuTimeBegin;
		public long gpuTimeEnd;
		public uint gpuFrameNum;
	}

	public unsafe partial struct EncoderStats
	{
		public long cpuTimeBegin;
		public long cpuTimeEnd;
	}

	public unsafe partial struct Stats
	{
		public long cpuTimeFrame;
		public long cpuTimeBegin;
		public long cpuTimeEnd;
		public long cpuTimerFreq;
		public long gpuTimeBegin;
		public long gpuTimeEnd;
		public long gpuTimerFreq;
		public long waitRender;
		public long waitSubmit;
		public long latencySleep;
		public long latencyTotal;
		public long latencySimulation;
		public long latencyRenderSubmit;
		public long latencyPresent;
		public long latencyQueue;
		public long latencyGpu;
		public uint numDraw;
		public uint numCompute;
		public uint numBlit;
		public uint numBlitRepack;
		public uint numDrawCallsPeak;
		public uint maxGpuLatency;
		public uint gpuFrameNum;
		public ushort numDynamicIndexBuffers;
		public ushort numDynamicVertexBuffers;
		public ushort numFrameBuffers;
		public ushort numIndexBuffers;
		public ushort numOcclusionQueries;
		public ushort numPrograms;
		public ushort numShaders;
		public ushort numTextures;
		public ushort numUniforms;
		public ushort numVertexBuffers;
		public ushort numVertexLayouts;
		public long textureMemoryUsed;
		public long rtMemoryUsed;
		public int transientVbUsed;
		public int transientIbUsed;
		public fixed uint numPrims[5];
		public long gpuMemoryMax;
		public long gpuMemoryUsed;
		public ushort width;
		public ushort height;
		public ushort textWidth;
		public ushort textHeight;
		public ushort numViewStats;
		public ViewStats* viewStats;
		public byte numEncoders;
		public EncoderStats* encoderStats;
		public long transientTextureMemoryUsed;
		public long transientTextureMemoryAliased;
		public fixed long memoryUsed[7];
	}

	public unsafe partial struct VertexLayout
	{
		public uint hash;
		public ushort stride;
		public fixed ushort offset[26];
		public fixed ushort attributes[26];
	}

	public partial struct Encoder
	{
		public IntPtr ptr;

		/// <summary>
		/// Whether bgfx handed one out. Not when its pool is spent.
		/// </summary>
		public bool IsValid => ptr != IntPtr.Zero;
	}

	public partial struct DynamicIndexBufferHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static DynamicIndexBufferHandle Invalid => new DynamicIndexBufferHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct DynamicVertexBufferHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static DynamicVertexBufferHandle Invalid => new DynamicVertexBufferHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct FrameBufferHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static FrameBufferHandle Invalid => new FrameBufferHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct IndexBufferHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static IndexBufferHandle Invalid => new IndexBufferHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct IndirectBufferHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static IndirectBufferHandle Invalid => new IndirectBufferHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct OcclusionQueryHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static OcclusionQueryHandle Invalid => new OcclusionQueryHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct ProgramHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static ProgramHandle Invalid => new ProgramHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct ShaderHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static ShaderHandle Invalid => new ShaderHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct TextureHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static TextureHandle Invalid => new TextureHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct UniformHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static UniformHandle Invalid => new UniformHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct VertexBufferHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static VertexBufferHandle Invalid => new VertexBufferHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct VertexLayoutHandle
	{
		public ushort idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static VertexLayoutHandle Invalid => new VertexLayoutHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}

	public partial struct BufferHandle
	{
		public ushort idx;
		public ushort type;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static BufferHandle Invalid => new BufferHandle { idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => idx != UInt16.MaxValue;
	}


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

		/// <summary>
		/// Pack vertex attribute into vertex stream format.
		/// </summary>
		///
		/// <param name="input">Value to be packed into vertex stream.</param>
		/// <param name="inputNormalized">`true` if input value is already normalized.</param>
		/// <param name="attr">Attribute to pack.</param>
		/// <param name="layout">Vertex stream layout.</param>
		/// <param name="data">Destination vertex stream where data will be packed.</param>
		/// <param name="index">Vertex index that will be modified.</param>
		///
		public static unsafe void VertexPack(ReadOnlySpan<float> input, bool inputNormalized, Attrib attr, in VertexLayout layout, void* data, uint index = 0)
			=> bgfx.Native.vertex_pack(input, inputNormalized, attr, in layout, data, index);

		/// <summary>
		/// Unpack vertex attribute from vertex stream format.
		/// </summary>
		///
		/// <param name="output">Result of unpacking.</param>
		/// <param name="attr">Attribute to unpack.</param>
		/// <param name="layout">Vertex stream layout.</param>
		/// <param name="data">Source vertex stream from where data will be unpacked.</param>
		/// <param name="index">Vertex index that will be unpacked.</param>
		///
		public static unsafe void VertexUnpack(Span<float> output, Attrib attr, in VertexLayout layout, void* data, uint index = 0)
			=> bgfx.Native.vertex_unpack(output, attr, in layout, data, index);

		/// <summary>
		/// Converts vertex stream data from one vertex stream format to another.
		/// </summary>
		///
		/// <param name="dstLayout">Destination vertex stream layout.</param>
		/// <param name="dstData">Destination vertex stream.</param>
		/// <param name="srcLayout">Source vertex stream layout.</param>
		/// <param name="srcData">Source vertex stream data.</param>
		/// <param name="num">Number of vertices to convert from source to destination.</param>
		///
		public static unsafe void VertexConvert(in VertexLayout dstLayout, void* dstData, in VertexLayout srcLayout, void* srcData, uint num = 1)
			=> bgfx.Native.vertex_convert(in dstLayout, dstData, in srcLayout, srcData, num);

		/// <summary>
		/// Convert index buffer for use with different primitive topologies.
		/// </summary>
		///
		/// <param name="conversion">Conversion type, see `TopologyConvert::Enum`.</param>
		/// <param name="dst">Destination index buffer. If this argument is NULL function will return number of indices after conversion.</param>
		/// <param name="dstSize">Destination index buffer in bytes. It must be large enough to contain output indices. If destination size is insufficient index buffer will be truncated.</param>
		/// <param name="indices">Source indices.</param>
		/// <param name="numIndices">Number of input indices.</param>
		/// <param name="index32">Set to `true` if input indices are 32-bit.</param>
		///
		/// <returns>Number of output indices after conversion.</returns>
		///
		public static unsafe uint TopologyConvert(TopologyConvert conversion, void* dst, uint dstSize, void* indices, uint numIndices, bool index32)
			=> bgfx.Native.topology_convert(conversion, dst, dstSize, indices, numIndices, index32);

		/// <summary>
		/// Sort indices.
		/// </summary>
		///
		/// <param name="sort">Sort order, see `TopologySort::Enum`.</param>
		/// <param name="dst">Destination index buffer.</param>
		/// <param name="dstSize">Destination index buffer in bytes. It must be large enough to contain output indices. If destination size is insufficient index buffer will be truncated.</param>
		/// <param name="dir">Direction (vector must be normalized).</param>
		/// <param name="pos">Position.</param>
		/// <param name="vertices">Pointer to first vertex represented as float x, y, z. Must contain at least number of vertices referencende by index buffer.</param>
		/// <param name="stride">Vertex stride.</param>
		/// <param name="indices">Source indices.</param>
		/// <param name="numIndices">Number of input indices.</param>
		/// <param name="index32">Set to `true` if input indices are 32-bit.</param>
		///
		public static unsafe void TopologySortTriList(TopologySort sort, void* dst, uint dstSize, ReadOnlySpan<float> dir, ReadOnlySpan<float> pos, void* vertices, uint stride, void* indices, uint numIndices, bool index32)
			=> bgfx.Native.topology_sort_tri_list(sort, dst, dstSize, dir, pos, vertices, stride, indices, numIndices, index32);

		/// <summary>
		/// Returns supported backend API renderers.
		/// </summary>
		///
		/// <param name="enum">Array where supported renderers will be written.</param>
		///
		/// <returns>Number of supported renderers.</returns>
		///
		/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>enum</c> to pass NULL.</remarks>
		///
		public static byte GetSupportedRenderers(Span<RendererType> @enum)
			=> bgfx.Native.get_supported_renderers(@enum);

		/// <summary>
		/// Returns supported backend API renderers.
		/// </summary>
		///
		/// <param name="max">Maximum number of elements in enum array.</param>
		///
		/// <returns>Number of supported renderers.</returns>
		///
		/// <remarks>Passes NULL for <c>enum</c>.</remarks>
		///
		public static byte GetSupportedRenderers(byte max = 0)
			=> bgfx.Native.get_supported_renderers(max);

		/// <summary>
		/// Returns name of renderer.
		/// </summary>
		///
		/// <param name="type">Renderer backend type. See: `bgfx::RendererType`</param>
		///
		/// <returns>Name of renderer.</returns>
		///
		public static string GetRendererName(RendererType type)
			=> bgfx.Utf8ToString(bgfx.Native.get_renderer_name(type));

		/// <summary>
		/// Initialize the bgfx library.
		/// </summary>
		///
		/// <param name="init">Initialization parameters. See: `bgfx::Init` for more info.</param>
		///
		/// <returns>`true` if initialization was successful.</returns>
		///
		public static bool Init(in Init init)
			=> bgfx.Native.init(in init);

		/// <summary>
		/// Shutdown bgfx library.
		/// </summary>
		///
		public static void Shutdown()
			=> bgfx.Native.shutdown();

		/// <summary>
		/// Reset graphic settings and back-buffer size.
		///
		/// @attention This call doesn’t change the window size, it just resizes
		///   the back-buffer. Your windowing code controls the window size.
		///
		/// </summary>
		///
		/// <param name="flags">See: `BGFX_RESET_*` for more info.   - `BGFX_RESET_NONE` - No reset flags.   - `BGFX_RESET_VSYNC` - Enable V-Sync.   - `BGFX_RESET_MAXANISOTROPY` - Turn on/off max anisotropy.   - `BGFX_RESET_CAPTURE` - Begin screen capture.   - `BGFX_RESET_FLUSH_AFTER_RENDER` - Flush rendering after submitting to GPU.   - `BGFX_RESET_FLIP_AFTER_RENDER` - This flag  specifies where flip     occurs. Default behaviour is that flip occurs before rendering new     frame. This flag only has effect when `BGFX_CONFIG_MULTITHREADED=0`.   - `BGFX_RESET_LOW_LATENCY_ON` - Enable low latency mode (NVIDIA Reflex).     Availability depends on: `BGFX_CAPS_LOW_LATENCY`.   - `BGFX_RESET_LOW_LATENCY_BOOST` - Enable low latency mode, and keep GPU     clocks high even when GPU is mostly idle. Availability depends on:     `BGFX_CAPS_LOW_LATENCY`. Set either `BGFX_RESET_LOW_LATENCY_ON` or     `BGFX_RESET_LOW_LATENCY_BOOST`, not both. Per-surface settings are not here. `BGFX_SWAP_CHAIN_*` flags belong on `SwapChain::flags`, and are ignored if passed here.</param>
		/// <param name="swapChain">Main window swap chain. When `NULL` the main window is left untouched and only the device and frame globals above are applied, which is what an application driving its own swap chains wants. Otherwise the main window takes on this description: resize it, change its format, or change its per-surface flags. Fields left neutral keep their current value. A new `nwh` moves the main window to another native window: the renderer recreates the main swap chain for it and keeps the device, context and every GPU resource. `ndt` must stay what `bgfx::init` received. Must be `NULL` when `bgfx::init` created no main window.</param>
		///
		/// <remarks>Never passes NULL for <c>swapChain</c>. Use the overload without <c>swapChain</c> to pass NULL.</remarks>
		///
		public static void Reset(ResetFlags flags, in SwapChain swapChain)
			=> bgfx.Native.reset((uint)flags, in swapChain);

		/// <summary>
		/// Reset graphic settings and back-buffer size.
		///
		/// @attention This call doesn’t change the window size, it just resizes
		///   the back-buffer. Your windowing code controls the window size.
		///
		/// </summary>
		///
		/// <param name="flags">See: `BGFX_RESET_*` for more info.   - `BGFX_RESET_NONE` - No reset flags.   - `BGFX_RESET_VSYNC` - Enable V-Sync.   - `BGFX_RESET_MAXANISOTROPY` - Turn on/off max anisotropy.   - `BGFX_RESET_CAPTURE` - Begin screen capture.   - `BGFX_RESET_FLUSH_AFTER_RENDER` - Flush rendering after submitting to GPU.   - `BGFX_RESET_FLIP_AFTER_RENDER` - This flag  specifies where flip     occurs. Default behaviour is that flip occurs before rendering new     frame. This flag only has effect when `BGFX_CONFIG_MULTITHREADED=0`.   - `BGFX_RESET_LOW_LATENCY_ON` - Enable low latency mode (NVIDIA Reflex).     Availability depends on: `BGFX_CAPS_LOW_LATENCY`.   - `BGFX_RESET_LOW_LATENCY_BOOST` - Enable low latency mode, and keep GPU     clocks high even when GPU is mostly idle. Availability depends on:     `BGFX_CAPS_LOW_LATENCY`. Set either `BGFX_RESET_LOW_LATENCY_ON` or     `BGFX_RESET_LOW_LATENCY_BOOST`, not both. Per-surface settings are not here. `BGFX_SWAP_CHAIN_*` flags belong on `SwapChain::flags`, and are ignored if passed here.</param>
		///
		/// <remarks>Passes NULL for <c>swapChain</c>.</remarks>
		///
		public static void Reset(ResetFlags flags = ResetFlags.None)
			=> bgfx.Native.reset((uint)flags);

		/// <summary>
		/// Advance to next frame. This is the main frame-advancement call on the
		/// API thread (the thread from which `bgfx::init` was called).
		///
		/// **Multithreaded renderer** (`BGFX_CONFIG_MULTITHREADED=1`, default):
		/// This call waits for the render thread to finish processing the previous
		/// frame, then swaps internal submit/render buffers, signals the render
		/// thread to begin processing the new frame via `bgfx::renderFrame`, and
		/// returns immediately. The render thread and API thread then run in
		/// parallel: the API thread builds the next frame while the render thread
		/// executes GPU commands for the current frame.
		///
		/// **Single-threaded renderer** (`BGFX_CONFIG_MULTITHREADED=0`, or when
		/// `bgfx::renderFrame` and `bgfx::init` are called from the same thread):
		/// This call swaps internal buffers and performs frame rendering inline
		/// (internally calls `bgfx::renderFrame`), then returns.
		///
		/// @remarks
		///   Must be called from the API thread (the thread that called
		///   `bgfx::init`). In multithreaded mode, this call synchronizes with
		///   `bgfx::renderFrame` running on the render thread via semaphores:
		///   `bgfx::frame` waits for the render thread to finish, then posts a
		///   signal that `bgfx::renderFrame` waits on to begin the next frame.
		///   See also: `bgfx::renderFrame`.
		///
		/// </summary>
		///
		/// <param name="flags">Frame flags. See: `BGFX_FRAME_*` for more info.   - `BGFX_FRAME_NONE` - No frame flag.   - `BGFX_FRAME_DEBUG_CAPTURE` - Capture frame with graphics debugger.   - `BGFX_FRAME_DISCARD` - Discard all draw calls.   - `BGFX_FRAME_FLUSH` - Execute all rendering commands     without presenting the backbuffer.</param>
		///
		/// <returns>Current frame number. This might be used in conjunction with double/multi buffering data outside the library and passing it to library via `bgfx::makeRef` calls.</returns>
		///
		public static uint Frame(FrameFlags flags = FrameFlags.None)
			=> bgfx.Native.frame((byte)flags);

		/// <summary>
		/// Returns current renderer backend API type.
		///
		/// @remarks
		///   Library must be initialized.
		///
		/// </summary>
		///
		/// <returns>Renderer backend type. See: `bgfx::RendererType`</returns>
		///
		public static RendererType GetRendererType()
			=> bgfx.Native.get_renderer_type();

		/// <summary>
		/// Returns renderer capabilities.
		///
		/// @remarks
		///   Library must be initialized.
		///
		/// </summary>
		///
		/// <returns>Pointer to static `bgfx::Caps` structure.</returns>
		///
		public static unsafe Caps* GetCaps()
			=> bgfx.Native.get_caps();

		/// <summary>
		/// Returns performance counters.
		///
		/// @attention Pointer returned is valid until `bgfx::frame` is called.
		///
		/// </summary>
		///
		/// <returns>Performance counters.</returns>
		///
		public static unsafe Stats* GetStats()
			=> bgfx.Native.get_stats();

		/// <summary>
		/// Allocate buffer to pass to bgfx calls. Data will be freed inside bgfx.
		/// </summary>
		///
		/// <param name="size">Size to allocate.</param>
		///
		/// <returns>Allocated memory.</returns>
		///
		public static unsafe Memory* Alloc(uint size)
			=> bgfx.Native.alloc(size);

		/// <summary>
		/// Allocate buffer and copy data into it. Data will be freed inside bgfx.
		/// </summary>
		///
		/// <param name="data">Pointer to data to be copied.</param>
		///
		/// <returns>Allocated memory.</returns>
		///
		/// <exception cref="ArgumentException"><paramref name="data"/> is empty.</exception>
		public static unsafe Memory* Copy(ReadOnlySpan<byte> data)
			=> bgfx.CopyOf(data, nameof(data));

		/// <summary>
		/// Allocate buffer and copy data into it. Data will be freed inside bgfx.
		/// </summary>
		///
		/// <param name="data">Pointer to data to be copied.</param>
		///
		/// <typeparam name="T">What <c>data</c> is a span of.</typeparam>
		///
		/// <returns>Allocated memory.</returns>
		///
		/// <exception cref="ArgumentException"><paramref name="data"/> is empty.</exception>
		public static unsafe Memory* Copy<T>(ReadOnlySpan<T> data) where T : unmanaged
			=> bgfx.CopyOf(data, nameof(data));

		/// <summary>
		/// Make reference to data to pass to bgfx. Unlike `bgfx::alloc`, this call
		/// doesn't allocate memory for data. It just copies the data pointer. You
		/// can pass `ReleaseFn` function pointer to release this memory after it's
		/// consumed, otherwise you must make sure data is available for at least 2
		/// `bgfx::frame` calls. `ReleaseFn` function must be able to be called
		/// from any thread.
		///
		/// @attention Data passed must be available for at least 2 `bgfx::frame` calls.
		///
		/// </summary>
		///
		/// <param name="data">Pointer to data.</param>
		/// <param name="size">Size of data.</param>
		///
		/// <returns>Referenced memory.</returns>
		///
		public static unsafe Memory* MakeRef(void* data, uint size)
			=> bgfx.Native.make_ref(data, size);

		/// <summary>
		/// Make reference to data to pass to bgfx. Unlike `bgfx::alloc`, this call
		/// doesn't allocate memory for data. It just copies the data pointer. You
		/// can pass `ReleaseFn` function pointer to release this memory after it's
		/// consumed, otherwise you must make sure data is available for at least 2
		/// `bgfx::frame` calls. `ReleaseFn` function must be able to be called
		/// from any thread.
		///
		/// @attention Data passed must be available for at least 2 `bgfx::frame` calls.
		///
		/// </summary>
		///
		/// <param name="data">Pointer to data.</param>
		/// <param name="size">Size of data.</param>
		/// <param name="releaseFn">Callback function to release memory after use.</param>
		/// <param name="userData">User data to be passed to callback function.</param>
		///
		/// <returns>Referenced memory.</returns>
		///
		public static unsafe Memory* MakeRef(void* data, uint size, IntPtr releaseFn = default, void* userData = null)
			=> bgfx.Native.make_ref_release(data, size, releaseFn, userData);

		/// <summary>
		/// Set debug flags.
		/// </summary>
		///
		/// <param name="debug">Available flags:   - `BGFX_DEBUG_IFH` - Infinitely fast hardware. When this flag is set     all rendering calls will be skipped. This is useful when profiling     to quickly assess potential bottlenecks between CPU and GPU.   - `BGFX_DEBUG_PROFILER` - Enable profiler.   - `BGFX_DEBUG_STATS` - Display internal statistics.   - `BGFX_DEBUG_TEXT` - Display debug text.   - `BGFX_DEBUG_WIREFRAME` - Wireframe rendering. All rendering     primitives will be rendered as lines.</param>
		/// <param name="handle">Frame buffer the debug text and statistics are drawn on. Invalid handle selects the window bgfx was initialized with.</param>
		/// <param name="scale">Debug text scale factor. 0 is the same as 1.</param>
		///
		public static void SetDebug(DebugFlags debug, FrameBufferHandle? handle = null, byte scale = 0)
			=> bgfx.Native.set_debug((uint)debug, handle ?? FrameBufferHandle.Invalid, scale);

		/// <summary>
		/// Clear internal debug text buffer.
		/// </summary>
		///
		/// <param name="attr">Background color.</param>
		/// <param name="small">Default 8x16 or 8x8 font.</param>
		///
		public static void DbgTextClear(byte attr = 0, bool small = false)
			=> bgfx.Native.dbg_text_clear(attr, small);

		/// <summary>
		/// Print formatted data to internal debug text character-buffer (VGA-compatible text mode).
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window.</param>
		/// <param name="y">Position y from the top corner of the window.</param>
		/// <param name="attr">Color palette. Where top 4-bits represent index of background, and bottom 4-bits represent foreground color from standard VGA text palette (ANSI escape codes).</param>
		/// <param name="format">`printf` style format.</param>
		///
		public static void DbgTextPrintf(ushort x, ushort y, byte attr, string format, string args)
			=> bgfx.Native.dbg_text_printf(x, y, attr, format, args);

		/// <summary>
		/// Print formatted data from variable argument list to internal debug text character-buffer (VGA-compatible text mode).
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window.</param>
		/// <param name="y">Position y from the top corner of the window.</param>
		/// <param name="attr">Color palette. Where top 4-bits represent index of background, and bottom 4-bits represent foreground color from standard VGA text palette (ANSI escape codes).</param>
		/// <param name="format">`printf` style format.</param>
		/// <param name="argList">Variable arguments list for format string.</param>
		///
		public static void DbgTextPrintfVargs(ushort x, ushort y, byte attr, string format, IntPtr argList)
			=> bgfx.Native.dbg_text_vprintf(x, y, attr, format, argList);

		/// <summary>
		/// Draw image into internal debug text buffer.
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window.</param>
		/// <param name="y">Position y from the top corner of the window.</param>
		/// <param name="width">Image width.</param>
		/// <param name="height">Image height.</param>
		/// <param name="data">Raw image data (character/attribute raw encoding).</param>
		/// <param name="pitch">Image pitch in bytes.</param>
		///
		public static unsafe void DbgTextImage(ushort x, ushort y, ushort width, ushort height, void* data, ushort pitch)
			=> bgfx.Native.dbg_text_image(x, y, width, height, data, pitch);

		/// <summary>
		/// Create static index buffer.
		/// </summary>
		///
		/// <param name="mem">Index buffer data.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		public static unsafe IndexBufferHandle CreateIndexBuffer(Memory* mem, BufferFlags flags = BufferFlags.None)
			=> bgfx.Native.create_index_buffer(mem, (ushort)flags);

		/// <summary>
		/// Create static index buffer.
		/// </summary>
		///
		/// <param name="mem">Index buffer data.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe IndexBufferHandle CreateIndexBuffer<T>(ReadOnlySpan<T> mem, BufferFlags flags = BufferFlags.None) where T : unmanaged
			=> bgfx.Native.create_index_buffer(bgfx.CopyOf(mem, nameof(mem)), (ushort)flags);

		/// <summary>
		/// Read back contents of buffer.
		///
		/// @remarks
		///   Read back is asynchronous, and the result is available at the returned frame.
		///   A zero `size` reads the rest of the buffer. `rowPitch` and `slicePitch` are
		///   unused.
		///
		///   Read back is intended for reading GPU written (compute, or draw indirect) buffers
		///   back to the CPU. It's not intended to be used in the main render loop, since it
		///   stalls the GPU.
		///
		/// @attention Buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
		///
		/// </summary>
		///
		/// <param name="src">Source buffer region.</param>
		/// <param name="data">Destination buffer.</param>
		///
		/// <returns>Frame number when the result will be available. See: `bgfx::frame`. If the device is lost before then, `bgfx::CallbackI::fatal` reports `Fatal::DeviceLost` in that frame, and `data` is left untouched.</returns>
		///
		public static unsafe uint Read(in BufferRegion src, void* data)
			=> bgfx.Native.read_buffer(in src, data);

		/// <summary>
		/// Set static index buffer debug name.
		/// </summary>
		///
		/// <param name="handle">Static index buffer handle.</param>
		/// <param name="name">Static index buffer name.</param>
		///
		public static void SetName(IndexBufferHandle handle, string name)
			=> bgfx.Native.set_index_buffer_name(handle, name, int.MaxValue);

		/// <summary>
		/// Destroy static index buffer.
		/// </summary>
		///
		/// <param name="handle">Static index buffer handle.</param>
		///
		public static void Destroy(IndexBufferHandle handle)
			=> bgfx.Native.destroy_index_buffer(handle);

		/// <summary>
		/// Create vertex layout. Vertex layouts are used to describe the format of vertex data.
		/// </summary>
		///
		/// <param name="layout">Vertex layout.</param>
		///
		public static VertexLayoutHandle CreateVertexLayout(in VertexLayout layout)
			=> bgfx.Native.create_vertex_layout(in layout);

		/// <summary>
		/// Destroy vertex layout.
		/// </summary>
		///
		/// <param name="layoutHandle">Vertex layout handle.</param>
		///
		public static void Destroy(VertexLayoutHandle layoutHandle)
			=> bgfx.Native.destroy_vertex_layout(layoutHandle);

		/// <summary>
		/// Create static vertex buffer.
		/// </summary>
		///
		/// <param name="mem">Vertex buffer data.</param>
		/// <param name="layout">Vertex layout.</param>
		/// <param name="flags">Buffer creation flags.  - `BGFX_BUFFER_NONE` - No flags.  - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.  - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer      is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.  - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.  - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of      data is passed. If this flag is not specified, and more data is passed on update, the buffer      will be trimmed to fit the existing buffer size. This flag has effect only on dynamic buffers.  - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on index buffers.</param>
		///
		/// <returns>Static vertex buffer handle.</returns>
		///
		public static unsafe VertexBufferHandle CreateVertexBuffer(Memory* mem, in VertexLayout layout, BufferFlags flags = BufferFlags.None)
			=> bgfx.Native.create_vertex_buffer(mem, in layout, (ushort)flags);

		/// <summary>
		/// Create static vertex buffer.
		/// </summary>
		///
		/// <param name="mem">Vertex buffer data.</param>
		/// <param name="layout">Vertex layout.</param>
		/// <param name="flags">Buffer creation flags.  - `BGFX_BUFFER_NONE` - No flags.  - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.  - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer      is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.  - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.  - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of      data is passed. If this flag is not specified, and more data is passed on update, the buffer      will be trimmed to fit the existing buffer size. This flag has effect only on dynamic buffers.  - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on index buffers.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Static vertex buffer handle.</returns>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe VertexBufferHandle CreateVertexBuffer<T>(ReadOnlySpan<T> mem, in VertexLayout layout, BufferFlags flags = BufferFlags.None) where T : unmanaged
			=> bgfx.Native.create_vertex_buffer(bgfx.CopyOf(mem, nameof(mem)), in layout, (ushort)flags);

		/// <summary>
		/// Set static vertex buffer debug name.
		/// </summary>
		///
		/// <param name="handle">Static vertex buffer handle.</param>
		/// <param name="name">Static vertex buffer name.</param>
		///
		public static void SetName(VertexBufferHandle handle, string name)
			=> bgfx.Native.set_vertex_buffer_name(handle, name, int.MaxValue);

		/// <summary>
		/// Destroy static vertex buffer.
		/// </summary>
		///
		/// <param name="handle">Static vertex buffer handle.</param>
		///
		public static void Destroy(VertexBufferHandle handle)
			=> bgfx.Native.destroy_vertex_buffer(handle);

		/// <summary>
		/// Create empty dynamic index buffer.
		/// </summary>
		///
		/// <param name="num">Number of indices.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		/// <returns>Dynamic index buffer handle.</returns>
		///
		public static DynamicIndexBufferHandle CreateDynamicIndexBuffer(uint num, BufferFlags flags = BufferFlags.None)
			=> bgfx.Native.create_dynamic_index_buffer(num, (ushort)flags);

		/// <summary>
		/// Create a dynamic index buffer and initialize it.
		/// </summary>
		///
		/// <param name="mem">Index buffer data.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		/// <returns>Dynamic index buffer handle.</returns>
		///
		public static unsafe DynamicIndexBufferHandle CreateDynamicIndexBuffer(Memory* mem, BufferFlags flags = BufferFlags.None)
			=> bgfx.Native.create_dynamic_index_buffer_mem(mem, (ushort)flags);

		/// <summary>
		/// Create a dynamic index buffer and initialize it.
		/// </summary>
		///
		/// <param name="mem">Index buffer data.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Dynamic index buffer handle.</returns>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe DynamicIndexBufferHandle CreateDynamicIndexBuffer<T>(ReadOnlySpan<T> mem, BufferFlags flags = BufferFlags.None) where T : unmanaged
			=> bgfx.Native.create_dynamic_index_buffer_mem(bgfx.CopyOf(mem, nameof(mem)), (ushort)flags);

		/// <summary>
		/// Update dynamic index buffer.
		/// </summary>
		///
		/// <param name="handle">Dynamic index buffer handle.</param>
		/// <param name="startIndex">Start index.</param>
		/// <param name="mem">Index buffer data.</param>
		///
		public static unsafe void Update(DynamicIndexBufferHandle handle, uint startIndex, Memory* mem)
			=> bgfx.Native.update_dynamic_index_buffer(handle, startIndex, mem);

		/// <summary>
		/// Update dynamic index buffer.
		/// </summary>
		///
		/// <param name="handle">Dynamic index buffer handle.</param>
		/// <param name="startIndex">Start index.</param>
		/// <param name="mem">Index buffer data.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe void Update<T>(DynamicIndexBufferHandle handle, uint startIndex, ReadOnlySpan<T> mem) where T : unmanaged
			=> bgfx.Native.update_dynamic_index_buffer(handle, startIndex, bgfx.CopyOf(mem, nameof(mem)));

		/// <summary>
		/// Destroy dynamic index buffer.
		/// </summary>
		///
		/// <param name="handle">Dynamic index buffer handle.</param>
		///
		public static void Destroy(DynamicIndexBufferHandle handle)
			=> bgfx.Native.destroy_dynamic_index_buffer(handle);

		/// <summary>
		/// Create empty dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="num">Number of vertices.</param>
		/// <param name="layout">Vertex layout.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		/// <returns>Dynamic vertex buffer handle.</returns>
		///
		public static DynamicVertexBufferHandle CreateDynamicVertexBuffer(uint num, in VertexLayout layout, BufferFlags flags = BufferFlags.None)
			=> bgfx.Native.create_dynamic_vertex_buffer(num, in layout, (ushort)flags);

		/// <summary>
		/// Create dynamic vertex buffer and initialize it.
		/// </summary>
		///
		/// <param name="mem">Vertex buffer data.</param>
		/// <param name="layout">Vertex layout.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		/// <returns>Dynamic vertex buffer handle.</returns>
		///
		public static unsafe DynamicVertexBufferHandle CreateDynamicVertexBuffer(Memory* mem, in VertexLayout layout, BufferFlags flags = BufferFlags.None)
			=> bgfx.Native.create_dynamic_vertex_buffer_mem(mem, in layout, (ushort)flags);

		/// <summary>
		/// Create dynamic vertex buffer and initialize it.
		/// </summary>
		///
		/// <param name="mem">Vertex buffer data.</param>
		/// <param name="layout">Vertex layout.</param>
		/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Dynamic vertex buffer handle.</returns>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe DynamicVertexBufferHandle CreateDynamicVertexBuffer<T>(ReadOnlySpan<T> mem, in VertexLayout layout, BufferFlags flags = BufferFlags.None) where T : unmanaged
			=> bgfx.Native.create_dynamic_vertex_buffer_mem(bgfx.CopyOf(mem, nameof(mem)), in layout, (ushort)flags);

		/// <summary>
		/// Update dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="handle">Dynamic vertex buffer handle.</param>
		/// <param name="startVertex">Start vertex.</param>
		/// <param name="mem">Vertex buffer data.</param>
		///
		public static unsafe void Update(DynamicVertexBufferHandle handle, uint startVertex, Memory* mem)
			=> bgfx.Native.update_dynamic_vertex_buffer(handle, startVertex, mem);

		/// <summary>
		/// Update dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="handle">Dynamic vertex buffer handle.</param>
		/// <param name="startVertex">Start vertex.</param>
		/// <param name="mem">Vertex buffer data.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe void Update<T>(DynamicVertexBufferHandle handle, uint startVertex, ReadOnlySpan<T> mem) where T : unmanaged
			=> bgfx.Native.update_dynamic_vertex_buffer(handle, startVertex, bgfx.CopyOf(mem, nameof(mem)));

		/// <summary>
		/// Destroy dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="handle">Dynamic vertex buffer handle.</param>
		///
		public static void Destroy(DynamicVertexBufferHandle handle)
			=> bgfx.Native.destroy_dynamic_vertex_buffer(handle);

		/// <summary>
		/// Returns number of requested or maximum available indices.
		/// </summary>
		///
		/// <param name="num">Number of required indices.</param>
		/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
		///
		/// <returns>Number of requested or maximum available indices.</returns>
		///
		public static uint GetAvailTransientIndexBuffer(uint num, bool index32 = false)
			=> bgfx.Native.get_avail_transient_index_buffer(num, index32);

		/// <summary>
		/// Returns number of requested or maximum available vertices.
		/// </summary>
		///
		/// <param name="num">Number of required vertices.</param>
		/// <param name="layout">Vertex layout.</param>
		///
		/// <returns>Number of requested or maximum available vertices.</returns>
		///
		public static uint GetAvailTransientVertexBuffer(uint num, in VertexLayout layout)
			=> bgfx.Native.get_avail_transient_vertex_buffer(num, in layout);

		/// <summary>
		/// Returns number of requested or maximum available instance buffer slots.
		/// </summary>
		///
		/// <param name="num">Number of required instances.</param>
		/// <param name="stride">Stride per instance.</param>
		///
		/// <returns>Number of requested or maximum available instance buffer slots.</returns>
		///
		public static uint GetAvailInstanceDataBuffer(uint num, ushort stride)
			=> bgfx.Native.get_avail_instance_data_buffer(num, stride);

		/// <summary>
		/// Allocate transient index buffer.
		///
		/// </summary>
		///
		/// <param name="tib">TransientIndexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
		/// <param name="num">Number of indices to allocate.</param>
		/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
		///
		public static void AllocTransientIndexBuffer(out TransientIndexBuffer tib, uint num, bool index32 = false)
			=> bgfx.Native.alloc_transient_index_buffer(out tib, num, index32);

		/// <summary>
		/// Allocate transient vertex buffer.
		/// </summary>
		///
		/// <param name="tvb">TransientVertexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
		/// <param name="num">Number of vertices to allocate.</param>
		/// <param name="layout">Vertex layout.</param>
		///
		public static void AllocTransientVertexBuffer(out TransientVertexBuffer tvb, uint num, in VertexLayout layout)
			=> bgfx.Native.alloc_transient_vertex_buffer(out tvb, num, in layout);

		/// <summary>
		/// Check for required space and allocate transient vertex and index
		/// buffers. If both space requirements are satisfied function returns
		/// true.
		///
		/// </summary>
		///
		/// <param name="tvb">TransientVertexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
		/// <param name="layout">Vertex layout.</param>
		/// <param name="numVertices">Number of vertices to allocate.</param>
		/// <param name="tib">TransientIndexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
		/// <param name="numIndices">Number of indices to allocate.</param>
		/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
		///
		public static bool AllocTransientBuffers(out TransientVertexBuffer tvb, in VertexLayout layout, uint numVertices, out TransientIndexBuffer tib, uint numIndices, bool index32 = false)
			=> bgfx.Native.alloc_transient_buffers(out tvb, in layout, numVertices, out tib, numIndices, index32);

		/// <summary>
		/// Allocate instance data buffer.
		/// </summary>
		///
		/// <param name="idb">InstanceDataBuffer structure will be filled, and will be valid for duration of frame, and can be reused for multiple draw calls.</param>
		/// <param name="num">Number of instances.</param>
		/// <param name="stride">Instance stride. Must be multiple of 16.</param>
		///
		public static void AllocInstanceDataBuffer(out InstanceDataBuffer idb, uint num, ushort stride)
			=> bgfx.Native.alloc_instance_data_buffer(out idb, num, stride);

		/// <summary>
		/// Create draw indirect buffer.
		/// </summary>
		///
		/// <param name="num">Number of indirect calls.</param>
		///
		/// <returns>Indirect buffer handle.</returns>
		///
		public static IndirectBufferHandle CreateIndirectBuffer(uint num)
			=> bgfx.Native.create_indirect_buffer(num);

		/// <summary>
		/// Destroy draw indirect buffer.
		/// </summary>
		///
		/// <param name="handle">Indirect buffer handle.</param>
		///
		public static void Destroy(IndirectBufferHandle handle)
			=> bgfx.Native.destroy_indirect_buffer(handle);

		/// <summary>
		/// Create shader from memory buffer.
		///
		/// @remarks
		///   Shader binary is obtained by compiling shader offline with shaderc command line tool.
		///
		/// </summary>
		///
		/// <param name="mem">Shader binary.</param>
		///
		/// <returns>Shader handle.</returns>
		///
		public static unsafe ShaderHandle CreateShader(Memory* mem)
			=> bgfx.Native.create_shader(mem);

		/// <summary>
		/// Create shader from memory buffer.
		///
		/// @remarks
		///   Shader binary is obtained by compiling shader offline with shaderc command line tool.
		///
		/// </summary>
		///
		/// <param name="mem">Shader binary.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Shader handle.</returns>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe ShaderHandle CreateShader<T>(ReadOnlySpan<T> mem) where T : unmanaged
			=> bgfx.Native.create_shader(bgfx.CopyOf(mem, nameof(mem)));

		/// <summary>
		/// Returns the number of uniforms and uniform handles used inside a shader.
		///
		/// @remarks
		///   Only non-predefined uniforms are returned.
		///
		/// </summary>
		///
		/// <param name="handle">Shader handle.</param>
		/// <param name="uniforms">UniformHandle array where data will be stored.</param>
		///
		/// <returns>Number of uniforms used by shader.</returns>
		///
		/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>uniforms</c> to pass NULL.</remarks>
		///
		public static ushort GetShaderUniforms(ShaderHandle handle, Span<UniformHandle> uniforms)
			=> bgfx.Native.get_shader_uniforms(handle, uniforms);

		/// <summary>
		/// Returns the number of uniforms and uniform handles used inside a shader.
		///
		/// @remarks
		///   Only non-predefined uniforms are returned.
		///
		/// </summary>
		///
		/// <param name="handle">Shader handle.</param>
		/// <param name="max">Maximum capacity of array.</param>
		///
		/// <returns>Number of uniforms used by shader.</returns>
		///
		/// <remarks>Passes NULL for <c>uniforms</c>.</remarks>
		///
		public static ushort GetShaderUniforms(ShaderHandle handle, ushort max = 0)
			=> bgfx.Native.get_shader_uniforms(handle, max);

		/// <summary>
		/// Set shader debug name.
		/// </summary>
		///
		/// <param name="handle">Shader handle.</param>
		/// <param name="name">Shader name.</param>
		///
		public static void SetName(ShaderHandle handle, string name)
			=> bgfx.Native.set_shader_name(handle, name, int.MaxValue);

		/// <summary>
		/// Destroy shader.
		///
		/// @remark Once a shader program is created with handle,
		///   it is safe to destroy that shader.
		///
		/// </summary>
		///
		/// <param name="handle">Shader handle.</param>
		///
		public static void Destroy(ShaderHandle handle)
			=> bgfx.Native.destroy_shader(handle);

		/// <summary>
		/// Create program with vertex and fragment shaders.
		/// </summary>
		///
		/// <param name="vsh">Vertex shader.</param>
		/// <param name="fsh">Fragment shader.</param>
		/// <param name="destroyShaders">If true, shaders will be destroyed when program is destroyed.</param>
		///
		/// <returns>Program handle if vertex shader output and fragment shader input are matching, otherwise returns invalid program handle.</returns>
		///
		public static ProgramHandle CreateProgram(ShaderHandle vsh, ShaderHandle fsh, bool destroyShaders = false)
			=> bgfx.Native.create_program(vsh, fsh, destroyShaders);

		/// <summary>
		/// Create program with compute shader.
		/// </summary>
		///
		/// <param name="csh">Compute shader.</param>
		/// <param name="destroyShaders">If true, shaders will be destroyed when program is destroyed.</param>
		///
		/// <returns>Program handle.</returns>
		///
		public static ProgramHandle CreateProgram(ShaderHandle csh, bool destroyShaders = false)
			=> bgfx.Native.create_compute_program(csh, destroyShaders);

		/// <summary>
		/// Destroy program.
		/// </summary>
		///
		/// <param name="handle">Program handle.</param>
		///
		public static void Destroy(ProgramHandle handle)
			=> bgfx.Native.destroy_program(handle);

		/// <summary>
		/// Validate texture parameters.
		/// </summary>
		///
		/// <param name="depth">Depth dimension of volume texture.</param>
		/// <param name="cubeMap">Indicates that texture contains cubemap.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture flags. See `BGFX_TEXTURE_*`.</param>
		///
		/// <returns>True if a texture with the same parameters can be created.</returns>
		///
		public static bool IsTextureValid(ushort depth, bool cubeMap, ushort numLayers, TextureFormat format, TextureFlags flags)
			=> bgfx.Native.is_texture_valid(depth, cubeMap, numLayers, format, (ulong)flags);

		/// <summary>
		/// Validate video codec parameters. Use to check whether the requested
		/// combination of codec / bit depth / chroma / dimensions / DPB layout can
		/// be hardware decoded on the current device. Coarse capability discovery
		/// is `Caps::supported &amp; BGFX_CAPS_VIDEO_DECODE` and `Caps::codecs[]`.
		/// </summary>
		///
		/// <param name="codec">Video codec. See: `VideoCodec::Enum`.</param>
		/// <param name="chroma">Chroma subsampling. 0 = 4:2:0, 2 = 4:2:2, 4 = 4:4:4.</param>
		/// <param name="bitDepth">Bit depth per component. 8, 10 or 12.</param>
		/// <param name="codedWidth">Coded picture width (macroblock / CTU / superblock aligned).</param>
		/// <param name="codedHeight">Coded picture height.</param>
		/// <param name="maxDpbSlots">Maximum decoded picture buffer slot count.</param>
		/// <param name="maxActiveReferences">Maximum number of reference frames active at once.</param>
		///
		/// <returns>True if a video decoder with the same parameters can be created.</returns>
		///
		public static bool IsVideoCodecValid(VideoCodec codec, byte chroma, byte bitDepth, ushort codedWidth, ushort codedHeight, byte maxDpbSlots, byte maxActiveReferences)
			=> bgfx.Native.is_video_codec_valid(codec, chroma, bitDepth, codedWidth, codedHeight, maxDpbSlots, maxActiveReferences);

		/// <summary>
		/// Validate frame buffer parameters.
		/// </summary>
		///
		/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
		///
		/// <returns>True if a frame buffer with the same parameters can be created.</returns>
		///
		public static bool IsFrameBufferValid(ReadOnlySpan<Attachment> attachment)
			=> bgfx.Native.is_frame_buffer_valid(attachment);

		/// <summary>
		/// Calculate amount of memory required for texture.
		/// </summary>
		///
		/// <param name="info">Resulting texture info structure. See: `TextureInfo`.</param>
		/// <param name="width">Width.</param>
		/// <param name="height">Height.</param>
		/// <param name="depth">Depth dimension of volume texture.</param>
		/// <param name="cubeMap">Indicates that texture contains cubemap.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		///
		public static void CalcTextureSize(out TextureInfo info, ushort width, ushort height, ushort depth, bool cubeMap, bool hasMips, ushort numLayers, TextureFormat format)
			=> bgfx.Native.calc_texture_size(out info, width, height, depth, cubeMap, hasMips, numLayers, format);

		/// <summary>
		/// Create texture from memory buffer.
		/// </summary>
		///
		/// <param name="mem">DDS, KTX or PVR texture binary data.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="skip">Skip top level mips when parsing texture.</param>
		/// <param name="info">When non-`NULL` is specified it returns parsed texture information.</param>
		///
		/// <returns>Texture handle.</returns>
		///
		/// <remarks>Never passes NULL for <c>info</c>. Use the overload without <c>info</c> to pass NULL.</remarks>
		///
		public static unsafe TextureHandle CreateTexture(Memory* mem, TextureFlags flags, SamplerFlags samplerFlags, byte skip, out TextureInfo info)
			=> bgfx.Native.create_texture(mem, (ulong)flags | (ulong)samplerFlags, skip, out info);

		/// <summary>
		/// Create texture from memory buffer.
		/// </summary>
		///
		/// <param name="mem">DDS, KTX or PVR texture binary data.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="skip">Skip top level mips when parsing texture.</param>
		/// <param name="info">When non-`NULL` is specified it returns parsed texture information.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Texture handle.</returns>
		///
		/// <remarks>Never passes NULL for <c>info</c>. Use the overload without <c>info</c> to pass NULL. Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe TextureHandle CreateTexture<T>(ReadOnlySpan<T> mem, TextureFlags flags, SamplerFlags samplerFlags, byte skip, out TextureInfo info) where T : unmanaged
			=> bgfx.Native.create_texture(bgfx.CopyOf(mem, nameof(mem)), (ulong)flags | (ulong)samplerFlags, skip, out info);

		/// <summary>
		/// Create texture from memory buffer.
		/// </summary>
		///
		/// <param name="mem">DDS, KTX or PVR texture binary data.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="skip">Skip top level mips when parsing texture.</param>
		///
		/// <returns>Texture handle.</returns>
		///
		/// <remarks>Passes NULL for <c>info</c>.</remarks>
		///
		public static unsafe TextureHandle CreateTexture(Memory* mem, TextureFlags flags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.None, byte skip = 0)
			=> bgfx.Native.create_texture(mem, (ulong)flags | (ulong)samplerFlags, skip);

		/// <summary>
		/// Create texture from memory buffer.
		/// </summary>
		///
		/// <param name="mem">DDS, KTX or PVR texture binary data.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="skip">Skip top level mips when parsing texture.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Texture handle.</returns>
		///
		/// <remarks>Passes NULL for <c>info</c>. Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe TextureHandle CreateTexture<T>(ReadOnlySpan<T> mem, TextureFlags flags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.None, byte skip = 0) where T : unmanaged
			=> bgfx.Native.create_texture(bgfx.CopyOf(mem, nameof(mem)), (ulong)flags | (ulong)samplerFlags, skip);

		/// <summary>
		/// Create 2D texture.
		/// </summary>
		///
		/// <param name="width">Width.</param>
		/// <param name="height">Height.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `numLayers` is more than 1, expected memory layout is texture and all mips together for each array element.</param>
		/// <param name="external">Native API pointer to texture.</param>
		///
		/// <returns>Texture handle.</returns>
		///
		public static unsafe TextureHandle CreateTexture2D(ushort width, ushort height, bool hasMips, ushort numLayers, TextureFormat format, TextureFlags flags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.None, Memory* mem = null, ulong external = 0)
			=> bgfx.Native.create_texture_2d(width, height, hasMips, numLayers, format, (ulong)flags | (ulong)samplerFlags, mem, external);

		/// <summary>
		/// Create 2D texture.
		/// </summary>
		///
		/// <param name="width">Width.</param>
		/// <param name="height">Height.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `numLayers` is more than 1, expected memory layout is texture and all mips together for each array element.</param>
		/// <param name="external">Native API pointer to texture.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Texture handle.</returns>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe TextureHandle CreateTexture2D<T>(ushort width, ushort height, bool hasMips, ushort numLayers, TextureFormat format, TextureFlags flags, SamplerFlags samplerFlags, ReadOnlySpan<T> mem, ulong external = 0) where T : unmanaged
			=> bgfx.Native.create_texture_2d(width, height, hasMips, numLayers, format, (ulong)flags | (ulong)samplerFlags, bgfx.CopyOf(mem, nameof(mem)), external);

		/// <summary>
		/// Create texture with size based on back-buffer ratio. Texture will maintain ratio
		/// if back buffer resolution changes.
		/// </summary>
		///
		/// <param name="ratio">Texture size in respect to back-buffer size. See: `BackbufferRatio::Enum`.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		///
		/// <returns>Texture handle.</returns>
		///
		public static TextureHandle CreateTexture2D(BackbufferRatio ratio, bool hasMips, ushort numLayers, TextureFormat format, TextureFlags flags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.None)
			=> bgfx.Native.create_texture_2d_scaled(ratio, hasMips, numLayers, format, (ulong)flags | (ulong)samplerFlags);

		/// <summary>
		/// Allocate transient 2D texture. It's valid until `bgfx::frame` is called, and freed by
		/// bgfx (never destroyed). Its content is undefined: the frame's first use must write all
		/// of it (clear, blit, compute write).
		/// </summary>
		///
		/// <param name="width">Width.</param>
		/// <param name="height">Height.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
		///
		/// <returns>Texture handle, or invalid handle when no texture handle is available.</returns>
		///
		public static TextureHandle AllocTransientTexture2D(ushort width, ushort height, bool hasMips, ushort numLayers, TextureFormat format, TextureFlags flags, SamplerFlags samplerFlags)
			=> bgfx.Native.alloc_transient_texture_2d(width, height, hasMips, numLayers, format, (ulong)flags | (ulong)samplerFlags);

		/// <summary>
		/// Create 3D texture.
		/// </summary>
		///
		/// <param name="width">Width.</param>
		/// <param name="height">Height.</param>
		/// <param name="depth">Depth.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `_numLayers` is more than 1, expected memory layout is texture and all mips together for each array element.</param>
		/// <param name="external">Native API pointer to texture.</param>
		///
		/// <returns>Texture handle.</returns>
		///
		public static unsafe TextureHandle CreateTexture3D(ushort width, ushort height, ushort depth, bool hasMips, TextureFormat format, TextureFlags flags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.None, Memory* mem = null, ulong external = 0)
			=> bgfx.Native.create_texture_3d(width, height, depth, hasMips, format, (ulong)flags | (ulong)samplerFlags, mem, external);

		/// <summary>
		/// Create 3D texture.
		/// </summary>
		///
		/// <param name="width">Width.</param>
		/// <param name="height">Height.</param>
		/// <param name="depth">Depth.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `_numLayers` is more than 1, expected memory layout is texture and all mips together for each array element.</param>
		/// <param name="external">Native API pointer to texture.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Texture handle.</returns>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe TextureHandle CreateTexture3D<T>(ushort width, ushort height, ushort depth, bool hasMips, TextureFormat format, TextureFlags flags, SamplerFlags samplerFlags, ReadOnlySpan<T> mem, ulong external = 0) where T : unmanaged
			=> bgfx.Native.create_texture_3d(width, height, depth, hasMips, format, (ulong)flags | (ulong)samplerFlags, bgfx.CopyOf(mem, nameof(mem)), external);

		/// <summary>
		/// Allocate transient 3D texture. It's valid until `bgfx::frame` is called, and freed by
		/// bgfx (never destroyed). Its content is undefined: the frame's first use must write all
		/// of it (clear, blit, compute write).
		/// </summary>
		///
		/// <param name="width">Width.</param>
		/// <param name="height">Height.</param>
		/// <param name="depth">Depth.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
		///
		/// <returns>Texture handle, or invalid handle when no texture handle is available.</returns>
		///
		public static TextureHandle AllocTransientTexture3D(ushort width, ushort height, ushort depth, bool hasMips, TextureFormat format, TextureFlags flags, SamplerFlags samplerFlags)
			=> bgfx.Native.alloc_transient_texture_3d(width, height, depth, hasMips, format, (ulong)flags | (ulong)samplerFlags);

		/// <summary>
		/// Create Cube texture.
		/// </summary>
		///
		/// <param name="size">Cube side size.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `numLayers` is more than</param>
		/// <param name="external">Native API pointer to texture.</param>
		///
		/// <returns>Texture handle.</returns>
		///
		public static unsafe TextureHandle CreateTextureCube(ushort size, bool hasMips, ushort numLayers, TextureFormat format, TextureFlags flags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.None, Memory* mem = null, ulong external = 0)
			=> bgfx.Native.create_texture_cube(size, hasMips, numLayers, format, (ulong)flags | (ulong)samplerFlags, mem, external);

		/// <summary>
		/// Create Cube texture.
		/// </summary>
		///
		/// <param name="size">Cube side size.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `numLayers` is more than</param>
		/// <param name="external">Native API pointer to texture.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <returns>Texture handle.</returns>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe TextureHandle CreateTextureCube<T>(ushort size, bool hasMips, ushort numLayers, TextureFormat format, TextureFlags flags, SamplerFlags samplerFlags, ReadOnlySpan<T> mem, ulong external = 0) where T : unmanaged
			=> bgfx.Native.create_texture_cube(size, hasMips, numLayers, format, (ulong)flags | (ulong)samplerFlags, bgfx.CopyOf(mem, nameof(mem)), external);

		/// <summary>
		/// Allocate transient cube texture. It's valid until `bgfx::frame` is called, and freed by
		/// bgfx (never destroyed). Its content is undefined: the frame's first use must write all
		/// of it (clear, blit, compute write).
		/// </summary>
		///
		/// <param name="size">Cube side size.</param>
		/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
		/// <param name="numLayers">Number of layers in texture array.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
		///
		/// <returns>Texture handle, or invalid handle when no texture handle is available.</returns>
		///
		public static TextureHandle AllocTransientTextureCube(ushort size, bool hasMips, ushort numLayers, TextureFormat format, TextureFlags flags, SamplerFlags samplerFlags)
			=> bgfx.Native.alloc_transient_texture_cube(size, hasMips, numLayers, format, (ulong)flags | (ulong)samplerFlags);

		/// <summary>
		/// Update 2D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture2D` for more info.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		public static unsafe void UpdateTexture2D(TextureHandle handle, ushort layer, byte mip, ushort x, ushort y, ushort width, ushort height, Memory* mem, ushort pitch = ushort.MaxValue)
			=> bgfx.Native.update_texture_2d(handle, layer, mip, x, y, width, height, mem, pitch);

		/// <summary>
		/// Update 2D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture2D` for more info.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe void UpdateTexture2D<T>(TextureHandle handle, ushort layer, byte mip, ushort x, ushort y, ushort width, ushort height, ReadOnlySpan<T> mem, ushort pitch = ushort.MaxValue) where T : unmanaged
			=> bgfx.Native.update_texture_2d(handle, layer, mip, x, y, width, height, bgfx.CopyOf(mem, nameof(mem)), pitch);

		/// <summary>
		/// Update 3D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture3D` for more info.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="z">Z offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="depth">Depth of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		///
		public static unsafe void UpdateTexture3D(TextureHandle handle, byte mip, ushort x, ushort y, ushort z, ushort width, ushort height, ushort depth, Memory* mem)
			=> bgfx.Native.update_texture_3d(handle, mip, x, y, z, width, height, depth, mem);

		/// <summary>
		/// Update 3D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture3D` for more info.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="z">Z offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="depth">Depth of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe void UpdateTexture3D<T>(TextureHandle handle, byte mip, ushort x, ushort y, ushort z, ushort width, ushort height, ushort depth, ReadOnlySpan<T> mem) where T : unmanaged
			=> bgfx.Native.update_texture_3d(handle, mip, x, y, z, width, height, depth, bgfx.CopyOf(mem, nameof(mem)));

		/// <summary>
		/// Update Cube texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTextureCube` for more info.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="side">Cubemap side `BGFX_CUBE_MAP_&lt;POSITIVE or NEGATIVE&gt;_&lt;X, Y or Z&gt;`,   where 0 is +X, 1 is -X, 2 is +Y, 3 is -Y, 4 is +Z, and 5 is -Z.                  +----------+                  |-z       2|                  | ^  +y    |                  | |        |    Unfolded cube:                  | +----&gt;+x |       +----------+----------+----------+----------+       |+y       1|+y       4|+y       0|+y       5|       | ^  -x    | ^  +z    | ^  +x    | ^  -z    |       | |        | |        | |        | |        |       | +----&gt;+z | +----&gt;+x | +----&gt;-z | +----&gt;-x |       +----------+----------+----------+----------+                  |+z       3|                  | ^  -y    |                  | |        |                  | +----&gt;+x |                  +----------+</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		public static unsafe void UpdateTextureCube(TextureHandle handle, ushort layer, CubeMap side, byte mip, ushort x, ushort y, ushort width, ushort height, Memory* mem, ushort pitch = ushort.MaxValue)
			=> bgfx.Native.update_texture_cube(handle, layer, (byte)side, mip, x, y, width, height, mem, pitch);

		/// <summary>
		/// Update Cube texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTextureCube` for more info.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="side">Cubemap side `BGFX_CUBE_MAP_&lt;POSITIVE or NEGATIVE&gt;_&lt;X, Y or Z&gt;`,   where 0 is +X, 1 is -X, 2 is +Y, 3 is -Y, 4 is +Z, and 5 is -Z.                  +----------+                  |-z       2|                  | ^  +y    |                  | |        |    Unfolded cube:                  | +----&gt;+x |       +----------+----------+----------+----------+       |+y       1|+y       4|+y       0|+y       5|       | ^  -x    | ^  +z    | ^  +x    | ^  -z    |       | |        | |        | |        | |        |       | +----&gt;+z | +----&gt;+x | +----&gt;-z | +----&gt;-x |       +----------+----------+----------+----------+                  |+z       3|                  | ^  -y    |                  | |        |                  | +----&gt;+x |                  +----------+</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public static unsafe void UpdateTextureCube<T>(TextureHandle handle, ushort layer, CubeMap side, byte mip, ushort x, ushort y, ushort width, ushort height, ReadOnlySpan<T> mem, ushort pitch = ushort.MaxValue) where T : unmanaged
			=> bgfx.Native.update_texture_cube(handle, layer, (byte)side, mip, x, y, width, height, bgfx.CopyOf(mem, nameof(mem)), pitch);

		/// <summary>
		/// Clear a texture subresource range to zero.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="mip">First mip level.</param>
		/// <param name="numMips">Number of mip levels.</param>
		/// <param name="layer">First array layer (or 3D depth slice base).</param>
		/// <param name="numLayers">Number of layers.</param>
		///
		public static void Clear(TextureHandle handle, byte mip = 0, byte numMips = byte.MaxValue, ushort layer = 0, ushort numLayers = ushort.MaxValue)
			=> bgfx.Native.clear_texture(handle, mip, numMips, layer, numLayers);

		/// <summary>
		/// Read back texture content.
		///
		/// @remarks
		///   Read back is asynchronous, and the result is available at the returned frame.
		///   `TextureRegion::z` selects cube face, 3D slice, or array layer. The region must
		///   cover the whole mip.
		///
		///   Read back is not intended to be used in the main render loop, since it stalls
		///   the GPU.
		///
		/// @attention Texture must be created with `BGFX_TEXTURE_READ_BACK` flag.
		///            It's a texture for CPU readback, and can't be a GPU resource
		///            at the same time. See `examples/30-picking`.
		///
		/// </summary>
		///
		/// <param name="src">Source texture region.</param>
		/// <param name="data">Destination buffer.</param>
		///
		/// <returns>Frame number when the result will be available. See: `bgfx::frame`. If the device is lost before then, `bgfx::CallbackI::fatal` reports `Fatal::DeviceLost` in that frame, and `data` is left untouched.</returns>
		///
		public static unsafe uint Read(in TextureRegion src, void* data)
			=> bgfx.Native.read_texture(in src, data);

		/// <summary>
		/// Set texture debug name.
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="name">Texture name.</param>
		///
		public static void SetName(TextureHandle handle, string name)
			=> bgfx.Native.set_texture_name(handle, name, int.MaxValue);

		/// <summary>
		/// Returns texture direct access pointer.
		///
		/// @attention Availability depends on: `BGFX_CAPS_TEXTURE_DIRECT_ACCESS`. This feature
		///   is available on GPUs that have unified memory architecture (UMA) support.
		///
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		///
		/// <returns>Pointer to texture memory. If returned pointer is `NULL` direct access is not available for this texture. If pointer is `UINTPTR_MAX` sentinel value it means texture is pending creation. Pointer returned can be cached and it will be valid until texture is destroyed.</returns>
		///
		public static unsafe void* GetDirectAccessPtr(TextureHandle handle)
			=> bgfx.Native.get_direct_access_ptr(handle);

		/// <summary>
		/// Destroy texture.
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		///
		public static void Destroy(TextureHandle handle)
			=> bgfx.Native.destroy_texture(handle);

		/// <summary>
		/// Create frame buffer (simple).
		/// </summary>
		///
		/// <param name="width">Texture width.</param>
		/// <param name="height">Texture height.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="textureFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		///
		/// <returns>Frame buffer handle.</returns>
		///
		public static FrameBufferHandle CreateFrameBuffer(ushort width, ushort height, TextureFormat format, TextureFlags textureFlags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.UClamp | SamplerFlags.VClamp)
			=> bgfx.Native.create_frame_buffer(width, height, format, (ulong)textureFlags | (ulong)samplerFlags);

		/// <summary>
		/// Create frame buffer with size based on back-buffer ratio. Frame buffer will maintain ratio
		/// if back buffer resolution changes.
		/// </summary>
		///
		/// <param name="ratio">Frame buffer size in respect to back-buffer size. See: `BackbufferRatio::Enum`.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="textureFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		/// <param name="samplerFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
		///
		/// <returns>Frame buffer handle.</returns>
		///
		public static FrameBufferHandle CreateFrameBuffer(BackbufferRatio ratio, TextureFormat format, TextureFlags textureFlags = TextureFlags.None, SamplerFlags samplerFlags = SamplerFlags.UClamp | SamplerFlags.VClamp)
			=> bgfx.Native.create_frame_buffer_scaled(ratio, format, (ulong)textureFlags | (ulong)samplerFlags);

		/// <summary>
		/// Create MRT frame buffer from texture handles (simple).
		/// </summary>
		///
		/// <param name="handles">Texture attachments.</param>
		/// <param name="destroyTexture">If true, textures will be destroyed when frame buffer is destroyed.</param>
		///
		/// <returns>Frame buffer handle.</returns>
		///
		public static FrameBufferHandle CreateFrameBuffer(ReadOnlySpan<TextureHandle> handles, bool destroyTexture = false)
			=> bgfx.Native.create_frame_buffer_from_handles(handles, destroyTexture);

		/// <summary>
		/// Create MRT frame buffer from texture handles with specific layer and
		/// mip level.
		/// </summary>
		///
		/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
		/// <param name="destroyTexture">If true, textures will be destroyed when frame buffer is destroyed.</param>
		///
		/// <returns>Frame buffer handle.</returns>
		///
		public static FrameBufferHandle CreateFrameBuffer(ReadOnlySpan<Attachment> attachment, bool destroyTexture = false)
			=> bgfx.Native.create_frame_buffer_from_attachment(attachment, destroyTexture);

		/// <summary>
		/// Allocate transient MRT frame buffer from texture handles (simple). It's valid until
		/// `bgfx::frame` is called, and freed by bgfx (never destroyed). Attachments can be
		/// transient textures (`bgfx::allocTransientTexture2D`) allocated this frame, or textures;
		/// textures are never destroyed with it.
		/// </summary>
		///
		/// <param name="handles">Texture attachments.</param>
		///
		/// <returns>Frame buffer handle, or invalid handle when no frame buffer handle is available.</returns>
		///
		public static FrameBufferHandle AllocTransientFrameBuffer(ReadOnlySpan<TextureHandle> handles)
			=> bgfx.Native.alloc_transient_frame_buffer_from_handles(handles);

		/// <summary>
		/// Allocate transient MRT frame buffer from texture handles with specific layer and mip
		/// level. It's valid until `bgfx::frame` is called, and freed by bgfx (never destroyed).
		/// Attachments can be transient textures (`bgfx::allocTransientTexture2D`) allocated this
		/// frame, or textures; textures are never destroyed with it.
		/// </summary>
		///
		/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
		///
		/// <returns>Frame buffer handle, or invalid handle when no frame buffer handle is available.</returns>
		///
		public static FrameBufferHandle AllocTransientFrameBuffer(ReadOnlySpan<Attachment> attachment)
			=> bgfx.Native.alloc_transient_frame_buffer_from_attachment(attachment);

		/// <summary>
		/// Create a frame buffer for a window, from a full swap chain description.
		///
		/// @remarks
		///   Frame buffer cannot be used for sampling.
		///
		/// @attention Availability depends on: `BGFX_CAPS_SWAP_CHAIN`.
		///
		/// </summary>
		///
		/// <param name="desc">Swap chain description. See: `bgfx::SwapChain`.</param>
		///
		/// <returns>Frame buffer handle.</returns>
		///
		public static FrameBufferHandle CreateFrameBuffer(in SwapChain desc)
			=> bgfx.Native.create_frame_buffer_from_swap_chain(in desc);

		/// <summary>
		/// Change a swap chain's size, format or per-surface flags, in place.
		///
		/// The frame buffer handle stays valid, so nothing that refers to it has to be
		/// rebuilt. Pass `BGFX_INVALID_HANDLE` to address the window bgfx was
		/// initialized with.
		///
		/// @attention Availability depends on: `BGFX_CAPS_SWAP_CHAIN`.
		///
		/// </summary>
		///
		/// <param name="handle">Window frame buffer handle. The window bgfx was initialized with is not addressed here; it is `bgfx::reset`'s swap chain.</param>
		/// <param name="desc">Swap chain description. See: `bgfx::SwapChain`.</param>
		///
		public static void UpdateSwapChain(FrameBufferHandle handle, in SwapChain desc)
			=> bgfx.Native.update_swap_chain(handle, in desc);

		/// <summary>
		/// Set frame buffer debug name.
		/// </summary>
		///
		/// <param name="handle">Frame buffer handle.</param>
		/// <param name="name">Frame buffer name.</param>
		///
		public static void SetName(FrameBufferHandle handle, string name)
			=> bgfx.Native.set_frame_buffer_name(handle, name, int.MaxValue);

		/// <summary>
		/// Obtain texture handle of frame buffer attachment.
		/// </summary>
		///
		/// <param name="handle">Frame buffer handle.</param>
		///
		public static TextureHandle GetTexture(FrameBufferHandle handle, byte attachment = 0)
			=> bgfx.Native.get_texture(handle, attachment);

		/// <summary>
		/// Destroy frame buffer.
		/// </summary>
		///
		/// <param name="handle">Frame buffer handle.</param>
		///
		public static void Destroy(FrameBufferHandle handle)
			=> bgfx.Native.destroy_frame_buffer(handle);

		/// <summary>
		/// Create shader uniform parameter.
		///
		/// @remarks
		///   1. Uniform names are unique. It's valid to call `bgfx::createUniform`
		///      multiple times with the same uniform name. The library will always
		///      return the same handle, but the handle reference count will be
		///      incremented. This means that the same number of `bgfx::destroyUniform`
		///      must be called to properly destroy the uniform.
		///
		///   2. Predefined uniforms (declared in `bgfx_shader.sh`):
		///      - `u_viewRect vec4(x, y, width, height)` - view rectangle for current
		///        view, in pixels.
		///      - `u_viewTexel vec4(1.0/width, 1.0/height, undef, undef)` - inverse
		///        width and height
		///      - `u_view mat4` - view matrix
		///      - `u_invView mat4` - inverted view matrix
		///      - `u_proj mat4` - projection matrix
		///      - `u_invProj mat4` - inverted projection matrix
		///      - `u_viewProj mat4` - concatenated view projection matrix
		///      - `u_invViewProj mat4` - concatenated inverted view projection matrix
		///      - `u_model mat4[BGFX_CONFIG_MAX_BONES]` - array of model matrices.
		///      - `u_modelView mat4` - concatenated model view matrix, only first
		///        model matrix from array is used.
		///      - `u_invModelView mat4` - inverted concatenated model view matrix.
		///      - `u_modelViewProj mat4` - concatenated model view projection matrix.
		///      - `u_alphaRef float` - alpha reference value for alpha test.
		///
		/// </summary>
		///
		/// <param name="name">Uniform name in shader.</param>
		/// <param name="type">Type of uniform (See: `bgfx::UniformType`).</param>
		/// <param name="num">Number of elements in array.</param>
		///
		/// <returns>Handle to uniform object.</returns>
		///
		public static UniformHandle CreateUniform(string name, UniformType type, ushort num = 1)
			=> bgfx.Native.create_uniform(name, type, num);

		/// <summary>
		/// Create shader uniform parameter.
		///
		/// @remarks
		///   1. Uniform names are unique. It's valid to call `bgfx::createUniform`
		///      multiple times with the same uniform name. The library will always
		///      return the same handle, but the handle reference count will be
		///      incremented. This means that the same number of `bgfx::destroyUniform`
		///      must be called to properly destroy the uniform.
		///
		///   2. Predefined uniforms (declared in `bgfx_shader.sh`):
		///      - `u_viewRect vec4(x, y, width, height)` - view rectangle for current
		///        view, in pixels.
		///      - `u_viewTexel vec4(1.0/width, 1.0/height, undef, undef)` - inverse
		///        width and height
		///      - `u_view mat4` - view matrix
		///      - `u_invView mat4` - inverted view matrix
		///      - `u_proj mat4` - projection matrix
		///      - `u_invProj mat4` - inverted projection matrix
		///      - `u_viewProj mat4` - concatenated view projection matrix
		///      - `u_invViewProj mat4` - concatenated inverted view projection matrix
		///      - `u_model mat4[BGFX_CONFIG_MAX_BONES]` - array of model matrices.
		///      - `u_modelView mat4` - concatenated model view matrix, only first
		///        model matrix from array is used.
		///      - `u_invModelView mat4` - inverted concatenated model view matrix.
		///      - `u_modelViewProj mat4` - concatenated model view projection matrix.
		///      - `u_alphaRef float` - alpha reference value for alpha test.
		///
		/// </summary>
		///
		/// <param name="name">Uniform name in shader.</param>
		/// <param name="freq">Uniform change frequency (See: `bgfx::UniformFreq`).</param>
		/// <param name="type">Type of uniform (See: `bgfx::UniformType`).</param>
		/// <param name="num">Number of elements in array.</param>
		///
		/// <returns>Handle to uniform object.</returns>
		///
		public static UniformHandle CreateUniform(string name, UniformFreq freq, UniformType type, ushort num = 1)
			=> bgfx.Native.create_uniform_with_freq(name, freq, type, num);

		/// <summary>
		/// Retrieve uniform info.
		/// </summary>
		///
		/// <param name="handle">Handle to uniform object.</param>
		/// <param name="info">Uniform info.</param>
		///
		public static void GetUniformInfo(UniformHandle handle, out UniformInfo info)
			=> bgfx.Native.get_uniform_info(handle, out info);

		/// <summary>
		/// Destroy shader uniform parameter.
		/// </summary>
		///
		/// <param name="handle">Handle to uniform object.</param>
		///
		public static void Destroy(UniformHandle handle)
			=> bgfx.Native.destroy_uniform(handle);

		/// <summary>
		/// Create occlusion query. Occlusion queries allow the GPU to determine
		/// if any pixels passed the depth test.
		/// </summary>
		///
		/// <returns>Handle to occlusion query object.</returns>
		///
		public static OcclusionQueryHandle CreateOcclusionQuery()
			=> bgfx.Native.create_occlusion_query();

		/// <summary>
		/// Retrieve occlusion query result from previous frame.
		/// </summary>
		///
		/// <param name="handle">Handle to occlusion query object.</param>
		/// <param name="result">Number of pixels that passed test. This argument can be `NULL` if result of occlusion query is not needed.</param>
		///
		/// <returns>Occlusion query result.</returns>
		///
		/// <remarks>Never passes NULL for <c>result</c>. Use the overload without <c>result</c> to pass NULL.</remarks>
		///
		public static OcclusionQueryResult GetResult(OcclusionQueryHandle handle, out int result)
			=> bgfx.Native.get_result(handle, out result);

		/// <summary>
		/// Retrieve occlusion query result from previous frame.
		/// </summary>
		///
		/// <param name="handle">Handle to occlusion query object.</param>
		///
		/// <returns>Occlusion query result.</returns>
		///
		/// <remarks>Passes NULL for <c>result</c>.</remarks>
		///
		public static OcclusionQueryResult GetResult(OcclusionQueryHandle handle)
			=> bgfx.Native.get_result(handle);

		/// <summary>
		/// Destroy occlusion query.
		/// </summary>
		///
		/// <param name="handle">Handle to occlusion query object.</param>
		///
		public static void Destroy(OcclusionQueryHandle handle)
			=> bgfx.Native.destroy_occlusion_query(handle);

		/// <summary>
		/// Set palette color value.
		/// </summary>
		///
		/// <param name="index">Index into palette.</param>
		/// <param name="rgba">RGBA floating point values.</param>
		///
		public static void SetPaletteColor(byte index, ReadOnlySpan<float> rgba)
			=> bgfx.Native.set_palette_color(index, rgba);

		/// <summary>
		/// Set palette color value.
		/// </summary>
		///
		/// <param name="index">Index into palette.</param>
		/// <param name="r">Red value (RGBA floating point values)</param>
		/// <param name="g">Green value (RGBA floating point values)</param>
		/// <param name="b">Blue value (RGBA floating point values)</param>
		/// <param name="a">Alpha value (RGBA floating point values)</param>
		///
		public static void SetPaletteColor(byte index, float r, float g, float b, float a)
			=> bgfx.Native.set_palette_color_rgba32f(index, r, g, b, a);

		/// <summary>
		/// Set palette color value.
		/// </summary>
		///
		/// <param name="index">Index into palette.</param>
		/// <param name="rgba">Packed 32-bit RGBA value.</param>
		///
		public static void SetPaletteColor(byte index, uint rgba)
			=> bgfx.Native.set_palette_color_rgba8(index, rgba);

		/// <summary>
		/// Set view name.
		///
		/// @remarks
		///   This is debug only feature.
		///
		///   In graphics debugger view name will appear as:
		///
		///       "nnnnc &lt;view name&gt;"
		///        ^   ^ ^
		///        |   +--- compute (C)
		///        +------- view id
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="name">View name.</param>
		///
		public static void SetViewName(ushort id, string name)
			=> bgfx.Native.set_view_name(id, name, int.MaxValue);

		/// <summary>
		/// Set view rectangle. Draw primitive outside view will be clipped.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="x">Position x from the left corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="y">Position y from the top corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="width">Width of view port region.</param>
		/// <param name="height">Height of view port region.</param>
		/// <param name="minDepth">Viewport minimum depth (maps clip-space z=0).</param>
		/// <param name="maxDepth">Viewport maximum depth (maps clip-space z=1).</param>
		///
		public static void SetViewRect(ushort id, short x, short y, ushort width, ushort height, float minDepth = 0.0f, float maxDepth = 1.0f)
			=> bgfx.Native.set_view_rect(id, x, y, width, height, minDepth, maxDepth);

		/// <summary>
		/// Set view rectangle. Draw primitive outside view will be clipped.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="x">Position x from the left corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="y">Position y from the top corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="ratio">Width and height will be set in respect to back-buffer size. See: `BackbufferRatio::Enum`.</param>
		///
		public static void SetViewRect(ushort id, short x, short y, BackbufferRatio ratio)
			=> bgfx.Native.set_view_rect_ratio(id, x, y, ratio);

		/// <summary>
		/// Set view scissor. Draw primitive outside view will be clipped. When
		/// x, y, width and height are set to 0, scissor will be disabled.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="x">Position x from the left corner of the window.</param>
		/// <param name="y">Position y from the top corner of the window.</param>
		/// <param name="width">Width of view scissor region.</param>
		/// <param name="height">Height of view scissor region.</param>
		///
		public static void SetViewScissor(ushort id, ushort x = 0, ushort y = 0, ushort width = 0, ushort height = 0)
			=> bgfx.Native.set_view_scissor(id, x, y, width, height);

		/// <summary>
		/// Set view depth bias. Applies to all draws in the view unless overridden per-draw
		/// with `bgfx::setDepthControl`.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="constant">Constant depth bias.</param>
		/// <param name="slopeScale">Slope-scaled depth bias.</param>
		/// <param name="clamp">Depth bias clamp.</param>
		///
		public static void SetViewDepthBias(ushort id, int constant = 0, float slopeScale = 0.0f, float clamp = 0.0f)
			=> bgfx.Native.set_view_depth_bias(id, constant, slopeScale, clamp);

		/// <summary>
		/// Set view multisample coverage mask. Combined with the per-draw mask set by
		/// `bgfx::setSampleMask`, so a draw can narrow the view's mask but not widen it.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="mask">Sample coverage mask.</param>
		///
		public static void SetViewSampleMask(ushort id, uint mask = uint.MaxValue)
			=> bgfx.Native.set_view_sample_mask(id, mask);

		/// <summary>
		/// Set view clear flags.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="flags">Clear flags. Use `BGFX_CLEAR_NONE` to remove any clear operation. See: `BGFX_CLEAR_*`.</param>
		/// <param name="rgba">Color clear value.</param>
		/// <param name="depth">Depth clear value.</param>
		/// <param name="stencil">Stencil clear value.</param>
		///
		public static void SetViewClear(ushort id, ClearFlags flags, uint rgba = 0x000000ff, float depth = 1.0f, byte stencil = 0)
			=> bgfx.Native.set_view_clear(id, (ushort)flags, rgba, depth, stencil);

		/// <summary>
		/// Set view clear flags with different clear color for each
		/// frame buffer texture. `bgfx::setPaletteColor` must be used to set up a
		/// clear color palette. Frame buffer attachment with palette index set to
		/// `UINT8_MAX` is not cleared.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="flags">Clear flags. Use `BGFX_CLEAR_NONE` to remove any clear operation. See: `BGFX_CLEAR_*`.</param>
		/// <param name="depth">Depth clear value.</param>
		/// <param name="stencil">Stencil clear value.</param>
		/// <param name="c0">Palette index for frame buffer attachment 0.</param>
		/// <param name="c1">Palette index for frame buffer attachment 1.</param>
		/// <param name="c2">Palette index for frame buffer attachment 2.</param>
		/// <param name="c3">Palette index for frame buffer attachment 3.</param>
		/// <param name="c4">Palette index for frame buffer attachment 4.</param>
		/// <param name="c5">Palette index for frame buffer attachment 5.</param>
		/// <param name="c6">Palette index for frame buffer attachment 6.</param>
		/// <param name="c7">Palette index for frame buffer attachment 7.</param>
		///
		public static void SetViewClear(ushort id, ClearFlags flags, float depth, byte stencil, byte c0 = byte.MaxValue, byte c1 = byte.MaxValue, byte c2 = byte.MaxValue, byte c3 = byte.MaxValue, byte c4 = byte.MaxValue, byte c5 = byte.MaxValue, byte c6 = byte.MaxValue, byte c7 = byte.MaxValue)
			=> bgfx.Native.set_view_clear_mrt(id, (ushort)flags, depth, stencil, c0, c1, c2, c3, c4, c5, c6, c7);

		/// <summary>
		/// Set view sorting mode.
		///
		/// @remarks
		///   View mode must be set prior calling `bgfx::submit` for the view.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="mode">View sort mode. See `ViewMode::Enum`.</param>
		///
		public static void SetViewMode(ushort id, ViewMode mode = ViewMode.Default)
			=> bgfx.Native.set_view_mode(id, mode);

		/// <summary>
		/// Set view frame buffer.
		///
		/// @remarks
		///   Not persistent after `bgfx::reset` call.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="handle">Frame buffer handle. Passing `BGFX_INVALID_HANDLE` as frame buffer handle will draw primitives from this view into default back buffer.</param>
		///
		public static void SetViewFrameBuffer(ushort id, FrameBufferHandle handle)
			=> bgfx.Native.set_view_frame_buffer(id, handle);

		/// <summary>
		/// Set view's view matrix and projection matrix,
		/// all draw primitives in this view will use these two matrices.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="view">View matrix.</param>
		/// <param name="proj">Projection matrix.</param>
		///
		public static unsafe void SetViewTransform(ushort id, void* view, void* proj)
			=> bgfx.Native.set_view_transform(id, view, proj);

		/// <summary>
		/// Post submit view reordering. A view in `order` that currently renders
		/// outside the remapped range swaps places with the view it displaces, so the
		/// order stays a permutation of all view ids.
		/// </summary>
		///
		/// <param name="id">First view id.</param>
		/// <param name="order">View remap id table. Passing `NULL` will reset view ids to default state.</param>
		///
		/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>order</c> to pass NULL.</remarks>
		///
		public static void SetViewOrder(ushort id, ReadOnlySpan<ushort> order)
			=> bgfx.Native.set_view_order(id, order);

		/// <summary>
		/// Post submit view reordering. A view in `order` that currently renders
		/// outside the remapped range swaps places with the view it displaces, so the
		/// order stays a permutation of all view ids.
		/// </summary>
		///
		/// <param name="id">First view id.</param>
		/// <param name="num">Number of views to remap.</param>
		///
		/// <remarks>Passes NULL for <c>order</c>.</remarks>
		///
		public static void SetViewOrder(ushort id = 0, ushort num = ushort.MaxValue)
			=> bgfx.Native.set_view_order(id, num);

		/// <summary>
		/// Set view shading rate.
		///
		/// @attention Availability depends on: `BGFX_CAPS_VARIABLE_RATE_SHADING`.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="shadingRate">Shading rate.</param>
		///
		public static void SetViewShadingRate(ushort id, ShadingRate shadingRate = ShadingRate.Rate1x1)
			=> bgfx.Native.set_view_shading_rate(id, shadingRate);

		/// <summary>
		/// Reset all view settings to default, including the view name.
		/// </summary>
		///
		/// <param name="id">id View id.</param>
		///
		public static void ResetView(ushort id)
			=> bgfx.Native.reset_view(id);

		/// <summary>
		/// Begin submitting draw calls from thread. Obtains an encoder that can be
		/// used to submit draw calls, compute dispatches, and state changes.
		///
		/// In multithreaded mode (`BGFX_CONFIG_MULTITHREADED=1`), multiple threads
		/// can each obtain their own encoder and submit draw calls in parallel.
		/// Each encoder writes into its own uniform buffer, so there is no
		/// contention between threads. The maximum number of simultaneous encoders
		/// is configured via `Limits.maxEncoders` in `bgfx::Init` (default: 8).
		///
		/// When called from the API thread (the thread that called `bgfx::init`)
		/// with `forceNewEncoder` set to `false`, the default internal encoder
		/// (encoder 0) is returned. This is the same encoder used by the legacy
		/// non-encoder API (`bgfx::setState`, `bgfx::submit`, etc.). When called
		/// from a worker thread (or with `forceNewEncoder` set to `true`), a new
		/// encoder is allocated from the encoder pool.
		///
		/// @remarks
		///   The returned `Encoder` pointer is valid until `bgfx::end` is called
		///   with it. All encoders must be ended before `bgfx::frame` is called.
		///   If `bgfx::frame` is called while encoders are still active, it will
		///   wait for them to finish. Returns `NULL` if no encoder slots are
		///   available (all `maxEncoders` slots are in use).
		///   See also: `bgfx::end`, `bgfx::frame`.
		///
		/// </summary>
		///
		/// <param name="forceNewEncoder">Force allocation of a new encoder from the pool, even when called from the API thread.</param>
		///
		/// <returns>Encoder.</returns>
		///
		public static Encoder Begin(bool forceNewEncoder = false)
			=> bgfx.Native.encoder_begin(forceNewEncoder);

		/// <summary>
		/// End submitting draw calls from thread. Returns the encoder obtained from
		/// `bgfx::begin` back to the encoder pool.
		///
		/// After this call the `Encoder` pointer is no longer valid and must not
		/// be used. The encoder's recorded draw calls and state changes are finalized
		/// and will be included in the next frame when `bgfx::frame` is called.
		///
		/// @remarks
		///   Must be called from the same thread that called `bgfx::begin` for
		///   this encoder. All encoders must be ended before `bgfx::frame` is
		///   called. The default encoder (encoder 0, used by the legacy API) is
		///   managed internally and does not need to be passed to `bgfx::end`;
		///   passing it is harmless but has no effect.
		///   See also: `bgfx::begin`, `bgfx::frame`.
		///
		/// </summary>
		///
		/// <param name="encoder">Encoder.</param>
		///
		public static void End(Encoder encoder)
			=> bgfx.Native.encoder_end(encoder);

		/// <summary>
		/// Set shader uniform parameter for view.
		///
		/// @attention Uniform must be created with `bgfx::UniformFreq::View` argument.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="handle">Uniform.</param>
		/// <param name="value">Pointer to uniform data.</param>
		/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
		///
		public static unsafe void SetViewUniform(ushort id, UniformHandle handle, void* value, ushort num = 1)
			=> bgfx.Native.set_view_uniform(id, handle, value, num);

		/// <summary>
		/// Set shader uniform parameter for frame.
		///
		/// @attention Uniform must be created with `bgfx::UniformFreq::Frame` argument.
		///
		/// </summary>
		///
		/// <param name="handle">Uniform.</param>
		/// <param name="value">Pointer to uniform data.</param>
		/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
		///
		public static unsafe void SetFrameUniform(UniformHandle handle, void* value, ushort num = 1)
			=> bgfx.Native.set_frame_uniform(handle, value, num);

		/// <summary>
		/// Request screen shot of window back buffer.
		///
		/// @remarks
		///   `bgfx::CallbackI::screenShot` must be implemented.
		/// @attention Frame buffer handle must be created with OS' target native window handle.
		///
		/// </summary>
		///
		/// <param name="handle">Frame buffer handle. If handle is `BGFX_INVALID_HANDLE` request will be made for main window back buffer.</param>
		/// <param name="filePath">Will be passed to `bgfx::CallbackI::screenShot` callback. If the device is lost before the screenshot is taken, `bgfx::CallbackI::fatal` reports `Fatal::DeviceLost` in that frame and `screenShot` is not called for this request.</param>
		///
		public static void RequestScreenShot(FrameBufferHandle handle, string filePath)
			=> bgfx.Native.request_screen_shot(handle, filePath);

		/// <summary>
		/// Render frame. Executes the actual GPU rendering work for one frame.
		///
		/// In the default **multithreaded** configuration, `bgfx::renderFrame` runs
		/// on the **render thread** while `bgfx::frame` runs on the **API thread**.
		/// Their interaction is as follows:
		///
		///   1. The render thread calls `bgfx::renderFrame`, which blocks waiting
		///      for the API thread to signal that a new frame is ready.
		///   2. On the API thread, `bgfx::frame` finishes building the frame,
		///      swaps internal submit/render buffers, and signals the render thread.
		///   3. `bgfx::renderFrame` wakes up, executes pre-render commands,
		///      submits GPU draw calls, executes post-render commands, flips the
		///      back buffer, then signals back to the API thread that rendering
		///      is complete.
		///   4. The API thread's next `bgfx::frame` call waits for this completion
		///      signal before swapping buffers again.
		///
		/// This double-buffered semaphore handshake allows the API thread and
		/// render thread to run in parallel, overlapping CPU frame building with
		/// GPU rendering.
		///
		/// @attention `bgfx::renderFrame` is a blocking call. It waits for
		///   `bgfx::frame` to be called from the API thread to process the frame.
		///   If a timeout value is passed, the call will return
		///   `RenderFrame::Timeout` even if `bgfx::frame` has not been called.
		///   A value of -1 (default) means wait indefinitely (up to
		///   `BGFX_CONFIG_API_SEMAPHORE_TIMEOUT`).
		///
		/// @warning This call should only be used on platforms that don't allow
		///   creating a separate rendering thread. If it is called before
		///   `bgfx::init`, the internal render thread won't be created by the
		///   `bgfx::init` call, and the user is responsible for calling
		///   `bgfx::renderFrame` on the render thread each frame. If both
		///   `bgfx::renderFrame` and `bgfx::init` are called from the same
		///   thread, bgfx operates in single-threaded mode and `bgfx::frame`
		///   will internally invoke `bgfx::renderFrame` automatically.
		///   See also: `bgfx::frame`.
		///
		/// </summary>
		///
		/// <param name="msecs">Timeout in milliseconds.</param>
		///
		/// <returns>Current renderer context state. See: `bgfx::RenderFrame`.</returns>
		///
		public static RenderFrame RenderFrame(int msecs = -1)
			=> bgfx.Native.render_frame(msecs);

		/// <summary>
		/// Get internal data for interop.
		///
		/// @attention It's expected you understand some bgfx internals before you
		///   use this call.
		///
		/// @warning Must be called only on render thread.
		///
		/// </summary>
		///
		/// <returns>Internal data.</returns>
		///
		public static unsafe InternalData* GetInternalData()
			=> bgfx.Native.get_internal_data();

		/// <summary>
		/// Sets a debug marker. This allows you to group graphics calls together for easy browsing in
		/// graphics debugging tools.
		/// </summary>
		///
		/// <param name="name">Marker name.</param>
		///
		public static void SetMarker(string name)
			=> bgfx.Native.set_marker(name, int.MaxValue);

		/// <summary>
		/// Set render states for draw primitive.
		///
		/// @remarks
		///   1. To set up more complex states use:
		///      `BGFX_STATE_ALPHA_REF(_ref)`,
		///      `BGFX_STATE_POINT_SIZE(_size)`,
		///      `BGFX_STATE_BLEND_FUNC(_src, _dst)`,
		///      `BGFX_STATE_BLEND_FUNC_SEPARATE(_srcRGB, _dstRGB, _srcA, _dstA)`,
		///      `BGFX_STATE_BLEND_EQUATION(_equation)`,
		///      `BGFX_STATE_BLEND_EQUATION_SEPARATE(_equationRGB, _equationA)`
		///   2. `BGFX_STATE_BLEND_EQUATION_ADD` is set when no other blend
		///      equation is specified.
		///
		/// </summary>
		///
		/// <param name="state">State flags. Default state for primitive type is   triangles. See: `BGFX_STATE_DEFAULT`.   - `BGFX_STATE_DEPTH_TEST_*` - Depth test function.   - `BGFX_STATE_BLEND_*` - See remark 1 about BGFX_STATE_BLEND_FUNC.   - `BGFX_STATE_BLEND_EQUATION_*` - See remark 2.   - `BGFX_STATE_CULL_*` - Backface culling mode.   - `BGFX_STATE_WRITE_*` - Enable R, G, B, A or Z write.   - `BGFX_STATE_MSAA` - Enable hardware multisample antialiasing.   - `BGFX_STATE_PT_[TRISTRIP/LINES/POINTS]` - Primitive type.</param>
		/// <param name="rgba">Sets blend factor used by `BGFX_STATE_BLEND_FACTOR` and   `BGFX_STATE_BLEND_INV_FACTOR` blend modes.</param>
		///
		public static void SetState(StateFlags state, uint rgba = 0)
			=> bgfx.Native.set_state((ulong)state, rgba);

		/// <summary>
		/// Set condition for rendering.
		/// </summary>
		///
		/// <param name="handle">Occlusion query handle.</param>
		/// <param name="visible">Render if occlusion query is visible.</param>
		///
		public static void SetCondition(OcclusionQueryHandle handle, bool visible)
			=> bgfx.Native.set_condition(handle, visible);

		/// <summary>
		/// Set stencil test state.
		/// </summary>
		///
		/// <param name="fstencil">Front stencil state.</param>
		/// <param name="bstencil">Back stencil state. If back is set to `BGFX_STENCIL_NONE` fstencil is applied to both front and back facing primitives.</param>
		///
		public static void SetStencil(StencilFlags fstencil, StencilFlags bstencil = StencilFlags.None)
			=> bgfx.Native.set_stencil((uint)fstencil, (uint)bstencil);

		/// <summary>
		/// Set multisample coverage mask for draw primitive. Samples whose bit is clear
		/// in the mask are never written, regardless of the coverage the rasterizer
		/// computes. Only has an effect when rendering to a multisampled target.
		/// </summary>
		///
		/// <param name="mask">Sample coverage mask.</param>
		///
		public static void SetSampleMask(uint mask = uint.MaxValue)
			=> bgfx.Native.set_sample_mask(mask);

		/// <summary>
		/// Set scissor for draw primitive.
		///
		/// @remark
		///   To scissor for all primitives in view see `bgfx::setViewScissor`.
		///
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window.</param>
		/// <param name="y">Position y from the top corner of the window.</param>
		/// <param name="width">Width of view scissor region.</param>
		/// <param name="height">Height of view scissor region.</param>
		///
		/// <returns>Scissor cache index.</returns>
		///
		public static ushort SetScissor(ushort x, ushort y, ushort width, ushort height)
			=> bgfx.Native.set_scissor(x, y, width, height);

		/// <summary>
		/// Set scissor from cache for draw primitive.
		///
		/// @remark
		///   To scissor for all primitives in view see `bgfx::setViewScissor`.
		///
		/// </summary>
		///
		/// <param name="cache">Index in scissor cache.</param>
		///
		public static void SetScissor(ushort cache = ushort.MaxValue)
			=> bgfx.Native.set_scissor_cached(cache);

		/// <summary>
		/// Set depth control (depth bias and depth clip) for draw primitive. Overrides the
		/// view depth bias for this draw.
		/// </summary>
		///
		/// <param name="constant">Constant depth bias.</param>
		/// <param name="slopeScale">Slope-scaled depth bias.</param>
		/// <param name="clamp">Depth bias clamp.</param>
		/// <param name="depthClamp">Disable depth clipping and clamp NDC depth to the [0,1] range instead.</param>
		///
		/// <returns>Depth control cache index.</returns>
		///
		public static ushort SetDepthControl(int constant, float slopeScale, float clamp = 0.0f, bool depthClamp = false)
			=> bgfx.Native.set_depth_control(constant, slopeScale, clamp, depthClamp);

		/// <summary>
		/// Set depth control from depth-control cache for draw primitive.
		/// </summary>
		///
		/// <param name="cache">Index in depth control cache.</param>
		///
		public static void SetDepthControl(ushort cache = ushort.MaxValue)
			=> bgfx.Native.set_depth_control_cached(cache);

		/// <summary>
		/// Set model matrix for draw primitive. If it is not called,
		/// the model will be rendered with an identity model matrix.
		/// </summary>
		///
		/// <param name="mtx">Pointer to first matrix in array.</param>
		/// <param name="num">Number of matrices in array.</param>
		///
		/// <returns>Index into matrix cache in case the same model matrix has to be used for other draw primitive call.</returns>
		///
		public static unsafe uint SetTransform(void* mtx, ushort num = 1)
			=> bgfx.Native.set_transform(mtx, num);

		/// <summary>
		///  Set model matrix from matrix cache for draw primitive.
		/// </summary>
		///
		/// <param name="cache">Index in matrix cache.</param>
		/// <param name="num">Number of matrices from cache.</param>
		///
		public static void SetTransform(uint cache, ushort num = 1)
			=> bgfx.Native.set_transform_cached(cache, num);

		/// <summary>
		/// Reserve matrices in internal matrix cache.
		///
		/// @attention Pointer returned can be modified until `bgfx::frame` is called.
		///
		/// </summary>
		///
		/// <param name="transform">Pointer to `Transform` structure.</param>
		/// <param name="num">Number of matrices.</param>
		///
		/// <returns>Index in matrix cache.</returns>
		///
		public static uint AllocTransform(out Transform transform, ushort num)
			=> bgfx.Native.alloc_transform(out transform, num);

		/// <summary>
		/// Set shader uniform parameter for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Uniform.</param>
		/// <param name="value">Pointer to uniform data.</param>
		/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
		///
		public static unsafe void SetUniform(UniformHandle handle, void* value, ushort num = 1)
			=> bgfx.Native.set_uniform(handle, value, num);

		/// <summary>
		/// Set shader uniform parameter by reference. Unlike `bgfx::setUniform`, the data
		/// is not copied immediately; the renderer reads it from `value` at frame render
		/// time. The pointer must remain valid and unchanged until the frame is rendered
		/// (up to two `bgfx::frame` calls with multithreaded submission).
		/// </summary>
		///
		/// <param name="handle">Uniform.</param>
		/// <param name="value">Pointer to uniform data. Must stay valid until the frame is rendered.</param>
		/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
		///
		public static unsafe void SetUniformRef(UniformHandle handle, void* value, ushort num = ushort.MaxValue)
			=> bgfx.Native.set_uniform_ref(handle, value, num);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public static void SetIndexBuffer(IndexBufferHandle handle, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.set_index_buffer(handle, firstIndex, numIndices);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Dynamic index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public static void SetIndexBuffer(DynamicIndexBufferHandle handle, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.set_dynamic_index_buffer(handle, firstIndex, numIndices);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="tib">Transient index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public static void SetIndexBuffer(in TransientIndexBuffer tib, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.set_transient_index_buffer(in tib, firstIndex, numIndices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		///
		public static void SetVertexBuffer(byte stream, VertexBufferHandle handle, uint startVertex = 0, uint numVertices = uint.MaxValue)
			=> bgfx.Native.set_vertex_buffer(stream, handle, startVertex, numVertices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
		///
		public static void SetVertexBuffer(byte stream, VertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle? layoutHandle = null)
			=> bgfx.Native.set_vertex_buffer_with_layout(stream, handle, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Dynamic vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		///
		public static void SetVertexBuffer(byte stream, DynamicVertexBufferHandle handle, uint startVertex = 0, uint numVertices = uint.MaxValue)
			=> bgfx.Native.set_dynamic_vertex_buffer(stream, handle, startVertex, numVertices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Dynamic vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
		///
		public static void SetVertexBuffer(byte stream, DynamicVertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle? layoutHandle = null)
			=> bgfx.Native.set_dynamic_vertex_buffer_with_layout(stream, handle, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="tvb">Transient vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		///
		public static void SetVertexBuffer(byte stream, in TransientVertexBuffer tvb, uint startVertex = 0, uint numVertices = uint.MaxValue)
			=> bgfx.Native.set_transient_vertex_buffer(stream, in tvb, startVertex, numVertices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="tvb">Transient vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
		///
		public static void SetVertexBuffer(byte stream, in TransientVertexBuffer tvb, uint startVertex, uint numVertices, VertexLayoutHandle? layoutHandle = null)
			=> bgfx.Native.set_transient_vertex_buffer_with_layout(stream, in tvb, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

		/// <summary>
		/// Set number of vertices for auto generated vertices use in conjunction
		/// with gl_VertexID.
		///
		///
		/// </summary>
		///
		/// <param name="numVertices">Number of vertices.</param>
		///
		public static void SetVertexCount(uint numVertices)
			=> bgfx.Native.set_vertex_count(numVertices);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="idb">Transient instance data buffer.</param>
		/// <param name="start">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public static void SetInstanceDataBuffer(in InstanceDataBuffer idb, uint start = 0, uint num = uint.MaxValue)
			=> bgfx.Native.set_instance_data_buffer(in idb, start, num);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Vertex buffer.</param>
		/// <param name="startVertex">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public static void SetInstanceDataBuffer(VertexBufferHandle handle, uint startVertex, uint num)
			=> bgfx.Native.set_instance_data_from_vertex_buffer(handle, startVertex, num);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Dynamic vertex buffer.</param>
		/// <param name="startVertex">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public static void SetInstanceDataBuffer(DynamicVertexBufferHandle handle, uint startVertex, uint num)
			=> bgfx.Native.set_instance_data_from_dynamic_vertex_buffer(handle, startVertex, num);

		/// <summary>
		/// Set number of instances for auto generated instances use in conjunction
		/// with gl_InstanceID.
		///
		///
		/// </summary>
		///
		/// <param name="numInstances">Number of instances.</param>
		///
		public static void SetInstanceCount(uint numInstances)
			=> bgfx.Native.set_instance_count(numInstances);

		/// <summary>
		/// Set texture stage for draw primitive.
		/// </summary>
		///
		/// <param name="stage">Texture unit.</param>
		/// <param name="sampler">Program sampler.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
		///
		public static void SetTexture(byte stage, UniformHandle sampler, TextureHandle handle, SamplerFlags flags = (SamplerFlags)uint.MaxValue)
			=> bgfx.Native.set_texture(stage, sampler, handle, (uint)flags);

		/// <summary>
		/// Set texture stage for draw primitive, selecting a sub-range of the
		/// texture's array layers and mip levels.
		/// </summary>
		///
		/// <param name="stage">Texture unit.</param>
		/// <param name="sampler">Program sampler.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="firstLayer">First array layer.</param>
		/// <param name="numLayers">Number of array layers.</param>
		/// <param name="firstMip">First (most detailed) mip level.</param>
		/// <param name="numMips">Number of mip levels.</param>
		/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
		/// <param name="lodMin">Lowest (most detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`.</param>
		/// <param name="lodMax">Highest (least detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`. `UINT8_MAX` leaves it unclamped.</param>
		///
		public static void SetTexture(byte stage, UniformHandle sampler, TextureHandle handle, ushort firstLayer, ushort numLayers, byte firstMip, byte numMips, SamplerFlags flags = (SamplerFlags)uint.MaxValue, byte lodMin = 0, byte lodMax = byte.MaxValue)
			=> bgfx.Native.set_texture_view(stage, sampler, handle, firstLayer, numLayers, firstMip, numMips, (uint)flags, lodMin, lodMax);

		/// <summary>
		/// Submit an empty primitive for rendering. Uniforms and draw state
		/// will be applied but no geometry will be submitted.
		///
		/// @remark
		///   These empty draw calls will sort before ordinary draw calls.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		///
		public static void Touch(ushort id)
			=> bgfx.Native.touch(id);

		/// <summary>
		/// Submit primitive for rendering.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
		///
		public static void Submit(ushort id, ProgramHandle program, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.submit(id, program, depth, (byte)flags);

		/// <summary>
		/// Submit primitive with occlusion query for rendering.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="occlusionQuery">Occlusion query.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
		///
		public static void Submit(ushort id, ProgramHandle program, OcclusionQueryHandle occlusionQuery, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.submit_occlusion_query(id, program, occlusionQuery, depth, (byte)flags);

		/// <summary>
		/// Submit primitive for rendering with index and instance data info from
		/// indirect buffer.
		///
		/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT`.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="indirectHandle">Indirect buffer.</param>
		/// <param name="start">First element in indirect buffer.</param>
		/// <param name="num">Number of draws.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
		///
		public static void Submit(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start = 0, uint num = 1, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.submit_indirect(id, program, indirectHandle, start, num, depth, (byte)flags);

		/// <summary>
		/// Submit primitive for rendering with index and instance data info and
		/// draw count from indirect buffers.
		///
		/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT_COUNT`.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="indirectHandle">Indirect buffer.</param>
		/// <param name="start">First element in indirect buffer.</param>
		/// <param name="numHandle">Buffer for number of draws. Must be   created with `BGFX_BUFFER_INDEX32` and `BGFX_BUFFER_DRAW_INDIRECT`.</param>
		/// <param name="numIndex">Element in number buffer.</param>
		/// <param name="numMax">Max number of draws.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
		///
		public static void Submit(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, IndexBufferHandle numHandle, uint numIndex = 0, uint numMax = uint.MaxValue, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.submit_indirect_count(id, program, indirectHandle, start, numHandle, numIndex, numMax, depth, (byte)flags);

		/// <summary>
		/// Set compute index buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Index buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public static void SetBuffer(byte stage, IndexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.set_compute_index_buffer(stage, handle, access, offset, size);

		/// <summary>
		/// Set compute vertex buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Vertex buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public static void SetBuffer(byte stage, VertexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.set_compute_vertex_buffer(stage, handle, access, offset, size);

		/// <summary>
		/// Set compute dynamic index buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Dynamic index buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public static void SetBuffer(byte stage, DynamicIndexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.set_compute_dynamic_index_buffer(stage, handle, access, offset, size);

		/// <summary>
		/// Set compute dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Dynamic vertex buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public static void SetBuffer(byte stage, DynamicVertexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.set_compute_dynamic_vertex_buffer(stage, handle, access, offset, size);

		/// <summary>
		/// Set compute indirect buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Indirect buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		///
		public static void SetBuffer(byte stage, IndirectBufferHandle handle, Access access)
			=> bgfx.Native.set_compute_indirect_buffer(stage, handle, access);

		/// <summary>
		/// Set compute image from texture.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="access">Image access. See `Access::Enum`.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		///
		public static void SetImage(byte stage, TextureHandle handle, byte mip, Access access, TextureFormat format = TextureFormat.Count)
			=> bgfx.Native.set_image(stage, handle, mip, access, format);

		/// <summary>
		/// Set compute image stage for draw primitive, selecting a sub-range of the
		/// texture's array layers and mip levels.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="firstLayer">First array layer.</param>
		/// <param name="numLayers">Number of array layers.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="access">Image access. See `Access::Enum`.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		///
		public static void SetImage(byte stage, TextureHandle handle, ushort firstLayer, ushort numLayers, byte mip, Access access, TextureFormat format = TextureFormat.Count)
			=> bgfx.Native.set_image_view(stage, handle, firstLayer, numLayers, mip, access, format);

		/// <summary>
		/// Dispatch compute.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Compute program.</param>
		/// <param name="numX">Number of groups X.</param>
		/// <param name="numY">Number of groups Y.</param>
		/// <param name="numZ">Number of groups Z.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public static void Dispatch(ushort id, ProgramHandle program, uint numX = 1, uint numY = 1, uint numZ = 1, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.dispatch(id, program, numX, numY, numZ, (byte)flags);

		/// <summary>
		/// Dispatch compute indirect.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Compute program.</param>
		/// <param name="indirectHandle">Indirect buffer.</param>
		/// <param name="start">First element in indirect buffer.</param>
		/// <param name="num">Number of dispatches.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public static void Dispatch(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start = 0, uint num = 1, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.dispatch_indirect(id, program, indirectHandle, start, num, (byte)flags);

		/// <summary>
		/// Discard previously set state for draw or compute call.
		/// </summary>
		///
		/// <param name="flags">Draw/compute states to discard.</param>
		///
		public static void Discard(DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.discard((byte)flags);

		/// <summary>
		/// Blit texture region between two textures.
		///
		/// @remarks
		///   The copy covers the region the two sides have in common: each side gives
		///   the origin it starts at, and the size is the smaller of the two extents.
		///   A zero `width`, `height` or `depth` extends to the rest of that mip.
		///
		///   Blit is performed on GPU, and it is ordered within the view. In views, all
		///   draw commands are executed after blit and compute commands.
		///
		/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
		///
		/// @attention A depth texture, or one created with `BGFX_TEXTURE_MSAA_SAMPLE`, can only
		///   be blitted whole: both sides start at the origin of mips of the same size, and
		///   the copy covers the whole mip.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination texture region.</param>
		/// <param name="src">Source texture region.</param>
		///
		public static void Blit(ushort id, in TextureRegion dst, in TextureRegion src)
			=> bgfx.Native.blit(id, in dst, in src);

		/// <summary>
		/// Blit buffer region between two buffers.
		///
		/// @remarks
		///   The source region gives the number of bytes copied, and the destination
		///   region gives only the offset they land at. A zero `size` copies the rest of
		///   the source buffer. `rowPitch` and `slicePitch` are unused.
		///
		///   Buffer blit is performed on GPU, and it is ordered within the view, same as
		///   texture blit. In views, all draw commands are executed after blit and compute
		///   commands.
		///
		/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
		/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
		/// @attention Source and destination buffer must be different.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination buffer region.</param>
		/// <param name="src">Source buffer region.</param>
		///
		public static void Blit(ushort id, in BufferRegion dst, in BufferRegion src)
			=> bgfx.Native.blit_buffer(id, in dst, in src);

		/// <summary>
		/// Blit texture region into buffer.
		///
		/// @remarks
		///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
		///   `slicePitch` choose how the texels are laid out in the buffer, and 0 packs
		///   them tightly. `BufferRegion::init` fills in the layout the backend copies
		///   fastest, and bgfx repacks internally for any other layout.
		///
		///   Blit is performed on GPU, and it is ordered within the view, same as texture
		///   blit. In views, all draw commands are executed after blit and compute commands.
		///
		/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination buffer region.</param>
		/// <param name="src">Source texture region.</param>
		///
		public static void Blit(ushort id, in BufferRegion dst, in TextureRegion src)
			=> bgfx.Native.blit_to_buffer(id, in dst, in src);

		/// <summary>
		/// Blit buffer contents into texture region.
		///
		/// @remarks
		///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
		///   `slicePitch` describe how the texels are laid out in the buffer, and 0 reads
		///   them tightly packed. `BufferRegion::init` fills in the layout the backend
		///   copies fastest, and bgfx repacks internally for any other layout.
		///
		///   Blit is performed on GPU, and it is ordered within the view, same as texture
		///   blit. In views, all draw commands are executed after blit and compute commands.
		///
		/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
		/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination texture region.</param>
		/// <param name="src">Source buffer region.</param>
		///
		public static void Blit(ushort id, in TextureRegion dst, in BufferRegion src)
			=> bgfx.Native.blit_from_buffer(id, in dst, in src);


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

			/// <summary>
			/// Fill in the region of a plain 2D texture. `mip`, `z` and `depth` are left
			/// at zero, which addresses mip 0 of the only slice a 2D texture has.
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			/// <param name="x">X position of the region.</param>
			/// <param name="y">Y position of the region.</param>
			/// <param name="width">Width of the region. 0 uses the rest of the mip from `x`.</param>
			/// <param name="height">Height of the region. 0 uses the rest of the mip from `y`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_texture_region_init", CallingConvention = CallingConvention.Cdecl)]
			public static extern void texture_region_init(ref TextureRegion @this, TextureHandle handle, ushort x, ushort y, ushort width, ushort height);

			/// <summary>
			/// Fill in the region of a plain 2D texture. `mip`, `z` and `depth` are left
			/// at zero, which addresses mip 0 of the only slice a 2D texture has.
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			/// <param name="x">X position of the region.</param>
			/// <param name="y">Y position of the region.</param>
			/// <param name="width">Width of the region. 0 uses the rest of the mip from `x`.</param>
			/// <param name="height">Height of the region. 0 uses the rest of the mip from `y`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_texture_region_init", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void texture_region_init(TextureRegion* @this, TextureHandle handle, ushort x, ushort y, ushort width, ushort height);

			/// <summary>
			/// Fill `rowPitch`, `slicePitch` and `size` with the layout the backend copies
			/// fastest for `texture`, and round `offset` up to `Caps::Limits::blitOffsetAlign`.
			/// `handle` is left untouched, so `size` can be used to create the buffer the
			/// region will point at.
			/// </summary>
			///
			/// <param name="texture">Texture region the buffer is copied to or from.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_buffer_region_init_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern void buffer_region_init_texture(ref BufferRegion @this, in TextureRegion texture);

			/// <summary>
			/// Fill `rowPitch`, `slicePitch` and `size` with the layout the backend copies
			/// fastest for `texture`, and round `offset` up to `Caps::Limits::blitOffsetAlign`.
			/// `handle` is left untouched, so `size` can be used to create the buffer the
			/// region will point at.
			/// </summary>
			///
			/// <param name="texture">Texture region the buffer is copied to or from.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_buffer_region_init_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void buffer_region_init_texture(BufferRegion* @this, TextureRegion* texture);

			/// <summary>
			/// Fill in the region a blit between two buffers copies. `rowPitch` and
			/// `slicePitch` are left at zero, since neither end of such a blit is a
			/// texture.
			/// </summary>
			///
			/// <param name="handle">Buffer handle.</param>
			/// <param name="offset">Byte offset into the buffer.</param>
			/// <param name="size">Number of bytes. 0 uses the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_buffer_region_init_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void buffer_region_init_buffer(ref BufferRegion @this, BufferHandle handle, uint offset, uint size);

			/// <summary>
			/// Fill in the region a blit between two buffers copies. `rowPitch` and
			/// `slicePitch` are left at zero, since neither end of such a blit is a
			/// texture.
			/// </summary>
			///
			/// <param name="handle">Buffer handle.</param>
			/// <param name="offset">Byte offset into the buffer.</param>
			/// <param name="size">Number of bytes. 0 uses the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_buffer_region_init_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void buffer_region_init_buffer(BufferRegion* @this, BufferHandle handle, uint offset, uint size);

			/// <summary>
			/// Init attachment.
			/// </summary>
			///
			/// <param name="handle">Render target texture handle.</param>
			/// <param name="access">Access. See `Access::Enum`.</param>
			/// <param name="layer">Cubemap side or depth layer/slice to use.</param>
			/// <param name="numLayers">Number of texture layer/slice(s) in array to use.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="flags">Attachment flags. See: `BGFX_ATTACHMENT_*`</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_attachment_init", CallingConvention = CallingConvention.Cdecl)]
			public static extern void attachment_init(ref Attachment @this, TextureHandle handle, Access access, ushort layer, ushort numLayers, ushort mip, byte flags);

			/// <summary>
			/// Init attachment.
			/// </summary>
			///
			/// <param name="handle">Render target texture handle.</param>
			/// <param name="access">Access. See `Access::Enum`.</param>
			/// <param name="layer">Cubemap side or depth layer/slice to use.</param>
			/// <param name="numLayers">Number of texture layer/slice(s) in array to use.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="flags">Attachment flags. See: `BGFX_ATTACHMENT_*`</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_attachment_init", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void attachment_init(Attachment* @this, TextureHandle handle, Access access, ushort layer, ushort numLayers, ushort mip, byte flags);

			/// <summary>
			/// Start VertexLayout.
			/// </summary>
			///
			/// <param name="rendererType">Renderer backend type. See: `bgfx::RendererType`</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_begin", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexLayout* vertex_layout_begin(ref VertexLayout @this, RendererType rendererType);

			/// <summary>
			/// Start VertexLayout.
			/// </summary>
			///
			/// <param name="rendererType">Renderer backend type. See: `bgfx::RendererType`</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_begin", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexLayout* vertex_layout_begin(VertexLayout* @this, RendererType rendererType);

			/// <summary>
			/// Add attribute to VertexLayout.
			///
			/// @remarks Must be called between begin/end.
			///
			/// </summary>
			///
			/// <param name="attrib">Attribute semantics. See: `bgfx::Attrib`</param>
			/// <param name="num">Number of elements 1, 2, 3 or 4.</param>
			/// <param name="type">Element type.</param>
			/// <param name="normalized">When using fixed point AttribType (f.e. Uint8) value will be normalized for vertex shader usage. When normalized is set to true, AttribType::Uint8 value in range 0-255 will be in range 0.0-1.0 in vertex shader.</param>
			/// <param name="asInt">Packaging rule for vertexPack, vertexUnpack, and vertexConvert for AttribType::Uint8 and AttribType::Int16. Unpacking code must be implemented inside vertex shader.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_add", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexLayout* vertex_layout_add(ref VertexLayout @this, Attrib attrib, byte num, AttribType type, bool normalized, bool asInt);

			/// <summary>
			/// Add attribute to VertexLayout.
			///
			/// @remarks Must be called between begin/end.
			///
			/// </summary>
			///
			/// <param name="attrib">Attribute semantics. See: `bgfx::Attrib`</param>
			/// <param name="num">Number of elements 1, 2, 3 or 4.</param>
			/// <param name="type">Element type.</param>
			/// <param name="normalized">When using fixed point AttribType (f.e. Uint8) value will be normalized for vertex shader usage. When normalized is set to true, AttribType::Uint8 value in range 0-255 will be in range 0.0-1.0 in vertex shader.</param>
			/// <param name="asInt">Packaging rule for vertexPack, vertexUnpack, and vertexConvert for AttribType::Uint8 and AttribType::Int16. Unpacking code must be implemented inside vertex shader.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_add", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexLayout* vertex_layout_add(VertexLayout* @this, Attrib attrib, byte num, AttribType type, bool normalized, bool asInt);

			/// <summary>
			/// Decode attribute.
			/// </summary>
			///
			/// <param name="attrib">Attribute semantics. See: `bgfx::Attrib`</param>
			/// <param name="num">Number of elements.</param>
			/// <param name="type">Element type.</param>
			/// <param name="normalized">Attribute is normalized.</param>
			/// <param name="asInt">Attribute is packed as int.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_decode", CallingConvention = CallingConvention.Cdecl)]
			public static extern void vertex_layout_decode(in VertexLayout @this, Attrib attrib, out byte num, out AttribType type, [MarshalAs(UnmanagedType.I1)] out bool normalized, [MarshalAs(UnmanagedType.I1)] out bool asInt);

			/// <summary>
			/// Decode attribute.
			/// </summary>
			///
			/// <param name="attrib">Attribute semantics. See: `bgfx::Attrib`</param>
			/// <param name="num">Number of elements.</param>
			/// <param name="type">Element type.</param>
			/// <param name="normalized">Attribute is normalized.</param>
			/// <param name="asInt">Attribute is packed as int.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_decode", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_layout_decode(VertexLayout* @this, Attrib attrib, byte * num, AttribType* type, bool* normalized, bool* asInt);

			/// <summary>
			/// Skip `num` bytes in vertex stream.
			/// </summary>
			///
			/// <param name="num">Number of bytes to skip.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_skip", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexLayout* vertex_layout_skip(ref VertexLayout @this, byte num);

			/// <summary>
			/// Skip `num` bytes in vertex stream.
			/// </summary>
			///
			/// <param name="num">Number of bytes to skip.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_skip", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexLayout* vertex_layout_skip(VertexLayout* @this, byte num);

			/// <summary>
			/// End VertexLayout.
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_end", CallingConvention = CallingConvention.Cdecl)]
			public static extern void vertex_layout_end(ref VertexLayout @this);

			/// <summary>
			/// End VertexLayout.
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_layout_end", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_layout_end(VertexLayout* @this);

			/// <summary>
			/// Pack vertex attribute into vertex stream format.
			/// </summary>
			///
			/// <param name="input">Value to be packed into vertex stream.</param>
			/// <param name="inputNormalized">`true` if input value is already normalized.</param>
			/// <param name="attr">Attribute to pack.</param>
			/// <param name="layout">Vertex stream layout.</param>
			/// <param name="data">Destination vertex stream where data will be packed.</param>
			/// <param name="index">Vertex index that will be modified.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_pack", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_pack(float* input, bool inputNormalized, Attrib attr, in VertexLayout layout, void* data, uint index);

			/// <summary>
			/// Pack vertex attribute into vertex stream format.
			/// </summary>
			///
			/// <param name="input">Value to be packed into vertex stream.</param>
			/// <param name="inputNormalized">`true` if input value is already normalized.</param>
			/// <param name="attr">Attribute to pack.</param>
			/// <param name="layout">Vertex stream layout.</param>
			/// <param name="data">Destination vertex stream where data will be packed.</param>
			/// <param name="index">Vertex index that will be modified.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_pack", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_pack(float* input, bool inputNormalized, Attrib attr, VertexLayout* layout, void* data, uint index);

			/// <summary>
			/// Pack vertex attribute into vertex stream format.
			/// </summary>
			///
			/// <param name="input">Value to be packed into vertex stream.</param>
			/// <param name="inputNormalized">`true` if input value is already normalized.</param>
			/// <param name="attr">Attribute to pack.</param>
			/// <param name="layout">Vertex stream layout.</param>
			/// <param name="data">Destination vertex stream where data will be packed.</param>
			/// <param name="index">Vertex index that will be modified.</param>
			///
			public static unsafe void vertex_pack(ReadOnlySpan<float> input, bool inputNormalized, Attrib attr, in VertexLayout layout, void* data, uint index)
			{
				if (input.Length < 4) throw new ArgumentException("Needs at least 4 elements.", nameof(input));
				fixed (float* inputPtr = input)
					vertex_pack(inputPtr, inputNormalized, attr, in layout, data, index);
			}

			/// <summary>
			/// Unpack vertex attribute from vertex stream format.
			/// </summary>
			///
			/// <param name="output">Result of unpacking.</param>
			/// <param name="attr">Attribute to unpack.</param>
			/// <param name="layout">Vertex stream layout.</param>
			/// <param name="data">Source vertex stream from where data will be unpacked.</param>
			/// <param name="index">Vertex index that will be unpacked.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_unpack", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_unpack(float* output, Attrib attr, in VertexLayout layout, void* data, uint index);

			/// <summary>
			/// Unpack vertex attribute from vertex stream format.
			/// </summary>
			///
			/// <param name="output">Result of unpacking.</param>
			/// <param name="attr">Attribute to unpack.</param>
			/// <param name="layout">Vertex stream layout.</param>
			/// <param name="data">Source vertex stream from where data will be unpacked.</param>
			/// <param name="index">Vertex index that will be unpacked.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_unpack", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_unpack(float* output, Attrib attr, VertexLayout* layout, void* data, uint index);

			/// <summary>
			/// Unpack vertex attribute from vertex stream format.
			/// </summary>
			///
			/// <param name="output">Result of unpacking.</param>
			/// <param name="attr">Attribute to unpack.</param>
			/// <param name="layout">Vertex stream layout.</param>
			/// <param name="data">Source vertex stream from where data will be unpacked.</param>
			/// <param name="index">Vertex index that will be unpacked.</param>
			///
			public static unsafe void vertex_unpack(Span<float> output, Attrib attr, in VertexLayout layout, void* data, uint index)
			{
				if (output.Length < 4) throw new ArgumentException("Needs at least 4 elements.", nameof(output));
				fixed (float* outputPtr = output)
					vertex_unpack(outputPtr, attr, in layout, data, index);
			}

			/// <summary>
			/// Converts vertex stream data from one vertex stream format to another.
			/// </summary>
			///
			/// <param name="dstLayout">Destination vertex stream layout.</param>
			/// <param name="dstData">Destination vertex stream.</param>
			/// <param name="srcLayout">Source vertex stream layout.</param>
			/// <param name="srcData">Source vertex stream data.</param>
			/// <param name="num">Number of vertices to convert from source to destination.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_convert", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_convert(in VertexLayout dstLayout, void* dstData, in VertexLayout srcLayout, void* srcData, uint num);

			/// <summary>
			/// Converts vertex stream data from one vertex stream format to another.
			/// </summary>
			///
			/// <param name="dstLayout">Destination vertex stream layout.</param>
			/// <param name="dstData">Destination vertex stream.</param>
			/// <param name="srcLayout">Source vertex stream layout.</param>
			/// <param name="srcData">Source vertex stream data.</param>
			/// <param name="num">Number of vertices to convert from source to destination.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_vertex_convert", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void vertex_convert(VertexLayout* dstLayout, void* dstData, VertexLayout* srcLayout, void* srcData, uint num);

			/// <summary>
			/// Convert index buffer for use with different primitive topologies.
			/// </summary>
			///
			/// <param name="conversion">Conversion type, see `TopologyConvert::Enum`.</param>
			/// <param name="dst">Destination index buffer. If this argument is NULL function will return number of indices after conversion.</param>
			/// <param name="dstSize">Destination index buffer in bytes. It must be large enough to contain output indices. If destination size is insufficient index buffer will be truncated.</param>
			/// <param name="indices">Source indices.</param>
			/// <param name="numIndices">Number of input indices.</param>
			/// <param name="index32">Set to `true` if input indices are 32-bit.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_topology_convert", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint topology_convert(TopologyConvert conversion, void* dst, uint dstSize, void* indices, uint numIndices, bool index32);

			/// <summary>
			/// Sort indices.
			/// </summary>
			///
			/// <param name="sort">Sort order, see `TopologySort::Enum`.</param>
			/// <param name="dst">Destination index buffer.</param>
			/// <param name="dstSize">Destination index buffer in bytes. It must be large enough to contain output indices. If destination size is insufficient index buffer will be truncated.</param>
			/// <param name="dir">Direction (vector must be normalized).</param>
			/// <param name="pos">Position.</param>
			/// <param name="vertices">Pointer to first vertex represented as float x, y, z. Must contain at least number of vertices referencende by index buffer.</param>
			/// <param name="stride">Vertex stride.</param>
			/// <param name="indices">Source indices.</param>
			/// <param name="numIndices">Number of input indices.</param>
			/// <param name="index32">Set to `true` if input indices are 32-bit.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_topology_sort_tri_list", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void topology_sort_tri_list(TopologySort sort, void* dst, uint dstSize, float* dir, float* pos, void* vertices, uint stride, void* indices, uint numIndices, bool index32);

			/// <summary>
			/// Sort indices.
			/// </summary>
			///
			/// <param name="sort">Sort order, see `TopologySort::Enum`.</param>
			/// <param name="dst">Destination index buffer.</param>
			/// <param name="dstSize">Destination index buffer in bytes. It must be large enough to contain output indices. If destination size is insufficient index buffer will be truncated.</param>
			/// <param name="dir">Direction (vector must be normalized).</param>
			/// <param name="pos">Position.</param>
			/// <param name="vertices">Pointer to first vertex represented as float x, y, z. Must contain at least number of vertices referencende by index buffer.</param>
			/// <param name="stride">Vertex stride.</param>
			/// <param name="indices">Source indices.</param>
			/// <param name="numIndices">Number of input indices.</param>
			/// <param name="index32">Set to `true` if input indices are 32-bit.</param>
			///
			public static unsafe void topology_sort_tri_list(TopologySort sort, void* dst, uint dstSize, ReadOnlySpan<float> dir, ReadOnlySpan<float> pos, void* vertices, uint stride, void* indices, uint numIndices, bool index32)
			{
				if (dir.Length < 3) throw new ArgumentException("Needs at least 3 elements.", nameof(dir));
				if (pos.Length < 3) throw new ArgumentException("Needs at least 3 elements.", nameof(pos));
				fixed (float* dirPtr = dir)
				fixed (float* posPtr = pos)
					topology_sort_tri_list(sort, dst, dstSize, dirPtr, posPtr, vertices, stride, indices, numIndices, index32);
			}

			/// <summary>
			/// Returns supported backend API renderers.
			/// </summary>
			///
			/// <param name="max">Maximum number of elements in enum array.</param>
			/// <param name="enum">Array where supported renderers will be written.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_supported_renderers", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe byte get_supported_renderers(byte max, RendererType* @enum);

			/// <summary>
			/// Returns supported backend API renderers.
			/// </summary>
			///
			/// <param name="enum">Array where supported renderers will be written.</param>
			///
			/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>enum</c> to pass NULL.</remarks>
			///
			public static unsafe byte get_supported_renderers(Span<RendererType> @enum)
			{
				fixed (RendererType* enumPtr = @enum)
					return get_supported_renderers((byte)@enum.Length, enumPtr);
			}

			/// <summary>
			/// Returns supported backend API renderers.
			/// </summary>
			///
			/// <param name="max">Maximum number of elements in enum array.</param>
			///
			/// <remarks>Passes NULL for <c>enum</c>.</remarks>
			///
			public static unsafe byte get_supported_renderers(byte max)
			{
				return get_supported_renderers(max, null);
			}

			/// <summary>
			/// Returns name of renderer.
			/// </summary>
			///
			/// <param name="type">Renderer backend type. See: `bgfx::RendererType`</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_renderer_name", CallingConvention = CallingConvention.Cdecl)]
			public static extern IntPtr get_renderer_name(RendererType type);

			/// <summary>
			/// Fill bgfx::Init struct with default values, before using it to initialize the library.
			/// </summary>
			///
			/// <param name="init">Pointer to structure to be initialized. See: `bgfx::Init` for more info.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_init_ctor", CallingConvention = CallingConvention.Cdecl)]
			public static extern void init_ctor(ref Init init);

			/// <summary>
			/// Fill bgfx::Init struct with default values, before using it to initialize the library.
			/// </summary>
			///
			/// <param name="init">Pointer to structure to be initialized. See: `bgfx::Init` for more info.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_init_ctor", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void init_ctor(Init* init);

			/// <summary>
			/// Initialize the bgfx library.
			/// </summary>
			///
			/// <param name="init">Initialization parameters. See: `bgfx::Init` for more info.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_init", CallingConvention = CallingConvention.Cdecl)]
			[return: MarshalAs(UnmanagedType.I1)]
			public static extern bool init(in Init init);

			/// <summary>
			/// Initialize the bgfx library.
			/// </summary>
			///
			/// <param name="init">Initialization parameters. See: `bgfx::Init` for more info.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_init", CallingConvention = CallingConvention.Cdecl)]
			[return: MarshalAs(UnmanagedType.I1)]
			public static extern unsafe bool init(Init* init);

			/// <summary>
			/// Shutdown bgfx library.
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_shutdown", CallingConvention = CallingConvention.Cdecl)]
			public static extern void shutdown();

			/// <summary>
			/// Reset graphic settings and back-buffer size.
			///
			/// @attention This call doesn’t change the window size, it just resizes
			///   the back-buffer. Your windowing code controls the window size.
			///
			/// </summary>
			///
			/// <param name="flags">See: `BGFX_RESET_*` for more info.   - `BGFX_RESET_NONE` - No reset flags.   - `BGFX_RESET_VSYNC` - Enable V-Sync.   - `BGFX_RESET_MAXANISOTROPY` - Turn on/off max anisotropy.   - `BGFX_RESET_CAPTURE` - Begin screen capture.   - `BGFX_RESET_FLUSH_AFTER_RENDER` - Flush rendering after submitting to GPU.   - `BGFX_RESET_FLIP_AFTER_RENDER` - This flag  specifies where flip     occurs. Default behaviour is that flip occurs before rendering new     frame. This flag only has effect when `BGFX_CONFIG_MULTITHREADED=0`.   - `BGFX_RESET_LOW_LATENCY_ON` - Enable low latency mode (NVIDIA Reflex).     Availability depends on: `BGFX_CAPS_LOW_LATENCY`.   - `BGFX_RESET_LOW_LATENCY_BOOST` - Enable low latency mode, and keep GPU     clocks high even when GPU is mostly idle. Availability depends on:     `BGFX_CAPS_LOW_LATENCY`. Set either `BGFX_RESET_LOW_LATENCY_ON` or     `BGFX_RESET_LOW_LATENCY_BOOST`, not both. Per-surface settings are not here. `BGFX_SWAP_CHAIN_*` flags belong on `SwapChain::flags`, and are ignored if passed here.</param>
			/// <param name="swapChain">Main window swap chain. When `NULL` the main window is left untouched and only the device and frame globals above are applied, which is what an application driving its own swap chains wants. Otherwise the main window takes on this description: resize it, change its format, or change its per-surface flags. Fields left neutral keep their current value. A new `nwh` moves the main window to another native window: the renderer recreates the main swap chain for it and keeps the device, context and every GPU resource. `ndt` must stay what `bgfx::init` received. Must be `NULL` when `bgfx::init` created no main window.</param>
			///
			/// <remarks>Never passes NULL for <c>swapChain</c>. Use the overload without <c>swapChain</c> to pass NULL.</remarks>
			///
			[DllImport(DllName, EntryPoint="bgfx_reset", CallingConvention = CallingConvention.Cdecl)]
			public static extern void reset(uint flags, in SwapChain swapChain);

			/// <summary>
			/// Reset graphic settings and back-buffer size.
			///
			/// @attention This call doesn’t change the window size, it just resizes
			///   the back-buffer. Your windowing code controls the window size.
			///
			/// </summary>
			///
			/// <param name="flags">See: `BGFX_RESET_*` for more info.   - `BGFX_RESET_NONE` - No reset flags.   - `BGFX_RESET_VSYNC` - Enable V-Sync.   - `BGFX_RESET_MAXANISOTROPY` - Turn on/off max anisotropy.   - `BGFX_RESET_CAPTURE` - Begin screen capture.   - `BGFX_RESET_FLUSH_AFTER_RENDER` - Flush rendering after submitting to GPU.   - `BGFX_RESET_FLIP_AFTER_RENDER` - This flag  specifies where flip     occurs. Default behaviour is that flip occurs before rendering new     frame. This flag only has effect when `BGFX_CONFIG_MULTITHREADED=0`.   - `BGFX_RESET_LOW_LATENCY_ON` - Enable low latency mode (NVIDIA Reflex).     Availability depends on: `BGFX_CAPS_LOW_LATENCY`.   - `BGFX_RESET_LOW_LATENCY_BOOST` - Enable low latency mode, and keep GPU     clocks high even when GPU is mostly idle. Availability depends on:     `BGFX_CAPS_LOW_LATENCY`. Set either `BGFX_RESET_LOW_LATENCY_ON` or     `BGFX_RESET_LOW_LATENCY_BOOST`, not both. Per-surface settings are not here. `BGFX_SWAP_CHAIN_*` flags belong on `SwapChain::flags`, and are ignored if passed here.</param>
			/// <param name="swapChain">Main window swap chain. When `NULL` the main window is left untouched and only the device and frame globals above are applied, which is what an application driving its own swap chains wants. Otherwise the main window takes on this description: resize it, change its format, or change its per-surface flags. Fields left neutral keep their current value. A new `nwh` moves the main window to another native window: the renderer recreates the main swap chain for it and keeps the device, context and every GPU resource. `ndt` must stay what `bgfx::init` received. Must be `NULL` when `bgfx::init` created no main window.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_reset", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void reset(uint flags, SwapChain* swapChain);

			/// <summary>
			/// Reset graphic settings and back-buffer size.
			///
			/// @attention This call doesn’t change the window size, it just resizes
			///   the back-buffer. Your windowing code controls the window size.
			///
			/// </summary>
			///
			/// <param name="flags">See: `BGFX_RESET_*` for more info.   - `BGFX_RESET_NONE` - No reset flags.   - `BGFX_RESET_VSYNC` - Enable V-Sync.   - `BGFX_RESET_MAXANISOTROPY` - Turn on/off max anisotropy.   - `BGFX_RESET_CAPTURE` - Begin screen capture.   - `BGFX_RESET_FLUSH_AFTER_RENDER` - Flush rendering after submitting to GPU.   - `BGFX_RESET_FLIP_AFTER_RENDER` - This flag  specifies where flip     occurs. Default behaviour is that flip occurs before rendering new     frame. This flag only has effect when `BGFX_CONFIG_MULTITHREADED=0`.   - `BGFX_RESET_LOW_LATENCY_ON` - Enable low latency mode (NVIDIA Reflex).     Availability depends on: `BGFX_CAPS_LOW_LATENCY`.   - `BGFX_RESET_LOW_LATENCY_BOOST` - Enable low latency mode, and keep GPU     clocks high even when GPU is mostly idle. Availability depends on:     `BGFX_CAPS_LOW_LATENCY`. Set either `BGFX_RESET_LOW_LATENCY_ON` or     `BGFX_RESET_LOW_LATENCY_BOOST`, not both. Per-surface settings are not here. `BGFX_SWAP_CHAIN_*` flags belong on `SwapChain::flags`, and are ignored if passed here.</param>
			///
			/// <remarks>Passes NULL for <c>swapChain</c>.</remarks>
			///
			public static unsafe void reset(uint flags)
			{
				reset(flags, null);
			}

			/// <summary>
			/// Advance to next frame. This is the main frame-advancement call on the
			/// API thread (the thread from which `bgfx::init` was called).
			///
			/// **Multithreaded renderer** (`BGFX_CONFIG_MULTITHREADED=1`, default):
			/// This call waits for the render thread to finish processing the previous
			/// frame, then swaps internal submit/render buffers, signals the render
			/// thread to begin processing the new frame via `bgfx::renderFrame`, and
			/// returns immediately. The render thread and API thread then run in
			/// parallel: the API thread builds the next frame while the render thread
			/// executes GPU commands for the current frame.
			///
			/// **Single-threaded renderer** (`BGFX_CONFIG_MULTITHREADED=0`, or when
			/// `bgfx::renderFrame` and `bgfx::init` are called from the same thread):
			/// This call swaps internal buffers and performs frame rendering inline
			/// (internally calls `bgfx::renderFrame`), then returns.
			///
			/// @remarks
			///   Must be called from the API thread (the thread that called
			///   `bgfx::init`). In multithreaded mode, this call synchronizes with
			///   `bgfx::renderFrame` running on the render thread via semaphores:
			///   `bgfx::frame` waits for the render thread to finish, then posts a
			///   signal that `bgfx::renderFrame` waits on to begin the next frame.
			///   See also: `bgfx::renderFrame`.
			///
			/// </summary>
			///
			/// <param name="flags">Frame flags. See: `BGFX_FRAME_*` for more info.   - `BGFX_FRAME_NONE` - No frame flag.   - `BGFX_FRAME_DEBUG_CAPTURE` - Capture frame with graphics debugger.   - `BGFX_FRAME_DISCARD` - Discard all draw calls.   - `BGFX_FRAME_FLUSH` - Execute all rendering commands     without presenting the backbuffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_frame", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint frame(byte flags);

			/// <summary>
			/// Returns current renderer backend API type.
			///
			/// @remarks
			///   Library must be initialized.
			///
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_renderer_type", CallingConvention = CallingConvention.Cdecl)]
			public static extern RendererType get_renderer_type();

			/// <summary>
			/// Returns renderer capabilities.
			///
			/// @remarks
			///   Library must be initialized.
			///
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_caps", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe Caps* get_caps();

			/// <summary>
			/// Returns performance counters.
			///
			/// @attention Pointer returned is valid until `bgfx::frame` is called.
			///
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_stats", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe Stats* get_stats();

			/// <summary>
			/// Allocate buffer to pass to bgfx calls. Data will be freed inside bgfx.
			/// </summary>
			///
			/// <param name="size">Size to allocate.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe Memory* alloc(uint size);

			/// <summary>
			/// Allocate buffer and copy data into it. Data will be freed inside bgfx.
			/// </summary>
			///
			/// <param name="data">Pointer to data to be copied.</param>
			/// <param name="size">Size of data to be copied.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_copy", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe Memory* copy(void* data, uint size);

			/// <summary>
			/// Allocate buffer and copy data into it. Data will be freed inside bgfx.
			/// </summary>
			///
			/// <param name="data">Pointer to data to be copied.</param>
			///
			public static unsafe Memory* copy(ReadOnlySpan<byte> data)
			{
				fixed (byte* dataPtr = data)
					return copy(dataPtr, (uint)data.Length);
			}

			/// <summary>
			/// Make reference to data to pass to bgfx. Unlike `bgfx::alloc`, this call
			/// doesn't allocate memory for data. It just copies the data pointer. You
			/// can pass `ReleaseFn` function pointer to release this memory after it's
			/// consumed, otherwise you must make sure data is available for at least 2
			/// `bgfx::frame` calls. `ReleaseFn` function must be able to be called
			/// from any thread.
			///
			/// @attention Data passed must be available for at least 2 `bgfx::frame` calls.
			///
			/// </summary>
			///
			/// <param name="data">Pointer to data.</param>
			/// <param name="size">Size of data.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_make_ref", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe Memory* make_ref(void* data, uint size);

			/// <summary>
			/// Make reference to data to pass to bgfx. Unlike `bgfx::alloc`, this call
			/// doesn't allocate memory for data. It just copies the data pointer. You
			/// can pass `ReleaseFn` function pointer to release this memory after it's
			/// consumed, otherwise you must make sure data is available for at least 2
			/// `bgfx::frame` calls. `ReleaseFn` function must be able to be called
			/// from any thread.
			///
			/// @attention Data passed must be available for at least 2 `bgfx::frame` calls.
			///
			/// </summary>
			///
			/// <param name="data">Pointer to data.</param>
			/// <param name="size">Size of data.</param>
			/// <param name="releaseFn">Callback function to release memory after use.</param>
			/// <param name="userData">User data to be passed to callback function.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_make_ref_release", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe Memory* make_ref_release(void* data, uint size, IntPtr releaseFn, void* userData);

			/// <summary>
			/// Set debug flags.
			/// </summary>
			///
			/// <param name="debug">Available flags:   - `BGFX_DEBUG_IFH` - Infinitely fast hardware. When this flag is set     all rendering calls will be skipped. This is useful when profiling     to quickly assess potential bottlenecks between CPU and GPU.   - `BGFX_DEBUG_PROFILER` - Enable profiler.   - `BGFX_DEBUG_STATS` - Display internal statistics.   - `BGFX_DEBUG_TEXT` - Display debug text.   - `BGFX_DEBUG_WIREFRAME` - Wireframe rendering. All rendering     primitives will be rendered as lines.</param>
			/// <param name="handle">Frame buffer the debug text and statistics are drawn on. Invalid handle selects the window bgfx was initialized with.</param>
			/// <param name="scale">Debug text scale factor. 0 is the same as 1.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_debug", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_debug(uint debug, FrameBufferHandle handle, byte scale);

			/// <summary>
			/// Clear internal debug text buffer.
			/// </summary>
			///
			/// <param name="attr">Background color.</param>
			/// <param name="small">Default 8x16 or 8x8 font.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_dbg_text_clear", CallingConvention = CallingConvention.Cdecl)]
			public static extern void dbg_text_clear(byte attr, bool small);

			/// <summary>
			/// Print formatted data to internal debug text character-buffer (VGA-compatible text mode).
			/// </summary>
			///
			/// <param name="x">Position x from the left corner of the window.</param>
			/// <param name="y">Position y from the top corner of the window.</param>
			/// <param name="attr">Color palette. Where top 4-bits represent index of background, and bottom 4-bits represent foreground color from standard VGA text palette (ANSI escape codes).</param>
			/// <param name="format">`printf` style format.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_dbg_text_printf", CallingConvention = CallingConvention.Cdecl)]
			public static extern void dbg_text_printf(ushort x, ushort y, byte attr, [MarshalAs(LPUTF8Str)] string format, [MarshalAs(LPUTF8Str)] string args);

			/// <summary>
			/// Print formatted data from variable argument list to internal debug text character-buffer (VGA-compatible text mode).
			/// </summary>
			///
			/// <param name="x">Position x from the left corner of the window.</param>
			/// <param name="y">Position y from the top corner of the window.</param>
			/// <param name="attr">Color palette. Where top 4-bits represent index of background, and bottom 4-bits represent foreground color from standard VGA text palette (ANSI escape codes).</param>
			/// <param name="format">`printf` style format.</param>
			/// <param name="argList">Variable arguments list for format string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_dbg_text_vprintf", CallingConvention = CallingConvention.Cdecl)]
			public static extern void dbg_text_vprintf(ushort x, ushort y, byte attr, [MarshalAs(LPUTF8Str)] string format, IntPtr argList);

			/// <summary>
			/// Draw image into internal debug text buffer.
			/// </summary>
			///
			/// <param name="x">Position x from the left corner of the window.</param>
			/// <param name="y">Position y from the top corner of the window.</param>
			/// <param name="width">Image width.</param>
			/// <param name="height">Image height.</param>
			/// <param name="data">Raw image data (character/attribute raw encoding).</param>
			/// <param name="pitch">Image pitch in bytes.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_dbg_text_image", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void dbg_text_image(ushort x, ushort y, ushort width, ushort height, void* data, ushort pitch);

			/// <summary>
			/// Create static index buffer.
			/// </summary>
			///
			/// <param name="mem">Index buffer data.</param>
			/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe IndexBufferHandle create_index_buffer(Memory* mem, ushort flags);

			/// <summary>
			/// Read back contents of buffer.
			///
			/// @remarks
			///   Read back is asynchronous, and the result is available at the returned frame.
			///   A zero `size` reads the rest of the buffer. `rowPitch` and `slicePitch` are
			///   unused.
			///
			///   Read back is intended for reading GPU written (compute, or draw indirect) buffers
			///   back to the CPU. It's not intended to be used in the main render loop, since it
			///   stalls the GPU.
			///
			/// @attention Buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			///
			/// </summary>
			///
			/// <param name="src">Source buffer region.</param>
			/// <param name="data">Destination buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_read_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint read_buffer(in BufferRegion src, void* data);

			/// <summary>
			/// Read back contents of buffer.
			///
			/// @remarks
			///   Read back is asynchronous, and the result is available at the returned frame.
			///   A zero `size` reads the rest of the buffer. `rowPitch` and `slicePitch` are
			///   unused.
			///
			///   Read back is intended for reading GPU written (compute, or draw indirect) buffers
			///   back to the CPU. It's not intended to be used in the main render loop, since it
			///   stalls the GPU.
			///
			/// @attention Buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			///
			/// </summary>
			///
			/// <param name="src">Source buffer region.</param>
			/// <param name="data">Destination buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_read_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint read_buffer(BufferRegion* src, void* data);

			/// <summary>
			/// Set static index buffer debug name.
			/// </summary>
			///
			/// <param name="handle">Static index buffer handle.</param>
			/// <param name="name">Static index buffer name.</param>
			/// <param name="len">Static index buffer name length (if length is INT32_MAX, it's expected that name is zero terminated string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_index_buffer_name", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_index_buffer_name(IndexBufferHandle handle, [MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Destroy static index buffer.
			/// </summary>
			///
			/// <param name="handle">Static index buffer handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_index_buffer(IndexBufferHandle handle);

			/// <summary>
			/// Create vertex layout. Vertex layouts are used to describe the format of vertex data.
			/// </summary>
			///
			/// <param name="layout">Vertex layout.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_vertex_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern VertexLayoutHandle create_vertex_layout(in VertexLayout layout);

			/// <summary>
			/// Create vertex layout. Vertex layouts are used to describe the format of vertex data.
			/// </summary>
			///
			/// <param name="layout">Vertex layout.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_vertex_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexLayoutHandle create_vertex_layout(VertexLayout* layout);

			/// <summary>
			/// Destroy vertex layout.
			/// </summary>
			///
			/// <param name="layoutHandle">Vertex layout handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_vertex_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_vertex_layout(VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Create static vertex buffer.
			/// </summary>
			///
			/// <param name="mem">Vertex buffer data.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="flags">Buffer creation flags.  - `BGFX_BUFFER_NONE` - No flags.  - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.  - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer      is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.  - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.  - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of      data is passed. If this flag is not specified, and more data is passed on update, the buffer      will be trimmed to fit the existing buffer size. This flag has effect only on dynamic buffers.  - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexBufferHandle create_vertex_buffer(Memory* mem, in VertexLayout layout, ushort flags);

			/// <summary>
			/// Create static vertex buffer.
			/// </summary>
			///
			/// <param name="mem">Vertex buffer data.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="flags">Buffer creation flags.  - `BGFX_BUFFER_NONE` - No flags.  - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.  - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer      is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.  - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.  - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of      data is passed. If this flag is not specified, and more data is passed on update, the buffer      will be trimmed to fit the existing buffer size. This flag has effect only on dynamic buffers.  - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe VertexBufferHandle create_vertex_buffer(Memory* mem, VertexLayout* layout, ushort flags);

			/// <summary>
			/// Set static vertex buffer debug name.
			/// </summary>
			///
			/// <param name="handle">Static vertex buffer handle.</param>
			/// <param name="name">Static vertex buffer name.</param>
			/// <param name="len">Static vertex buffer name length (if length is INT32_MAX, it's expected that name is zero terminated string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_vertex_buffer_name", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_vertex_buffer_name(VertexBufferHandle handle, [MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Destroy static vertex buffer.
			/// </summary>
			///
			/// <param name="handle">Static vertex buffer handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_vertex_buffer(VertexBufferHandle handle);

			/// <summary>
			/// Create empty dynamic index buffer.
			/// </summary>
			///
			/// <param name="num">Number of indices.</param>
			/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_dynamic_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern DynamicIndexBufferHandle create_dynamic_index_buffer(uint num, ushort flags);

			/// <summary>
			/// Create a dynamic index buffer and initialize it.
			/// </summary>
			///
			/// <param name="mem">Index buffer data.</param>
			/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_dynamic_index_buffer_mem", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe DynamicIndexBufferHandle create_dynamic_index_buffer_mem(Memory* mem, ushort flags);

			/// <summary>
			/// Update dynamic index buffer.
			/// </summary>
			///
			/// <param name="handle">Dynamic index buffer handle.</param>
			/// <param name="startIndex">Start index.</param>
			/// <param name="mem">Index buffer data.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_update_dynamic_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void update_dynamic_index_buffer(DynamicIndexBufferHandle handle, uint startIndex, Memory* mem);

			/// <summary>
			/// Destroy dynamic index buffer.
			/// </summary>
			///
			/// <param name="handle">Dynamic index buffer handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_dynamic_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_dynamic_index_buffer(DynamicIndexBufferHandle handle);

			/// <summary>
			/// Create empty dynamic vertex buffer.
			/// </summary>
			///
			/// <param name="num">Number of vertices.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern DynamicVertexBufferHandle create_dynamic_vertex_buffer(uint num, in VertexLayout layout, ushort flags);

			/// <summary>
			/// Create empty dynamic vertex buffer.
			/// </summary>
			///
			/// <param name="num">Number of vertices.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe DynamicVertexBufferHandle create_dynamic_vertex_buffer(uint num, VertexLayout* layout, ushort flags);

			/// <summary>
			/// Create dynamic vertex buffer and initialize it.
			/// </summary>
			///
			/// <param name="mem">Vertex buffer data.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_dynamic_vertex_buffer_mem", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe DynamicVertexBufferHandle create_dynamic_vertex_buffer_mem(Memory* mem, in VertexLayout layout, ushort flags);

			/// <summary>
			/// Create dynamic vertex buffer and initialize it.
			/// </summary>
			///
			/// <param name="mem">Vertex buffer data.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="flags">Buffer creation flags.   - `BGFX_BUFFER_NONE` - No flags.   - `BGFX_BUFFER_COMPUTE_READ` - Buffer will be read from by compute shader.   - `BGFX_BUFFER_COMPUTE_WRITE` - Buffer will be written into by compute shader. When buffer       is created with `BGFX_BUFFER_COMPUTE_WRITE` flag it cannot be updated from CPU.   - `BGFX_BUFFER_COMPUTE_READ_WRITE` - Buffer will be used for read/write by compute shader.   - `BGFX_BUFFER_ALLOW_RESIZE` - Buffer will resize on buffer update if a different amount of       data is passed. If this flag is not specified, and more data is passed on update, the buffer       will be trimmed to fit the existing buffer size. This flag has effect only on dynamic       buffers.   - `BGFX_BUFFER_INDEX32` - Buffer is using 32-bit indices. This flag has effect only on       index buffers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_dynamic_vertex_buffer_mem", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe DynamicVertexBufferHandle create_dynamic_vertex_buffer_mem(Memory* mem, VertexLayout* layout, ushort flags);

			/// <summary>
			/// Update dynamic vertex buffer.
			/// </summary>
			///
			/// <param name="handle">Dynamic vertex buffer handle.</param>
			/// <param name="startVertex">Start vertex.</param>
			/// <param name="mem">Vertex buffer data.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_update_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void update_dynamic_vertex_buffer(DynamicVertexBufferHandle handle, uint startVertex, Memory* mem);

			/// <summary>
			/// Destroy dynamic vertex buffer.
			/// </summary>
			///
			/// <param name="handle">Dynamic vertex buffer handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_dynamic_vertex_buffer(DynamicVertexBufferHandle handle);

			/// <summary>
			/// Returns number of requested or maximum available indices.
			/// </summary>
			///
			/// <param name="num">Number of required indices.</param>
			/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_avail_transient_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint get_avail_transient_index_buffer(uint num, bool index32);

			/// <summary>
			/// Returns number of requested or maximum available vertices.
			/// </summary>
			///
			/// <param name="num">Number of required vertices.</param>
			/// <param name="layout">Vertex layout.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_avail_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint get_avail_transient_vertex_buffer(uint num, in VertexLayout layout);

			/// <summary>
			/// Returns number of requested or maximum available vertices.
			/// </summary>
			///
			/// <param name="num">Number of required vertices.</param>
			/// <param name="layout">Vertex layout.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_avail_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint get_avail_transient_vertex_buffer(uint num, VertexLayout* layout);

			/// <summary>
			/// Returns number of requested or maximum available instance buffer slots.
			/// </summary>
			///
			/// <param name="num">Number of required instances.</param>
			/// <param name="stride">Stride per instance.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_avail_instance_data_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint get_avail_instance_data_buffer(uint num, ushort stride);

			/// <summary>
			/// Allocate transient index buffer.
			///
			/// </summary>
			///
			/// <param name="tib">TransientIndexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="num">Number of indices to allocate.</param>
			/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void alloc_transient_index_buffer(out TransientIndexBuffer tib, uint num, bool index32);

			/// <summary>
			/// Allocate transient index buffer.
			///
			/// </summary>
			///
			/// <param name="tib">TransientIndexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="num">Number of indices to allocate.</param>
			/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void alloc_transient_index_buffer(TransientIndexBuffer* tib, uint num, bool index32);

			/// <summary>
			/// Allocate transient vertex buffer.
			/// </summary>
			///
			/// <param name="tvb">TransientVertexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="num">Number of vertices to allocate.</param>
			/// <param name="layout">Vertex layout.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void alloc_transient_vertex_buffer(out TransientVertexBuffer tvb, uint num, in VertexLayout layout);

			/// <summary>
			/// Allocate transient vertex buffer.
			/// </summary>
			///
			/// <param name="tvb">TransientVertexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="num">Number of vertices to allocate.</param>
			/// <param name="layout">Vertex layout.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void alloc_transient_vertex_buffer(TransientVertexBuffer* tvb, uint num, VertexLayout* layout);

			/// <summary>
			/// Check for required space and allocate transient vertex and index
			/// buffers. If both space requirements are satisfied function returns
			/// true.
			///
			/// </summary>
			///
			/// <param name="tvb">TransientVertexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="numVertices">Number of vertices to allocate.</param>
			/// <param name="tib">TransientIndexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="numIndices">Number of indices to allocate.</param>
			/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_buffers", CallingConvention = CallingConvention.Cdecl)]
			[return: MarshalAs(UnmanagedType.I1)]
			public static extern bool alloc_transient_buffers(out TransientVertexBuffer tvb, in VertexLayout layout, uint numVertices, out TransientIndexBuffer tib, uint numIndices, bool index32);

			/// <summary>
			/// Check for required space and allocate transient vertex and index
			/// buffers. If both space requirements are satisfied function returns
			/// true.
			///
			/// </summary>
			///
			/// <param name="tvb">TransientVertexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="layout">Vertex layout.</param>
			/// <param name="numVertices">Number of vertices to allocate.</param>
			/// <param name="tib">TransientIndexBuffer structure will be filled, and will be valid for the duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="numIndices">Number of indices to allocate.</param>
			/// <param name="index32">Set to `true` if input indices will be 32-bit.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_buffers", CallingConvention = CallingConvention.Cdecl)]
			[return: MarshalAs(UnmanagedType.I1)]
			public static extern unsafe bool alloc_transient_buffers(TransientVertexBuffer* tvb, VertexLayout* layout, uint numVertices, TransientIndexBuffer* tib, uint numIndices, bool index32);

			/// <summary>
			/// Allocate instance data buffer.
			/// </summary>
			///
			/// <param name="idb">InstanceDataBuffer structure will be filled, and will be valid for duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="num">Number of instances.</param>
			/// <param name="stride">Instance stride. Must be multiple of 16.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_instance_data_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void alloc_instance_data_buffer(out InstanceDataBuffer idb, uint num, ushort stride);

			/// <summary>
			/// Allocate instance data buffer.
			/// </summary>
			///
			/// <param name="idb">InstanceDataBuffer structure will be filled, and will be valid for duration of frame, and can be reused for multiple draw calls.</param>
			/// <param name="num">Number of instances.</param>
			/// <param name="stride">Instance stride. Must be multiple of 16.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_instance_data_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void alloc_instance_data_buffer(InstanceDataBuffer* idb, uint num, ushort stride);

			/// <summary>
			/// Create draw indirect buffer.
			/// </summary>
			///
			/// <param name="num">Number of indirect calls.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_indirect_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern IndirectBufferHandle create_indirect_buffer(uint num);

			/// <summary>
			/// Destroy draw indirect buffer.
			/// </summary>
			///
			/// <param name="handle">Indirect buffer handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_indirect_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_indirect_buffer(IndirectBufferHandle handle);

			/// <summary>
			/// Create shader from memory buffer.
			///
			/// @remarks
			///   Shader binary is obtained by compiling shader offline with shaderc command line tool.
			///
			/// </summary>
			///
			/// <param name="mem">Shader binary.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_shader", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe ShaderHandle create_shader(Memory* mem);

			/// <summary>
			/// Returns the number of uniforms and uniform handles used inside a shader.
			///
			/// @remarks
			///   Only non-predefined uniforms are returned.
			///
			/// </summary>
			///
			/// <param name="handle">Shader handle.</param>
			/// <param name="uniforms">UniformHandle array where data will be stored.</param>
			/// <param name="max">Maximum capacity of array.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_shader_uniforms", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe ushort get_shader_uniforms(ShaderHandle handle, UniformHandle* uniforms, ushort max);

			/// <summary>
			/// Returns the number of uniforms and uniform handles used inside a shader.
			///
			/// @remarks
			///   Only non-predefined uniforms are returned.
			///
			/// </summary>
			///
			/// <param name="handle">Shader handle.</param>
			/// <param name="uniforms">UniformHandle array where data will be stored.</param>
			///
			/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>uniforms</c> to pass NULL.</remarks>
			///
			public static unsafe ushort get_shader_uniforms(ShaderHandle handle, Span<UniformHandle> uniforms)
			{
				fixed (UniformHandle* uniformsPtr = uniforms)
					return get_shader_uniforms(handle, uniformsPtr, (ushort)uniforms.Length);
			}

			/// <summary>
			/// Returns the number of uniforms and uniform handles used inside a shader.
			///
			/// @remarks
			///   Only non-predefined uniforms are returned.
			///
			/// </summary>
			///
			/// <param name="handle">Shader handle.</param>
			/// <param name="max">Maximum capacity of array.</param>
			///
			/// <remarks>Passes NULL for <c>uniforms</c>.</remarks>
			///
			public static unsafe ushort get_shader_uniforms(ShaderHandle handle, ushort max)
			{
				return get_shader_uniforms(handle, null, max);
			}

			/// <summary>
			/// Set shader debug name.
			/// </summary>
			///
			/// <param name="handle">Shader handle.</param>
			/// <param name="name">Shader name.</param>
			/// <param name="len">Shader name length (if length is INT32_MAX, it's expected that name is zero terminated string).</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_shader_name", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_shader_name(ShaderHandle handle, [MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Destroy shader.
			///
			/// @remark Once a shader program is created with handle,
			///   it is safe to destroy that shader.
			///
			/// </summary>
			///
			/// <param name="handle">Shader handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_shader", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_shader(ShaderHandle handle);

			/// <summary>
			/// Create program with vertex and fragment shaders.
			/// </summary>
			///
			/// <param name="vsh">Vertex shader.</param>
			/// <param name="fsh">Fragment shader.</param>
			/// <param name="destroyShaders">If true, shaders will be destroyed when program is destroyed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_program", CallingConvention = CallingConvention.Cdecl)]
			public static extern ProgramHandle create_program(ShaderHandle vsh, ShaderHandle fsh, bool destroyShaders);

			/// <summary>
			/// Create program with compute shader.
			/// </summary>
			///
			/// <param name="csh">Compute shader.</param>
			/// <param name="destroyShaders">If true, shaders will be destroyed when program is destroyed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_compute_program", CallingConvention = CallingConvention.Cdecl)]
			public static extern ProgramHandle create_compute_program(ShaderHandle csh, bool destroyShaders);

			/// <summary>
			/// Destroy program.
			/// </summary>
			///
			/// <param name="handle">Program handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_program", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_program(ProgramHandle handle);

			/// <summary>
			/// Validate texture parameters.
			/// </summary>
			///
			/// <param name="depth">Depth dimension of volume texture.</param>
			/// <param name="cubeMap">Indicates that texture contains cubemap.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture flags. See `BGFX_TEXTURE_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_is_texture_valid", CallingConvention = CallingConvention.Cdecl)]
			[return: MarshalAs(UnmanagedType.I1)]
			public static extern bool is_texture_valid(ushort depth, bool cubeMap, ushort numLayers, TextureFormat format, ulong flags);

			/// <summary>
			/// Validate video codec parameters. Use to check whether the requested
			/// combination of codec / bit depth / chroma / dimensions / DPB layout can
			/// be hardware decoded on the current device. Coarse capability discovery
			/// is `Caps::supported &amp; BGFX_CAPS_VIDEO_DECODE` and `Caps::codecs[]`.
			/// </summary>
			///
			/// <param name="codec">Video codec. See: `VideoCodec::Enum`.</param>
			/// <param name="chroma">Chroma subsampling. 0 = 4:2:0, 2 = 4:2:2, 4 = 4:4:4.</param>
			/// <param name="bitDepth">Bit depth per component. 8, 10 or 12.</param>
			/// <param name="codedWidth">Coded picture width (macroblock / CTU / superblock aligned).</param>
			/// <param name="codedHeight">Coded picture height.</param>
			/// <param name="maxDpbSlots">Maximum decoded picture buffer slot count.</param>
			/// <param name="maxActiveReferences">Maximum number of reference frames active at once.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_is_video_codec_valid", CallingConvention = CallingConvention.Cdecl)]
			[return: MarshalAs(UnmanagedType.I1)]
			public static extern bool is_video_codec_valid(VideoCodec codec, byte chroma, byte bitDepth, ushort codedWidth, ushort codedHeight, byte maxDpbSlots, byte maxActiveReferences);

			/// <summary>
			/// Validate frame buffer parameters.
			/// </summary>
			///
			/// <param name="num">Number of attachments.</param>
			/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_is_frame_buffer_valid", CallingConvention = CallingConvention.Cdecl)]
			[return: MarshalAs(UnmanagedType.I1)]
			public static extern unsafe bool is_frame_buffer_valid(byte num, Attachment* attachment);

			/// <summary>
			/// Validate frame buffer parameters.
			/// </summary>
			///
			/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
			///
			public static unsafe bool is_frame_buffer_valid(ReadOnlySpan<Attachment> attachment)
			{
				fixed (Attachment* attachmentPtr = attachment)
					return is_frame_buffer_valid((byte)attachment.Length, attachmentPtr);
			}

			/// <summary>
			/// Calculate amount of memory required for texture.
			/// </summary>
			///
			/// <param name="info">Resulting texture info structure. See: `TextureInfo`.</param>
			/// <param name="width">Width.</param>
			/// <param name="height">Height.</param>
			/// <param name="depth">Depth dimension of volume texture.</param>
			/// <param name="cubeMap">Indicates that texture contains cubemap.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_calc_texture_size", CallingConvention = CallingConvention.Cdecl)]
			public static extern void calc_texture_size(out TextureInfo info, ushort width, ushort height, ushort depth, bool cubeMap, bool hasMips, ushort numLayers, TextureFormat format);

			/// <summary>
			/// Calculate amount of memory required for texture.
			/// </summary>
			///
			/// <param name="info">Resulting texture info structure. See: `TextureInfo`.</param>
			/// <param name="width">Width.</param>
			/// <param name="height">Height.</param>
			/// <param name="depth">Depth dimension of volume texture.</param>
			/// <param name="cubeMap">Indicates that texture contains cubemap.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_calc_texture_size", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void calc_texture_size(TextureInfo* info, ushort width, ushort height, ushort depth, bool cubeMap, bool hasMips, ushort numLayers, TextureFormat format);

			/// <summary>
			/// Create texture from memory buffer.
			/// </summary>
			///
			/// <param name="mem">DDS, KTX or PVR texture binary data.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			/// <param name="skip">Skip top level mips when parsing texture.</param>
			/// <param name="info">When non-`NULL` is specified it returns parsed texture information.</param>
			///
			/// <remarks>Never passes NULL for <c>info</c>. Use the overload without <c>info</c> to pass NULL.</remarks>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe TextureHandle create_texture(Memory* mem, ulong flags, byte skip, out TextureInfo info);

			/// <summary>
			/// Create texture from memory buffer.
			/// </summary>
			///
			/// <param name="mem">DDS, KTX or PVR texture binary data.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			/// <param name="skip">Skip top level mips when parsing texture.</param>
			/// <param name="info">When non-`NULL` is specified it returns parsed texture information.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe TextureHandle create_texture(Memory* mem, ulong flags, byte skip, TextureInfo* info);

			/// <summary>
			/// Create texture from memory buffer.
			/// </summary>
			///
			/// <param name="mem">DDS, KTX or PVR texture binary data.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			/// <param name="skip">Skip top level mips when parsing texture.</param>
			///
			/// <remarks>Passes NULL for <c>info</c>.</remarks>
			///
			public static unsafe TextureHandle create_texture(Memory* mem, ulong flags, byte skip)
			{
				return create_texture(mem, flags, skip, null);
			}

			/// <summary>
			/// Create 2D texture.
			/// </summary>
			///
			/// <param name="width">Width.</param>
			/// <param name="height">Height.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `numLayers` is more than 1, expected memory layout is texture and all mips together for each array element.</param>
			/// <param name="external">Native API pointer to texture.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_texture_2d", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe TextureHandle create_texture_2d(ushort width, ushort height, bool hasMips, ushort numLayers, TextureFormat format, ulong flags, Memory* mem, ulong external);

			/// <summary>
			/// Create texture with size based on back-buffer ratio. Texture will maintain ratio
			/// if back buffer resolution changes.
			/// </summary>
			///
			/// <param name="ratio">Texture size in respect to back-buffer size. See: `BackbufferRatio::Enum`.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_texture_2d_scaled", CallingConvention = CallingConvention.Cdecl)]
			public static extern TextureHandle create_texture_2d_scaled(BackbufferRatio ratio, bool hasMips, ushort numLayers, TextureFormat format, ulong flags);

			/// <summary>
			/// Allocate transient 2D texture. It's valid until `bgfx::frame` is called, and freed by
			/// bgfx (never destroyed). Its content is undefined: the frame's first use must write all
			/// of it (clear, blit, compute write).
			/// </summary>
			///
			/// <param name="width">Width.</param>
			/// <param name="height">Height.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_texture_2d", CallingConvention = CallingConvention.Cdecl)]
			public static extern TextureHandle alloc_transient_texture_2d(ushort width, ushort height, bool hasMips, ushort numLayers, TextureFormat format, ulong flags);

			/// <summary>
			/// Create 3D texture.
			/// </summary>
			///
			/// <param name="width">Width.</param>
			/// <param name="height">Height.</param>
			/// <param name="depth">Depth.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `_numLayers` is more than 1, expected memory layout is texture and all mips together for each array element.</param>
			/// <param name="external">Native API pointer to texture.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_texture_3d", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe TextureHandle create_texture_3d(ushort width, ushort height, ushort depth, bool hasMips, TextureFormat format, ulong flags, Memory* mem, ulong external);

			/// <summary>
			/// Allocate transient 3D texture. It's valid until `bgfx::frame` is called, and freed by
			/// bgfx (never destroyed). Its content is undefined: the frame's first use must write all
			/// of it (clear, blit, compute write).
			/// </summary>
			///
			/// <param name="width">Width.</param>
			/// <param name="height">Height.</param>
			/// <param name="depth">Depth.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_texture_3d", CallingConvention = CallingConvention.Cdecl)]
			public static extern TextureHandle alloc_transient_texture_3d(ushort width, ushort height, ushort depth, bool hasMips, TextureFormat format, ulong flags);

			/// <summary>
			/// Create Cube texture.
			/// </summary>
			///
			/// <param name="size">Cube side size.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain. Ignored when `BGFX_TEXTURE_MIP_COUNT` is set in flags.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			/// <param name="mem">Texture data. If `mem` is non-NULL, created texture will be immutable. If `mem` is NULL content of the texture is uninitialized. When `numLayers` is more than</param>
			/// <param name="external">Native API pointer to texture.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_texture_cube", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe TextureHandle create_texture_cube(ushort size, bool hasMips, ushort numLayers, TextureFormat format, ulong flags, Memory* mem, ulong external);

			/// <summary>
			/// Allocate transient cube texture. It's valid until `bgfx::frame` is called, and freed by
			/// bgfx (never destroyed). Its content is undefined: the frame's first use must write all
			/// of it (clear, blit, compute write).
			/// </summary>
			///
			/// <param name="size">Cube side size.</param>
			/// <param name="hasMips">Indicates that texture contains full mip-map chain.</param>
			/// <param name="numLayers">Number of layers in texture array.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="flags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. One of `BGFX_TEXTURE_RT*`, `BGFX_TEXTURE_COMPUTE_WRITE` or `BGFX_TEXTURE_BLIT_DST` is required, `BGFX_TEXTURE_READ_BACK` is not allowed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_texture_cube", CallingConvention = CallingConvention.Cdecl)]
			public static extern TextureHandle alloc_transient_texture_cube(ushort size, bool hasMips, ushort numLayers, TextureFormat format, ulong flags);

			/// <summary>
			/// Update 2D texture.
			///
			/// @attention It's valid to update only mutable texture. See `bgfx::createTexture2D` for more info.
			///
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			/// <param name="layer">Layer in texture array.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="x">X offset in texture.</param>
			/// <param name="y">Y offset in texture.</param>
			/// <param name="width">Width of texture block.</param>
			/// <param name="height">Height of texture block.</param>
			/// <param name="mem">Texture update data.</param>
			/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_update_texture_2d", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void update_texture_2d(TextureHandle handle, ushort layer, byte mip, ushort x, ushort y, ushort width, ushort height, Memory* mem, ushort pitch);

			/// <summary>
			/// Update 3D texture.
			///
			/// @attention It's valid to update only mutable texture. See `bgfx::createTexture3D` for more info.
			///
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="x">X offset in texture.</param>
			/// <param name="y">Y offset in texture.</param>
			/// <param name="z">Z offset in texture.</param>
			/// <param name="width">Width of texture block.</param>
			/// <param name="height">Height of texture block.</param>
			/// <param name="depth">Depth of texture block.</param>
			/// <param name="mem">Texture update data.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_update_texture_3d", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void update_texture_3d(TextureHandle handle, byte mip, ushort x, ushort y, ushort z, ushort width, ushort height, ushort depth, Memory* mem);

			/// <summary>
			/// Update Cube texture.
			///
			/// @attention It's valid to update only mutable texture. See `bgfx::createTextureCube` for more info.
			///
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			/// <param name="layer">Layer in texture array.</param>
			/// <param name="side">Cubemap side `BGFX_CUBE_MAP_&lt;POSITIVE or NEGATIVE&gt;_&lt;X, Y or Z&gt;`,   where 0 is +X, 1 is -X, 2 is +Y, 3 is -Y, 4 is +Z, and 5 is -Z.                  +----------+                  |-z       2|                  | ^  +y    |                  | |        |    Unfolded cube:                  | +----&gt;+x |       +----------+----------+----------+----------+       |+y       1|+y       4|+y       0|+y       5|       | ^  -x    | ^  +z    | ^  +x    | ^  -z    |       | |        | |        | |        | |        |       | +----&gt;+z | +----&gt;+x | +----&gt;-z | +----&gt;-x |       +----------+----------+----------+----------+                  |+z       3|                  | ^  -y    |                  | |        |                  | +----&gt;+x |                  +----------+</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="x">X offset in texture.</param>
			/// <param name="y">Y offset in texture.</param>
			/// <param name="width">Width of texture block.</param>
			/// <param name="height">Height of texture block.</param>
			/// <param name="mem">Texture update data.</param>
			/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_update_texture_cube", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void update_texture_cube(TextureHandle handle, ushort layer, byte side, byte mip, ushort x, ushort y, ushort width, ushort height, Memory* mem, ushort pitch);

			/// <summary>
			/// Clear a texture subresource range to zero.
			///
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			/// <param name="mip">First mip level.</param>
			/// <param name="numMips">Number of mip levels.</param>
			/// <param name="layer">First array layer (or 3D depth slice base).</param>
			/// <param name="numLayers">Number of layers.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_clear_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern void clear_texture(TextureHandle handle, byte mip, byte numMips, ushort layer, ushort numLayers);

			/// <summary>
			/// Read back texture content.
			///
			/// @remarks
			///   Read back is asynchronous, and the result is available at the returned frame.
			///   `TextureRegion::z` selects cube face, 3D slice, or array layer. The region must
			///   cover the whole mip.
			///
			///   Read back is not intended to be used in the main render loop, since it stalls
			///   the GPU.
			///
			/// @attention Texture must be created with `BGFX_TEXTURE_READ_BACK` flag.
			///            It's a texture for CPU readback, and can't be a GPU resource
			///            at the same time. See `examples/30-picking`.
			///
			/// </summary>
			///
			/// <param name="src">Source texture region.</param>
			/// <param name="data">Destination buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_read_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint read_texture(in TextureRegion src, void* data);

			/// <summary>
			/// Read back texture content.
			///
			/// @remarks
			///   Read back is asynchronous, and the result is available at the returned frame.
			///   `TextureRegion::z` selects cube face, 3D slice, or array layer. The region must
			///   cover the whole mip.
			///
			///   Read back is not intended to be used in the main render loop, since it stalls
			///   the GPU.
			///
			/// @attention Texture must be created with `BGFX_TEXTURE_READ_BACK` flag.
			///            It's a texture for CPU readback, and can't be a GPU resource
			///            at the same time. See `examples/30-picking`.
			///
			/// </summary>
			///
			/// <param name="src">Source texture region.</param>
			/// <param name="data">Destination buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_read_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint read_texture(TextureRegion* src, void* data);

			/// <summary>
			/// Set texture debug name.
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			/// <param name="name">Texture name.</param>
			/// <param name="len">Texture name length (if length is INT32_MAX, it's expected that name is zero terminated string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_texture_name", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_texture_name(TextureHandle handle, [MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Returns texture direct access pointer.
			///
			/// @attention Availability depends on: `BGFX_CAPS_TEXTURE_DIRECT_ACCESS`. This feature
			///   is available on GPUs that have unified memory architecture (UMA) support.
			///
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_direct_access_ptr", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void* get_direct_access_ptr(TextureHandle handle);

			/// <summary>
			/// Destroy texture.
			/// </summary>
			///
			/// <param name="handle">Texture handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_texture(TextureHandle handle);

			/// <summary>
			/// Create frame buffer (simple).
			/// </summary>
			///
			/// <param name="width">Texture width.</param>
			/// <param name="height">Texture height.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="textureFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_frame_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern FrameBufferHandle create_frame_buffer(ushort width, ushort height, TextureFormat format, ulong textureFlags);

			/// <summary>
			/// Create frame buffer with size based on back-buffer ratio. Frame buffer will maintain ratio
			/// if back buffer resolution changes.
			/// </summary>
			///
			/// <param name="ratio">Frame buffer size in respect to back-buffer size. See: `BackbufferRatio::Enum`.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			/// <param name="textureFlags">Texture creation (see `BGFX_TEXTURE_*`.), and sampler (see `BGFX_SAMPLER_*`) flags. Default texture sampling mode is linear, and wrap mode is repeat. - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap   mode. - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic   sampling.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_frame_buffer_scaled", CallingConvention = CallingConvention.Cdecl)]
			public static extern FrameBufferHandle create_frame_buffer_scaled(BackbufferRatio ratio, TextureFormat format, ulong textureFlags);

			/// <summary>
			/// Create MRT frame buffer from texture handles (simple).
			/// </summary>
			///
			/// <param name="num">Number of texture handles.</param>
			/// <param name="handles">Texture attachments.</param>
			/// <param name="destroyTexture">If true, textures will be destroyed when frame buffer is destroyed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_frame_buffer_from_handles", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe FrameBufferHandle create_frame_buffer_from_handles(byte num, TextureHandle* handles, bool destroyTexture);

			/// <summary>
			/// Create MRT frame buffer from texture handles (simple).
			/// </summary>
			///
			/// <param name="handles">Texture attachments.</param>
			/// <param name="destroyTexture">If true, textures will be destroyed when frame buffer is destroyed.</param>
			///
			public static unsafe FrameBufferHandle create_frame_buffer_from_handles(ReadOnlySpan<TextureHandle> handles, bool destroyTexture)
			{
				fixed (TextureHandle* handlesPtr = handles)
					return create_frame_buffer_from_handles((byte)handles.Length, handlesPtr, destroyTexture);
			}

			/// <summary>
			/// Create MRT frame buffer from texture handles with specific layer and
			/// mip level.
			/// </summary>
			///
			/// <param name="num">Number of attachments.</param>
			/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
			/// <param name="destroyTexture">If true, textures will be destroyed when frame buffer is destroyed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_frame_buffer_from_attachment", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe FrameBufferHandle create_frame_buffer_from_attachment(byte num, Attachment* attachment, bool destroyTexture);

			/// <summary>
			/// Create MRT frame buffer from texture handles with specific layer and
			/// mip level.
			/// </summary>
			///
			/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
			/// <param name="destroyTexture">If true, textures will be destroyed when frame buffer is destroyed.</param>
			///
			public static unsafe FrameBufferHandle create_frame_buffer_from_attachment(ReadOnlySpan<Attachment> attachment, bool destroyTexture)
			{
				fixed (Attachment* attachmentPtr = attachment)
					return create_frame_buffer_from_attachment((byte)attachment.Length, attachmentPtr, destroyTexture);
			}

			/// <summary>
			/// Allocate transient MRT frame buffer from texture handles (simple). It's valid until
			/// `bgfx::frame` is called, and freed by bgfx (never destroyed). Attachments can be
			/// transient textures (`bgfx::allocTransientTexture2D`) allocated this frame, or textures;
			/// textures are never destroyed with it.
			/// </summary>
			///
			/// <param name="num">Number of texture handles.</param>
			/// <param name="handles">Texture attachments.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_frame_buffer_from_handles", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe FrameBufferHandle alloc_transient_frame_buffer_from_handles(byte num, TextureHandle* handles);

			/// <summary>
			/// Allocate transient MRT frame buffer from texture handles (simple). It's valid until
			/// `bgfx::frame` is called, and freed by bgfx (never destroyed). Attachments can be
			/// transient textures (`bgfx::allocTransientTexture2D`) allocated this frame, or textures;
			/// textures are never destroyed with it.
			/// </summary>
			///
			/// <param name="handles">Texture attachments.</param>
			///
			public static unsafe FrameBufferHandle alloc_transient_frame_buffer_from_handles(ReadOnlySpan<TextureHandle> handles)
			{
				fixed (TextureHandle* handlesPtr = handles)
					return alloc_transient_frame_buffer_from_handles((byte)handles.Length, handlesPtr);
			}

			/// <summary>
			/// Allocate transient MRT frame buffer from texture handles with specific layer and mip
			/// level. It's valid until `bgfx::frame` is called, and freed by bgfx (never destroyed).
			/// Attachments can be transient textures (`bgfx::allocTransientTexture2D`) allocated this
			/// frame, or textures; textures are never destroyed with it.
			/// </summary>
			///
			/// <param name="num">Number of attachments.</param>
			/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transient_frame_buffer_from_attachment", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe FrameBufferHandle alloc_transient_frame_buffer_from_attachment(byte num, Attachment* attachment);

			/// <summary>
			/// Allocate transient MRT frame buffer from texture handles with specific layer and mip
			/// level. It's valid until `bgfx::frame` is called, and freed by bgfx (never destroyed).
			/// Attachments can be transient textures (`bgfx::allocTransientTexture2D`) allocated this
			/// frame, or textures; textures are never destroyed with it.
			/// </summary>
			///
			/// <param name="attachment">Attachment texture info. See: `bgfx::Attachment`.</param>
			///
			public static unsafe FrameBufferHandle alloc_transient_frame_buffer_from_attachment(ReadOnlySpan<Attachment> attachment)
			{
				fixed (Attachment* attachmentPtr = attachment)
					return alloc_transient_frame_buffer_from_attachment((byte)attachment.Length, attachmentPtr);
			}

			/// <summary>
			/// Create a frame buffer for a window, from a full swap chain description.
			///
			/// @remarks
			///   Frame buffer cannot be used for sampling.
			///
			/// @attention Availability depends on: `BGFX_CAPS_SWAP_CHAIN`.
			///
			/// </summary>
			///
			/// <param name="desc">Swap chain description. See: `bgfx::SwapChain`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_frame_buffer_from_swap_chain", CallingConvention = CallingConvention.Cdecl)]
			public static extern FrameBufferHandle create_frame_buffer_from_swap_chain(in SwapChain desc);

			/// <summary>
			/// Create a frame buffer for a window, from a full swap chain description.
			///
			/// @remarks
			///   Frame buffer cannot be used for sampling.
			///
			/// @attention Availability depends on: `BGFX_CAPS_SWAP_CHAIN`.
			///
			/// </summary>
			///
			/// <param name="desc">Swap chain description. See: `bgfx::SwapChain`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_frame_buffer_from_swap_chain", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe FrameBufferHandle create_frame_buffer_from_swap_chain(SwapChain* desc);

			/// <summary>
			/// Change a swap chain's size, format or per-surface flags, in place.
			///
			/// The frame buffer handle stays valid, so nothing that refers to it has to be
			/// rebuilt. Pass `BGFX_INVALID_HANDLE` to address the window bgfx was
			/// initialized with.
			///
			/// @attention Availability depends on: `BGFX_CAPS_SWAP_CHAIN`.
			///
			/// </summary>
			///
			/// <param name="handle">Window frame buffer handle. The window bgfx was initialized with is not addressed here; it is `bgfx::reset`'s swap chain.</param>
			/// <param name="desc">Swap chain description. See: `bgfx::SwapChain`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_update_swap_chain", CallingConvention = CallingConvention.Cdecl)]
			public static extern void update_swap_chain(FrameBufferHandle handle, in SwapChain desc);

			/// <summary>
			/// Change a swap chain's size, format or per-surface flags, in place.
			///
			/// The frame buffer handle stays valid, so nothing that refers to it has to be
			/// rebuilt. Pass `BGFX_INVALID_HANDLE` to address the window bgfx was
			/// initialized with.
			///
			/// @attention Availability depends on: `BGFX_CAPS_SWAP_CHAIN`.
			///
			/// </summary>
			///
			/// <param name="handle">Window frame buffer handle. The window bgfx was initialized with is not addressed here; it is `bgfx::reset`'s swap chain.</param>
			/// <param name="desc">Swap chain description. See: `bgfx::SwapChain`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_update_swap_chain", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void update_swap_chain(FrameBufferHandle handle, SwapChain* desc);

			/// <summary>
			/// Set frame buffer debug name.
			/// </summary>
			///
			/// <param name="handle">Frame buffer handle.</param>
			/// <param name="name">Frame buffer name.</param>
			/// <param name="len">Frame buffer name length (if length is INT32_MAX, it's expected that name is zero terminated string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_frame_buffer_name", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_frame_buffer_name(FrameBufferHandle handle, [MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Obtain texture handle of frame buffer attachment.
			/// </summary>
			///
			/// <param name="handle">Frame buffer handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern TextureHandle get_texture(FrameBufferHandle handle, byte attachment);

			/// <summary>
			/// Destroy frame buffer.
			/// </summary>
			///
			/// <param name="handle">Frame buffer handle.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_frame_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_frame_buffer(FrameBufferHandle handle);

			/// <summary>
			/// Create shader uniform parameter.
			///
			/// @remarks
			///   1. Uniform names are unique. It's valid to call `bgfx::createUniform`
			///      multiple times with the same uniform name. The library will always
			///      return the same handle, but the handle reference count will be
			///      incremented. This means that the same number of `bgfx::destroyUniform`
			///      must be called to properly destroy the uniform.
			///
			///   2. Predefined uniforms (declared in `bgfx_shader.sh`):
			///      - `u_viewRect vec4(x, y, width, height)` - view rectangle for current
			///        view, in pixels.
			///      - `u_viewTexel vec4(1.0/width, 1.0/height, undef, undef)` - inverse
			///        width and height
			///      - `u_view mat4` - view matrix
			///      - `u_invView mat4` - inverted view matrix
			///      - `u_proj mat4` - projection matrix
			///      - `u_invProj mat4` - inverted projection matrix
			///      - `u_viewProj mat4` - concatenated view projection matrix
			///      - `u_invViewProj mat4` - concatenated inverted view projection matrix
			///      - `u_model mat4[BGFX_CONFIG_MAX_BONES]` - array of model matrices.
			///      - `u_modelView mat4` - concatenated model view matrix, only first
			///        model matrix from array is used.
			///      - `u_invModelView mat4` - inverted concatenated model view matrix.
			///      - `u_modelViewProj mat4` - concatenated model view projection matrix.
			///      - `u_alphaRef float` - alpha reference value for alpha test.
			///
			/// </summary>
			///
			/// <param name="name">Uniform name in shader.</param>
			/// <param name="type">Type of uniform (See: `bgfx::UniformType`).</param>
			/// <param name="num">Number of elements in array.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_uniform", CallingConvention = CallingConvention.Cdecl)]
			public static extern UniformHandle create_uniform([MarshalAs(LPUTF8Str)] string name, UniformType type, ushort num);

			/// <summary>
			/// Create shader uniform parameter.
			///
			/// @remarks
			///   1. Uniform names are unique. It's valid to call `bgfx::createUniform`
			///      multiple times with the same uniform name. The library will always
			///      return the same handle, but the handle reference count will be
			///      incremented. This means that the same number of `bgfx::destroyUniform`
			///      must be called to properly destroy the uniform.
			///
			///   2. Predefined uniforms (declared in `bgfx_shader.sh`):
			///      - `u_viewRect vec4(x, y, width, height)` - view rectangle for current
			///        view, in pixels.
			///      - `u_viewTexel vec4(1.0/width, 1.0/height, undef, undef)` - inverse
			///        width and height
			///      - `u_view mat4` - view matrix
			///      - `u_invView mat4` - inverted view matrix
			///      - `u_proj mat4` - projection matrix
			///      - `u_invProj mat4` - inverted projection matrix
			///      - `u_viewProj mat4` - concatenated view projection matrix
			///      - `u_invViewProj mat4` - concatenated inverted view projection matrix
			///      - `u_model mat4[BGFX_CONFIG_MAX_BONES]` - array of model matrices.
			///      - `u_modelView mat4` - concatenated model view matrix, only first
			///        model matrix from array is used.
			///      - `u_invModelView mat4` - inverted concatenated model view matrix.
			///      - `u_modelViewProj mat4` - concatenated model view projection matrix.
			///      - `u_alphaRef float` - alpha reference value for alpha test.
			///
			/// </summary>
			///
			/// <param name="name">Uniform name in shader.</param>
			/// <param name="freq">Uniform change frequency (See: `bgfx::UniformFreq`).</param>
			/// <param name="type">Type of uniform (See: `bgfx::UniformType`).</param>
			/// <param name="num">Number of elements in array.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_uniform_with_freq", CallingConvention = CallingConvention.Cdecl)]
			public static extern UniformHandle create_uniform_with_freq([MarshalAs(LPUTF8Str)] string name, UniformFreq freq, UniformType type, ushort num);

			/// <summary>
			/// Retrieve uniform info.
			/// </summary>
			///
			/// <param name="handle">Handle to uniform object.</param>
			/// <param name="info">Uniform info.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_uniform_info", CallingConvention = CallingConvention.Cdecl)]
			public static extern void get_uniform_info(UniformHandle handle, out UniformInfo info);

			/// <summary>
			/// Retrieve uniform info.
			/// </summary>
			///
			/// <param name="handle">Handle to uniform object.</param>
			/// <param name="info">Uniform info.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_uniform_info", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void get_uniform_info(UniformHandle handle, UniformInfo* info);

			/// <summary>
			/// Destroy shader uniform parameter.
			/// </summary>
			///
			/// <param name="handle">Handle to uniform object.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_uniform", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_uniform(UniformHandle handle);

			/// <summary>
			/// Create occlusion query. Occlusion queries allow the GPU to determine
			/// if any pixels passed the depth test.
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_create_occlusion_query", CallingConvention = CallingConvention.Cdecl)]
			public static extern OcclusionQueryHandle create_occlusion_query();

			/// <summary>
			/// Retrieve occlusion query result from previous frame.
			/// </summary>
			///
			/// <param name="handle">Handle to occlusion query object.</param>
			/// <param name="result">Number of pixels that passed test. This argument can be `NULL` if result of occlusion query is not needed.</param>
			///
			/// <remarks>Never passes NULL for <c>result</c>. Use the overload without <c>result</c> to pass NULL.</remarks>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_result", CallingConvention = CallingConvention.Cdecl)]
			public static extern OcclusionQueryResult get_result(OcclusionQueryHandle handle, out int result);

			/// <summary>
			/// Retrieve occlusion query result from previous frame.
			/// </summary>
			///
			/// <param name="handle">Handle to occlusion query object.</param>
			/// <param name="result">Number of pixels that passed test. This argument can be `NULL` if result of occlusion query is not needed.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_result", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe OcclusionQueryResult get_result(OcclusionQueryHandle handle, int* result);

			/// <summary>
			/// Retrieve occlusion query result from previous frame.
			/// </summary>
			///
			/// <param name="handle">Handle to occlusion query object.</param>
			///
			/// <remarks>Passes NULL for <c>result</c>.</remarks>
			///
			public static unsafe OcclusionQueryResult get_result(OcclusionQueryHandle handle)
			{
				return get_result(handle, null);
			}

			/// <summary>
			/// Destroy occlusion query.
			/// </summary>
			///
			/// <param name="handle">Handle to occlusion query object.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_destroy_occlusion_query", CallingConvention = CallingConvention.Cdecl)]
			public static extern void destroy_occlusion_query(OcclusionQueryHandle handle);

			/// <summary>
			/// Set palette color value.
			/// </summary>
			///
			/// <param name="index">Index into palette.</param>
			/// <param name="rgba">RGBA floating point values.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_palette_color", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_palette_color(byte index, float* rgba);

			/// <summary>
			/// Set palette color value.
			/// </summary>
			///
			/// <param name="index">Index into palette.</param>
			/// <param name="rgba">RGBA floating point values.</param>
			///
			public static unsafe void set_palette_color(byte index, ReadOnlySpan<float> rgba)
			{
				if (rgba.Length < 4) throw new ArgumentException("Needs at least 4 elements.", nameof(rgba));
				fixed (float* rgbaPtr = rgba)
					set_palette_color(index, rgbaPtr);
			}

			/// <summary>
			/// Set palette color value.
			/// </summary>
			///
			/// <param name="index">Index into palette.</param>
			/// <param name="r">Red value (RGBA floating point values)</param>
			/// <param name="g">Green value (RGBA floating point values)</param>
			/// <param name="b">Blue value (RGBA floating point values)</param>
			/// <param name="a">Alpha value (RGBA floating point values)</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_palette_color_rgba32f", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_palette_color_rgba32f(byte index, float r, float g, float b, float a);

			/// <summary>
			/// Set palette color value.
			/// </summary>
			///
			/// <param name="index">Index into palette.</param>
			/// <param name="rgba">Packed 32-bit RGBA value.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_palette_color_rgba8", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_palette_color_rgba8(byte index, uint rgba);

			/// <summary>
			/// Set view name.
			///
			/// @remarks
			///   This is debug only feature.
			///
			///   In graphics debugger view name will appear as:
			///
			///       "nnnnc &lt;view name&gt;"
			///        ^   ^ ^
			///        |   +--- compute (C)
			///        +------- view id
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="name">View name.</param>
			/// <param name="len">View name length (if length is INT32_MAX, it's expected that name is zero terminated string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_name", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_name(ushort id, [MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Set view rectangle. Draw primitive outside view will be clipped.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="x">Position x from the left corner of the window. Can be negative to place view origin outside of the window.</param>
			/// <param name="y">Position y from the top corner of the window. Can be negative to place view origin outside of the window.</param>
			/// <param name="width">Width of view port region.</param>
			/// <param name="height">Height of view port region.</param>
			/// <param name="minDepth">Viewport minimum depth (maps clip-space z=0).</param>
			/// <param name="maxDepth">Viewport maximum depth (maps clip-space z=1).</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_rect", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_rect(ushort id, short x, short y, ushort width, ushort height, float minDepth, float maxDepth);

			/// <summary>
			/// Set view rectangle. Draw primitive outside view will be clipped.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="x">Position x from the left corner of the window. Can be negative to place view origin outside of the window.</param>
			/// <param name="y">Position y from the top corner of the window. Can be negative to place view origin outside of the window.</param>
			/// <param name="ratio">Width and height will be set in respect to back-buffer size. See: `BackbufferRatio::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_rect_ratio", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_rect_ratio(ushort id, short x, short y, BackbufferRatio ratio);

			/// <summary>
			/// Set view scissor. Draw primitive outside view will be clipped. When
			/// x, y, width and height are set to 0, scissor will be disabled.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="x">Position x from the left corner of the window.</param>
			/// <param name="y">Position y from the top corner of the window.</param>
			/// <param name="width">Width of view scissor region.</param>
			/// <param name="height">Height of view scissor region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_scissor", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_scissor(ushort id, ushort x, ushort y, ushort width, ushort height);

			/// <summary>
			/// Set view depth bias. Applies to all draws in the view unless overridden per-draw
			/// with `bgfx::setDepthControl`.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="constant">Constant depth bias.</param>
			/// <param name="slopeScale">Slope-scaled depth bias.</param>
			/// <param name="clamp">Depth bias clamp.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_depth_bias", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_depth_bias(ushort id, int constant, float slopeScale, float clamp);

			/// <summary>
			/// Set view multisample coverage mask. Combined with the per-draw mask set by
			/// `bgfx::setSampleMask`, so a draw can narrow the view's mask but not widen it.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="mask">Sample coverage mask.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_sample_mask", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_sample_mask(ushort id, uint mask);

			/// <summary>
			/// Set view clear flags.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="flags">Clear flags. Use `BGFX_CLEAR_NONE` to remove any clear operation. See: `BGFX_CLEAR_*`.</param>
			/// <param name="rgba">Color clear value.</param>
			/// <param name="depth">Depth clear value.</param>
			/// <param name="stencil">Stencil clear value.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_clear", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_clear(ushort id, ushort flags, uint rgba, float depth, byte stencil);

			/// <summary>
			/// Set view clear flags with different clear color for each
			/// frame buffer texture. `bgfx::setPaletteColor` must be used to set up a
			/// clear color palette. Frame buffer attachment with palette index set to
			/// `UINT8_MAX` is not cleared.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="flags">Clear flags. Use `BGFX_CLEAR_NONE` to remove any clear operation. See: `BGFX_CLEAR_*`.</param>
			/// <param name="depth">Depth clear value.</param>
			/// <param name="stencil">Stencil clear value.</param>
			/// <param name="c0">Palette index for frame buffer attachment 0.</param>
			/// <param name="c1">Palette index for frame buffer attachment 1.</param>
			/// <param name="c2">Palette index for frame buffer attachment 2.</param>
			/// <param name="c3">Palette index for frame buffer attachment 3.</param>
			/// <param name="c4">Palette index for frame buffer attachment 4.</param>
			/// <param name="c5">Palette index for frame buffer attachment 5.</param>
			/// <param name="c6">Palette index for frame buffer attachment 6.</param>
			/// <param name="c7">Palette index for frame buffer attachment 7.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_clear_mrt", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_clear_mrt(ushort id, ushort flags, float depth, byte stencil, byte c0, byte c1, byte c2, byte c3, byte c4, byte c5, byte c6, byte c7);

			/// <summary>
			/// Set view sorting mode.
			///
			/// @remarks
			///   View mode must be set prior calling `bgfx::submit` for the view.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="mode">View sort mode. See `ViewMode::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_mode", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_mode(ushort id, ViewMode mode);

			/// <summary>
			/// Set view frame buffer.
			///
			/// @remarks
			///   Not persistent after `bgfx::reset` call.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="handle">Frame buffer handle. Passing `BGFX_INVALID_HANDLE` as frame buffer handle will draw primitives from this view into default back buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_frame_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_frame_buffer(ushort id, FrameBufferHandle handle);

			/// <summary>
			/// Set view's view matrix and projection matrix,
			/// all draw primitives in this view will use these two matrices.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="view">View matrix.</param>
			/// <param name="proj">Projection matrix.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_transform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_view_transform(ushort id, void* view, void* proj);

			/// <summary>
			/// Post submit view reordering. A view in `order` that currently renders
			/// outside the remapped range swaps places with the view it displaces, so the
			/// order stays a permutation of all view ids.
			/// </summary>
			///
			/// <param name="id">First view id.</param>
			/// <param name="num">Number of views to remap.</param>
			/// <param name="order">View remap id table. Passing `NULL` will reset view ids to default state.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_order", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_view_order(ushort id, ushort num, ushort* order);

			/// <summary>
			/// Post submit view reordering. A view in `order` that currently renders
			/// outside the remapped range swaps places with the view it displaces, so the
			/// order stays a permutation of all view ids.
			/// </summary>
			///
			/// <param name="id">First view id.</param>
			/// <param name="order">View remap id table. Passing `NULL` will reset view ids to default state.</param>
			///
			/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>order</c> to pass NULL.</remarks>
			///
			public static unsafe void set_view_order(ushort id, ReadOnlySpan<ushort> order)
			{
				fixed (ushort* orderPtr = order)
					set_view_order(id, (ushort)order.Length, orderPtr);
			}

			/// <summary>
			/// Post submit view reordering. A view in `order` that currently renders
			/// outside the remapped range swaps places with the view it displaces, so the
			/// order stays a permutation of all view ids.
			/// </summary>
			///
			/// <param name="id">First view id.</param>
			/// <param name="num">Number of views to remap.</param>
			///
			/// <remarks>Passes NULL for <c>order</c>.</remarks>
			///
			public static unsafe void set_view_order(ushort id, ushort num)
			{
				set_view_order(id, num, null);
			}

			/// <summary>
			/// Set view shading rate.
			///
			/// @attention Availability depends on: `BGFX_CAPS_VARIABLE_RATE_SHADING`.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="shadingRate">Shading rate.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_shading_rate", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_view_shading_rate(ushort id, ShadingRate shadingRate);

			/// <summary>
			/// Reset all view settings to default, including the view name.
			/// </summary>
			///
			/// <param name="id">id View id.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_reset_view", CallingConvention = CallingConvention.Cdecl)]
			public static extern void reset_view(ushort id);

			/// <summary>
			/// Begin submitting draw calls from thread. Obtains an encoder that can be
			/// used to submit draw calls, compute dispatches, and state changes.
			///
			/// In multithreaded mode (`BGFX_CONFIG_MULTITHREADED=1`), multiple threads
			/// can each obtain their own encoder and submit draw calls in parallel.
			/// Each encoder writes into its own uniform buffer, so there is no
			/// contention between threads. The maximum number of simultaneous encoders
			/// is configured via `Limits.maxEncoders` in `bgfx::Init` (default: 8).
			///
			/// When called from the API thread (the thread that called `bgfx::init`)
			/// with `forceNewEncoder` set to `false`, the default internal encoder
			/// (encoder 0) is returned. This is the same encoder used by the legacy
			/// non-encoder API (`bgfx::setState`, `bgfx::submit`, etc.). When called
			/// from a worker thread (or with `forceNewEncoder` set to `true`), a new
			/// encoder is allocated from the encoder pool.
			///
			/// @remarks
			///   The returned `Encoder` pointer is valid until `bgfx::end` is called
			///   with it. All encoders must be ended before `bgfx::frame` is called.
			///   If `bgfx::frame` is called while encoders are still active, it will
			///   wait for them to finish. Returns `NULL` if no encoder slots are
			///   available (all `maxEncoders` slots are in use).
			///   See also: `bgfx::end`, `bgfx::frame`.
			///
			/// </summary>
			///
			/// <param name="forceNewEncoder">Force allocation of a new encoder from the pool, even when called from the API thread.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_begin", CallingConvention = CallingConvention.Cdecl)]
			public static extern Encoder encoder_begin(bool forceNewEncoder);

			/// <summary>
			/// End submitting draw calls from thread. Returns the encoder obtained from
			/// `bgfx::begin` back to the encoder pool.
			///
			/// After this call the `Encoder` pointer is no longer valid and must not
			/// be used. The encoder's recorded draw calls and state changes are finalized
			/// and will be included in the next frame when `bgfx::frame` is called.
			///
			/// @remarks
			///   Must be called from the same thread that called `bgfx::begin` for
			///   this encoder. All encoders must be ended before `bgfx::frame` is
			///   called. The default encoder (encoder 0, used by the legacy API) is
			///   managed internally and does not need to be passed to `bgfx::end`;
			///   passing it is harmless but has no effect.
			///   See also: `bgfx::begin`, `bgfx::frame`.
			///
			/// </summary>
			///
			/// <param name="encoder">Encoder.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_end", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_end(Encoder encoder);

			/// <summary>
			/// Sets a debug marker. This allows you to group graphics calls together for easy browsing in
			/// graphics debugging tools.
			/// </summary>
			///
			/// <param name="name">Marker name.</param>
			/// <param name="len">Marker name length (if length is INT32_MAX, it's expected that name is zero terminated string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_marker", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_marker(Encoder @this, [MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Set render states for draw primitive.
			///
			/// @remarks
			///   1. To set up more complex states use:
			///      `BGFX_STATE_ALPHA_REF(_ref)`,
			///      `BGFX_STATE_POINT_SIZE(_size)`,
			///      `BGFX_STATE_BLEND_FUNC(_src, _dst)`,
			///      `BGFX_STATE_BLEND_FUNC_SEPARATE(_srcRGB, _dstRGB, _srcA, _dstA)`,
			///      `BGFX_STATE_BLEND_EQUATION(_equation)`,
			///      `BGFX_STATE_BLEND_EQUATION_SEPARATE(_equationRGB, _equationA)`
			///   2. `BGFX_STATE_BLEND_EQUATION_ADD` is set when no other blend
			///      equation is specified.
			///
			/// </summary>
			///
			/// <param name="state">State flags. Default state for primitive type is   triangles. See: `BGFX_STATE_DEFAULT`.   - `BGFX_STATE_DEPTH_TEST_*` - Depth test function.   - `BGFX_STATE_BLEND_*` - See remark 1 about BGFX_STATE_BLEND_FUNC.   - `BGFX_STATE_BLEND_EQUATION_*` - See remark 2.   - `BGFX_STATE_CULL_*` - Backface culling mode.   - `BGFX_STATE_WRITE_*` - Enable R, G, B, A or Z write.   - `BGFX_STATE_MSAA` - Enable hardware multisample antialiasing.   - `BGFX_STATE_PT_[TRISTRIP/LINES/POINTS]` - Primitive type.</param>
			/// <param name="rgba">Sets blend factor used by `BGFX_STATE_BLEND_FACTOR` and   `BGFX_STATE_BLEND_INV_FACTOR` blend modes.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_state", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_state(Encoder @this, ulong state, uint rgba);

			/// <summary>
			/// Set condition for rendering.
			/// </summary>
			///
			/// <param name="handle">Occlusion query handle.</param>
			/// <param name="visible">Render if occlusion query is visible.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_condition", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_condition(Encoder @this, OcclusionQueryHandle handle, bool visible);

			/// <summary>
			/// Set stencil test state.
			/// </summary>
			///
			/// <param name="fstencil">Front stencil state.</param>
			/// <param name="bstencil">Back stencil state. If back is set to `BGFX_STENCIL_NONE` fstencil is applied to both front and back facing primitives.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_stencil", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_stencil(Encoder @this, uint fstencil, uint bstencil);

			/// <summary>
			/// Set multisample coverage mask for draw primitive. Samples whose bit is clear
			/// in the mask are never written, regardless of the coverage the rasterizer
			/// computes. Only has an effect when rendering to a multisampled target.
			/// </summary>
			///
			/// <param name="mask">Sample coverage mask.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_sample_mask", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_sample_mask(Encoder @this, uint mask);

			/// <summary>
			/// Set scissor for draw primitive.
			///
			/// @remark
			///   To scissor for all primitives in view see `bgfx::setViewScissor`.
			///
			/// </summary>
			///
			/// <param name="x">Position x from the left corner of the window.</param>
			/// <param name="y">Position y from the top corner of the window.</param>
			/// <param name="width">Width of view scissor region.</param>
			/// <param name="height">Height of view scissor region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_scissor", CallingConvention = CallingConvention.Cdecl)]
			public static extern ushort encoder_set_scissor(Encoder @this, ushort x, ushort y, ushort width, ushort height);

			/// <summary>
			/// Set scissor from cache for draw primitive.
			///
			/// @remark
			///   To scissor for all primitives in view see `bgfx::setViewScissor`.
			///
			/// </summary>
			///
			/// <param name="cache">Index in scissor cache.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_scissor_cached", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_scissor_cached(Encoder @this, ushort cache);

			/// <summary>
			/// Set depth control (depth bias and depth clip) for draw primitive. Overrides the
			/// view depth bias for this draw.
			/// </summary>
			///
			/// <param name="constant">Constant depth bias.</param>
			/// <param name="slopeScale">Slope-scaled depth bias.</param>
			/// <param name="clamp">Depth bias clamp.</param>
			/// <param name="depthClamp">Disable depth clipping and clamp NDC depth to the [0,1] range instead.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_depth_control", CallingConvention = CallingConvention.Cdecl)]
			public static extern ushort encoder_set_depth_control(Encoder @this, int constant, float slopeScale, float clamp, bool depthClamp);

			/// <summary>
			/// Set depth control from depth-control cache for draw primitive.
			/// </summary>
			///
			/// <param name="cache">Index in depth control cache.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_depth_control_cached", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_depth_control_cached(Encoder @this, ushort cache);

			/// <summary>
			/// Set model matrix for draw primitive. If it is not called,
			/// the model will be rendered with an identity model matrix.
			/// </summary>
			///
			/// <param name="mtx">Pointer to first matrix in array.</param>
			/// <param name="num">Number of matrices in array.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint encoder_set_transform(Encoder @this, void* mtx, ushort num);

			/// <summary>
			///  Set model matrix from matrix cache for draw primitive.
			/// </summary>
			///
			/// <param name="cache">Index in matrix cache.</param>
			/// <param name="num">Number of matrices from cache.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transform_cached", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_transform_cached(Encoder @this, uint cache, ushort num);

			/// <summary>
			/// Reserve matrices in internal matrix cache.
			///
			/// @attention Pointer returned can be modified until `bgfx::frame` is called.
			///
			/// </summary>
			///
			/// <param name="transform">Pointer to `Transform` structure.</param>
			/// <param name="num">Number of matrices.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_alloc_transform", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint encoder_alloc_transform(Encoder @this, out Transform transform, ushort num);

			/// <summary>
			/// Reserve matrices in internal matrix cache.
			///
			/// @attention Pointer returned can be modified until `bgfx::frame` is called.
			///
			/// </summary>
			///
			/// <param name="transform">Pointer to `Transform` structure.</param>
			/// <param name="num">Number of matrices.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_alloc_transform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint encoder_alloc_transform(Encoder @this, Transform* transform, ushort num);

			/// <summary>
			/// Set shader uniform parameter for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Uniform.</param>
			/// <param name="value">Pointer to uniform data.</param>
			/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_uniform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_set_uniform(Encoder @this, UniformHandle handle, void* value, ushort num);

			/// <summary>
			/// Set shader uniform parameter by reference. Unlike `Encoder::setUniform`, the data
			/// is not copied immediately; the renderer reads it from `value` at frame render
			/// time. The pointer must remain valid and unchanged until the frame is rendered
			/// (up to two `bgfx::frame` calls with multithreaded submission).
			/// </summary>
			///
			/// <param name="handle">Uniform.</param>
			/// <param name="value">Pointer to uniform data. Must stay valid until the frame is rendered.</param>
			/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_uniform_ref", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_set_uniform_ref(Encoder @this, UniformHandle handle, void* value, ushort num);

			/// <summary>
			/// Set shader uniform parameter for view.
			///
			/// @attention Uniform must be created with `bgfx::UniformFreq::View` argument.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="handle">Uniform.</param>
			/// <param name="value">Pointer to uniform data.</param>
			/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_view_uniform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_view_uniform(ushort id, UniformHandle handle, void* value, ushort num);

			/// <summary>
			/// Set shader uniform parameter for frame.
			///
			/// @attention Uniform must be created with `bgfx::UniformFreq::Frame` argument.
			///
			/// </summary>
			///
			/// <param name="handle">Uniform.</param>
			/// <param name="value">Pointer to uniform data.</param>
			/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_frame_uniform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_frame_uniform(UniformHandle handle, void* value, ushort num);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_index_buffer(Encoder @this, IndexBufferHandle handle, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Dynamic index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_dynamic_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_dynamic_index_buffer(Encoder @this, DynamicIndexBufferHandle handle, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="tib">Transient index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transient_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_transient_index_buffer(Encoder @this, in TransientIndexBuffer tib, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="tib">Transient index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transient_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_set_transient_index_buffer(Encoder @this, TransientIndexBuffer* tib, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_vertex_buffer(Encoder @this, byte stream, VertexBufferHandle handle, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_vertex_buffer_with_layout(Encoder @this, byte stream, VertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Dynamic vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_dynamic_vertex_buffer(Encoder @this, byte stream, DynamicVertexBufferHandle handle, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Dynamic vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_dynamic_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_dynamic_vertex_buffer_with_layout(Encoder @this, byte stream, DynamicVertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_transient_vertex_buffer(Encoder @this, byte stream, in TransientVertexBuffer tvb, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_set_transient_vertex_buffer(Encoder @this, byte stream, TransientVertexBuffer* tvb, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transient_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_transient_vertex_buffer_with_layout(Encoder @this, byte stream, in TransientVertexBuffer tvb, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_transient_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_set_transient_vertex_buffer_with_layout(Encoder @this, byte stream, TransientVertexBuffer* tvb, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set number of vertices for auto generated vertices use in conjunction
			/// with gl_VertexID.
			///
			///
			/// </summary>
			///
			/// <param name="numVertices">Number of vertices.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_vertex_count", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_vertex_count(Encoder @this, uint numVertices);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="idb">Transient instance data buffer.</param>
			/// <param name="start">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_instance_data_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_instance_data_buffer(Encoder @this, in InstanceDataBuffer idb, uint start, uint num);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="idb">Transient instance data buffer.</param>
			/// <param name="start">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_instance_data_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_set_instance_data_buffer(Encoder @this, InstanceDataBuffer* idb, uint start, uint num);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Vertex buffer.</param>
			/// <param name="startVertex">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_instance_data_from_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_instance_data_from_vertex_buffer(Encoder @this, VertexBufferHandle handle, uint startVertex, uint num);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Dynamic vertex buffer.</param>
			/// <param name="startVertex">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_instance_data_from_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_instance_data_from_dynamic_vertex_buffer(Encoder @this, DynamicVertexBufferHandle handle, uint startVertex, uint num);

			/// <summary>
			/// Set number of instances for auto generated instances use in conjunction
			/// with gl_InstanceID.
			///
			///
			/// </summary>
			///
			/// <param name="numInstances">Number of instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_instance_count", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_instance_count(Encoder @this, uint numInstances);

			/// <summary>
			/// Set texture stage for draw primitive.
			/// </summary>
			///
			/// <param name="stage">Texture unit.</param>
			/// <param name="sampler">Program sampler.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_texture(Encoder @this, byte stage, UniformHandle sampler, TextureHandle handle, uint flags);

			/// <summary>
			/// Set texture stage for draw primitive, selecting a sub-range of the
			/// texture's array layers and mip levels.
			/// </summary>
			///
			/// <param name="stage">Texture unit.</param>
			/// <param name="sampler">Program sampler.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="firstLayer">First array layer.</param>
			/// <param name="numLayers">Number of array layers.</param>
			/// <param name="firstMip">First (most detailed) mip level.</param>
			/// <param name="numMips">Number of mip levels.</param>
			/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
			/// <param name="lodMin">Lowest (most detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`.</param>
			/// <param name="lodMax">Highest (least detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`. `UINT8_MAX` leaves it unclamped.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_texture_view", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_texture_view(Encoder @this, byte stage, UniformHandle sampler, TextureHandle handle, ushort firstLayer, ushort numLayers, byte firstMip, byte numMips, uint flags, byte lodMin, byte lodMax);

			/// <summary>
			/// Submit an empty primitive for rendering. Uniforms and draw state
			/// will be applied but no geometry will be submitted. Useful in cases
			/// when no other draw/compute primitive is submitted to view, but it's
			/// desired to execute clear view.
			///
			/// @remark
			///   These empty draw calls will sort before ordinary draw calls.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_touch", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_touch(Encoder @this, ushort id);

			/// <summary>
			/// Submit primitive for rendering.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_submit", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_submit(Encoder @this, ushort id, ProgramHandle program, uint depth, byte flags);

			/// <summary>
			/// Submit primitive with occlusion query for rendering.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="occlusionQuery">Occlusion query.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_submit_occlusion_query", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_submit_occlusion_query(Encoder @this, ushort id, ProgramHandle program, OcclusionQueryHandle occlusionQuery, uint depth, byte flags);

			/// <summary>
			/// Submit primitive for rendering with index and instance data info from
			/// indirect buffer.
			///
			/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT`.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="indirectHandle">Indirect buffer.</param>
			/// <param name="start">First element in indirect buffer.</param>
			/// <param name="num">Number of draws.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_submit_indirect", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_submit_indirect(Encoder @this, ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, uint num, uint depth, byte flags);

			/// <summary>
			/// Submit primitive for rendering with index and instance data info and
			/// draw count from indirect buffers.
			///
			/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT_COUNT`.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="indirectHandle">Indirect buffer.</param>
			/// <param name="start">First element in indirect buffer.</param>
			/// <param name="numHandle">Buffer for number of draws. Must be   created with `BGFX_BUFFER_INDEX32` and `BGFX_BUFFER_DRAW_INDIRECT`.</param>
			/// <param name="numIndex">Element in number buffer.</param>
			/// <param name="numMax">Max number of draws.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_submit_indirect_count", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_submit_indirect_count(Encoder @this, ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, IndexBufferHandle numHandle, uint numIndex, uint numMax, uint depth, byte flags);

			/// <summary>
			/// Set compute index buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Index buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_compute_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_compute_index_buffer(Encoder @this, byte stage, IndexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute vertex buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Vertex buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_compute_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_compute_vertex_buffer(Encoder @this, byte stage, VertexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute dynamic index buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Dynamic index buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_compute_dynamic_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_compute_dynamic_index_buffer(Encoder @this, byte stage, DynamicIndexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute dynamic vertex buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Dynamic vertex buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_compute_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_compute_dynamic_vertex_buffer(Encoder @this, byte stage, DynamicVertexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute indirect buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Indirect buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_compute_indirect_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_compute_indirect_buffer(Encoder @this, byte stage, IndirectBufferHandle handle, Access access);

			/// <summary>
			/// Set compute image from texture.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="access">Image access. See `Access::Enum`.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_image", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_image(Encoder @this, byte stage, TextureHandle handle, byte mip, Access access, TextureFormat format);

			/// <summary>
			/// Set compute image stage for draw primitive, selecting a sub-range of the
			/// texture's array layers and mip levels.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="firstLayer">First array layer.</param>
			/// <param name="numLayers">Number of array layers.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="access">Image access. See `Access::Enum`.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_set_image_view", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_set_image_view(Encoder @this, byte stage, TextureHandle handle, ushort firstLayer, ushort numLayers, byte mip, Access access, TextureFormat format);

			/// <summary>
			/// Dispatch compute.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Compute program.</param>
			/// <param name="numX">Number of groups X.</param>
			/// <param name="numY">Number of groups Y.</param>
			/// <param name="numZ">Number of groups Z.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_dispatch", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_dispatch(Encoder @this, ushort id, ProgramHandle program, uint numX, uint numY, uint numZ, byte flags);

			/// <summary>
			/// Dispatch compute indirect.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Compute program.</param>
			/// <param name="indirectHandle">Indirect buffer.</param>
			/// <param name="start">First element in indirect buffer.</param>
			/// <param name="num">Number of dispatches.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_dispatch_indirect", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_dispatch_indirect(Encoder @this, ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, uint num, byte flags);

			/// <summary>
			/// Discard previously set state for draw or compute call.
			/// </summary>
			///
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_discard", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_discard(Encoder @this, byte flags);

			/// <summary>
			/// Blit texture region between two textures.
			///
			/// @remarks
			///   The copy covers the region the two sides have in common: each side gives
			///   the origin it starts at, and the size is the smaller of the two extents.
			///   A zero `width`, `height` or `depth` extends to the rest of that mip.
			///
			///   Blit is performed on GPU, and it is ordered within the view. In views, all
			///   draw commands are executed after blit and compute commands.
			///
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// @attention A depth texture, or one created with `BGFX_TEXTURE_MSAA_SAMPLE`, can only
			///   be blitted whole: both sides start at the origin of mips of the same size, and
			///   the copy covers the whole mip.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_blit(Encoder @this, ushort id, in TextureRegion dst, in TextureRegion src);

			/// <summary>
			/// Blit texture region between two textures.
			///
			/// @remarks
			///   The copy covers the region the two sides have in common: each side gives
			///   the origin it starts at, and the size is the smaller of the two extents.
			///   A zero `width`, `height` or `depth` extends to the rest of that mip.
			///
			///   Blit is performed on GPU, and it is ordered within the view. In views, all
			///   draw commands are executed after blit and compute commands.
			///
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// @attention A depth texture, or one created with `BGFX_TEXTURE_MSAA_SAMPLE`, can only
			///   be blitted whole: both sides start at the origin of mips of the same size, and
			///   the copy covers the whole mip.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_blit(Encoder @this, ushort id, TextureRegion* dst, TextureRegion* src);

			/// <summary>
			/// Blit buffer region between two buffers.
			///
			/// @remarks
			///   The source region gives the number of bytes copied, and the destination
			///   region gives only the offset they land at. A zero `size` copies the rest of
			///   the source buffer. `rowPitch` and `slicePitch` are unused.
			///
			///   Buffer blit is performed on GPU, and it is ordered within the view, same as
			///   texture blit. In views, all draw commands are executed after blit and compute
			///   commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			/// @attention Source and destination buffer must be different.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_blit_buffer(Encoder @this, ushort id, in BufferRegion dst, in BufferRegion src);

			/// <summary>
			/// Blit buffer region between two buffers.
			///
			/// @remarks
			///   The source region gives the number of bytes copied, and the destination
			///   region gives only the offset they land at. A zero `size` copies the rest of
			///   the source buffer. `rowPitch` and `slicePitch` are unused.
			///
			///   Buffer blit is performed on GPU, and it is ordered within the view, same as
			///   texture blit. In views, all draw commands are executed after blit and compute
			///   commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			/// @attention Source and destination buffer must be different.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_blit_buffer(Encoder @this, ushort id, BufferRegion* dst, BufferRegion* src);

			/// <summary>
			/// Blit texture region into buffer.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` choose how the texels are laid out in the buffer, and 0 packs
			///   them tightly. `BufferRegion::init` fills in the layout the backend copies
			///   fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit_to_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_blit_to_buffer(Encoder @this, ushort id, in BufferRegion dst, in TextureRegion src);

			/// <summary>
			/// Blit texture region into buffer.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` choose how the texels are laid out in the buffer, and 0 packs
			///   them tightly. `BufferRegion::init` fills in the layout the backend copies
			///   fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit_to_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_blit_to_buffer(Encoder @this, ushort id, BufferRegion* dst, TextureRegion* src);

			/// <summary>
			/// Blit buffer contents into texture region.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` describe how the texels are laid out in the buffer, and 0 reads
			///   them tightly packed. `BufferRegion::init` fills in the layout the backend
			///   copies fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit_from_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void encoder_blit_from_buffer(Encoder @this, ushort id, in TextureRegion dst, in BufferRegion src);

			/// <summary>
			/// Blit buffer contents into texture region.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` describe how the texels are laid out in the buffer, and 0 reads
			///   them tightly packed. `BufferRegion::init` fills in the layout the backend
			///   copies fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_encoder_blit_from_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void encoder_blit_from_buffer(Encoder @this, ushort id, TextureRegion* dst, BufferRegion* src);

			/// <summary>
			/// Request screen shot of window back buffer.
			///
			/// @remarks
			///   `bgfx::CallbackI::screenShot` must be implemented.
			/// @attention Frame buffer handle must be created with OS' target native window handle.
			///
			/// </summary>
			///
			/// <param name="handle">Frame buffer handle. If handle is `BGFX_INVALID_HANDLE` request will be made for main window back buffer.</param>
			/// <param name="filePath">Will be passed to `bgfx::CallbackI::screenShot` callback. If the device is lost before the screenshot is taken, `bgfx::CallbackI::fatal` reports `Fatal::DeviceLost` in that frame and `screenShot` is not called for this request.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_request_screen_shot", CallingConvention = CallingConvention.Cdecl)]
			public static extern void request_screen_shot(FrameBufferHandle handle, [MarshalAs(LPUTF8Str)] string filePath);

			/// <summary>
			/// Render frame. Executes the actual GPU rendering work for one frame.
			///
			/// In the default **multithreaded** configuration, `bgfx::renderFrame` runs
			/// on the **render thread** while `bgfx::frame` runs on the **API thread**.
			/// Their interaction is as follows:
			///
			///   1. The render thread calls `bgfx::renderFrame`, which blocks waiting
			///      for the API thread to signal that a new frame is ready.
			///   2. On the API thread, `bgfx::frame` finishes building the frame,
			///      swaps internal submit/render buffers, and signals the render thread.
			///   3. `bgfx::renderFrame` wakes up, executes pre-render commands,
			///      submits GPU draw calls, executes post-render commands, flips the
			///      back buffer, then signals back to the API thread that rendering
			///      is complete.
			///   4. The API thread's next `bgfx::frame` call waits for this completion
			///      signal before swapping buffers again.
			///
			/// This double-buffered semaphore handshake allows the API thread and
			/// render thread to run in parallel, overlapping CPU frame building with
			/// GPU rendering.
			///
			/// @attention `bgfx::renderFrame` is a blocking call. It waits for
			///   `bgfx::frame` to be called from the API thread to process the frame.
			///   If a timeout value is passed, the call will return
			///   `RenderFrame::Timeout` even if `bgfx::frame` has not been called.
			///   A value of -1 (default) means wait indefinitely (up to
			///   `BGFX_CONFIG_API_SEMAPHORE_TIMEOUT`).
			///
			/// @warning This call should only be used on platforms that don't allow
			///   creating a separate rendering thread. If it is called before
			///   `bgfx::init`, the internal render thread won't be created by the
			///   `bgfx::init` call, and the user is responsible for calling
			///   `bgfx::renderFrame` on the render thread each frame. If both
			///   `bgfx::renderFrame` and `bgfx::init` are called from the same
			///   thread, bgfx operates in single-threaded mode and `bgfx::frame`
			///   will internally invoke `bgfx::renderFrame` automatically.
			///   See also: `bgfx::frame`.
			///
			/// </summary>
			///
			/// <param name="msecs">Timeout in milliseconds.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_render_frame", CallingConvention = CallingConvention.Cdecl)]
			public static extern RenderFrame render_frame(int msecs);

			/// <summary>
			/// Get internal data for interop.
			///
			/// @attention It's expected you understand some bgfx internals before you
			///   use this call.
			///
			/// @warning Must be called only on render thread.
			///
			/// </summary>
			///
			[DllImport(DllName, EntryPoint="bgfx_get_internal_data", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe InternalData* get_internal_data();

			/// <summary>
			/// Sets a debug marker. This allows you to group graphics calls together for easy browsing in
			/// graphics debugging tools.
			/// </summary>
			///
			/// <param name="name">Marker name.</param>
			/// <param name="len">Marker name length (if length is INT32_MAX, it's expected that name is zero terminated string.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_marker", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_marker([MarshalAs(LPUTF8Str)] string name, int len);

			/// <summary>
			/// Set render states for draw primitive.
			///
			/// @remarks
			///   1. To set up more complex states use:
			///      `BGFX_STATE_ALPHA_REF(_ref)`,
			///      `BGFX_STATE_POINT_SIZE(_size)`,
			///      `BGFX_STATE_BLEND_FUNC(_src, _dst)`,
			///      `BGFX_STATE_BLEND_FUNC_SEPARATE(_srcRGB, _dstRGB, _srcA, _dstA)`,
			///      `BGFX_STATE_BLEND_EQUATION(_equation)`,
			///      `BGFX_STATE_BLEND_EQUATION_SEPARATE(_equationRGB, _equationA)`
			///   2. `BGFX_STATE_BLEND_EQUATION_ADD` is set when no other blend
			///      equation is specified.
			///
			/// </summary>
			///
			/// <param name="state">State flags. Default state for primitive type is   triangles. See: `BGFX_STATE_DEFAULT`.   - `BGFX_STATE_DEPTH_TEST_*` - Depth test function.   - `BGFX_STATE_BLEND_*` - See remark 1 about BGFX_STATE_BLEND_FUNC.   - `BGFX_STATE_BLEND_EQUATION_*` - See remark 2.   - `BGFX_STATE_CULL_*` - Backface culling mode.   - `BGFX_STATE_WRITE_*` - Enable R, G, B, A or Z write.   - `BGFX_STATE_MSAA` - Enable hardware multisample antialiasing.   - `BGFX_STATE_PT_[TRISTRIP/LINES/POINTS]` - Primitive type.</param>
			/// <param name="rgba">Sets blend factor used by `BGFX_STATE_BLEND_FACTOR` and   `BGFX_STATE_BLEND_INV_FACTOR` blend modes.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_state", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_state(ulong state, uint rgba);

			/// <summary>
			/// Set condition for rendering.
			/// </summary>
			///
			/// <param name="handle">Occlusion query handle.</param>
			/// <param name="visible">Render if occlusion query is visible.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_condition", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_condition(OcclusionQueryHandle handle, bool visible);

			/// <summary>
			/// Set stencil test state.
			/// </summary>
			///
			/// <param name="fstencil">Front stencil state.</param>
			/// <param name="bstencil">Back stencil state. If back is set to `BGFX_STENCIL_NONE` fstencil is applied to both front and back facing primitives.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_stencil", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_stencil(uint fstencil, uint bstencil);

			/// <summary>
			/// Set multisample coverage mask for draw primitive. Samples whose bit is clear
			/// in the mask are never written, regardless of the coverage the rasterizer
			/// computes. Only has an effect when rendering to a multisampled target.
			/// </summary>
			///
			/// <param name="mask">Sample coverage mask.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_sample_mask", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_sample_mask(uint mask);

			/// <summary>
			/// Set scissor for draw primitive.
			///
			/// @remark
			///   To scissor for all primitives in view see `bgfx::setViewScissor`.
			///
			/// </summary>
			///
			/// <param name="x">Position x from the left corner of the window.</param>
			/// <param name="y">Position y from the top corner of the window.</param>
			/// <param name="width">Width of view scissor region.</param>
			/// <param name="height">Height of view scissor region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_scissor", CallingConvention = CallingConvention.Cdecl)]
			public static extern ushort set_scissor(ushort x, ushort y, ushort width, ushort height);

			/// <summary>
			/// Set scissor from cache for draw primitive.
			///
			/// @remark
			///   To scissor for all primitives in view see `bgfx::setViewScissor`.
			///
			/// </summary>
			///
			/// <param name="cache">Index in scissor cache.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_scissor_cached", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_scissor_cached(ushort cache);

			/// <summary>
			/// Set depth control (depth bias and depth clip) for draw primitive. Overrides the
			/// view depth bias for this draw.
			/// </summary>
			///
			/// <param name="constant">Constant depth bias.</param>
			/// <param name="slopeScale">Slope-scaled depth bias.</param>
			/// <param name="clamp">Depth bias clamp.</param>
			/// <param name="depthClamp">Disable depth clipping and clamp NDC depth to the [0,1] range instead.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_depth_control", CallingConvention = CallingConvention.Cdecl)]
			public static extern ushort set_depth_control(int constant, float slopeScale, float clamp, bool depthClamp);

			/// <summary>
			/// Set depth control from depth-control cache for draw primitive.
			/// </summary>
			///
			/// <param name="cache">Index in depth control cache.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_depth_control_cached", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_depth_control_cached(ushort cache);

			/// <summary>
			/// Set model matrix for draw primitive. If it is not called,
			/// the model will be rendered with an identity model matrix.
			/// </summary>
			///
			/// <param name="mtx">Pointer to first matrix in array.</param>
			/// <param name="num">Number of matrices in array.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint set_transform(void* mtx, ushort num);

			/// <summary>
			///  Set model matrix from matrix cache for draw primitive.
			/// </summary>
			///
			/// <param name="cache">Index in matrix cache.</param>
			/// <param name="num">Number of matrices from cache.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transform_cached", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_transform_cached(uint cache, ushort num);

			/// <summary>
			/// Reserve matrices in internal matrix cache.
			///
			/// @attention Pointer returned can be modified until `bgfx::frame` is called.
			///
			/// </summary>
			///
			/// <param name="transform">Pointer to `Transform` structure.</param>
			/// <param name="num">Number of matrices.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transform", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint alloc_transform(out Transform transform, ushort num);

			/// <summary>
			/// Reserve matrices in internal matrix cache.
			///
			/// @attention Pointer returned can be modified until `bgfx::frame` is called.
			///
			/// </summary>
			///
			/// <param name="transform">Pointer to `Transform` structure.</param>
			/// <param name="num">Number of matrices.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_alloc_transform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe uint alloc_transform(Transform* transform, ushort num);

			/// <summary>
			/// Set shader uniform parameter for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Uniform.</param>
			/// <param name="value">Pointer to uniform data.</param>
			/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_uniform", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_uniform(UniformHandle handle, void* value, ushort num);

			/// <summary>
			/// Set shader uniform parameter by reference. Unlike `bgfx::setUniform`, the data
			/// is not copied immediately; the renderer reads it from `value` at frame render
			/// time. The pointer must remain valid and unchanged until the frame is rendered
			/// (up to two `bgfx::frame` calls with multithreaded submission).
			/// </summary>
			///
			/// <param name="handle">Uniform.</param>
			/// <param name="value">Pointer to uniform data. Must stay valid until the frame is rendered.</param>
			/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_uniform_ref", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_uniform_ref(UniformHandle handle, void* value, ushort num);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_index_buffer(IndexBufferHandle handle, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Dynamic index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_dynamic_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_dynamic_index_buffer(DynamicIndexBufferHandle handle, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="tib">Transient index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transient_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_transient_index_buffer(in TransientIndexBuffer tib, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set index buffer for draw primitive.
			/// </summary>
			///
			/// <param name="tib">Transient index buffer.</param>
			/// <param name="firstIndex">First index to render.</param>
			/// <param name="numIndices">Number of indices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transient_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_transient_index_buffer(TransientIndexBuffer* tib, uint firstIndex, uint numIndices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_vertex_buffer(byte stream, VertexBufferHandle handle, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_vertex_buffer_with_layout(byte stream, VertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Dynamic vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_dynamic_vertex_buffer(byte stream, DynamicVertexBufferHandle handle, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="handle">Dynamic vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_dynamic_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_dynamic_vertex_buffer_with_layout(byte stream, DynamicVertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_transient_vertex_buffer(byte stream, in TransientVertexBuffer tvb, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transient_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_transient_vertex_buffer(byte stream, TransientVertexBuffer* tvb, uint startVertex, uint numVertices);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transient_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_transient_vertex_buffer_with_layout(byte stream, in TransientVertexBuffer tvb, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set vertex buffer for draw primitive.
			/// </summary>
			///
			/// <param name="stream">Vertex stream.</param>
			/// <param name="tvb">Transient vertex buffer.</param>
			/// <param name="startVertex">First vertex to render.</param>
			/// <param name="numVertices">Number of vertices to render.</param>
			/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_transient_vertex_buffer_with_layout", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_transient_vertex_buffer_with_layout(byte stream, TransientVertexBuffer* tvb, uint startVertex, uint numVertices, VertexLayoutHandle layoutHandle);

			/// <summary>
			/// Set number of vertices for auto generated vertices use in conjunction
			/// with gl_VertexID.
			///
			///
			/// </summary>
			///
			/// <param name="numVertices">Number of vertices.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_vertex_count", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_vertex_count(uint numVertices);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="idb">Transient instance data buffer.</param>
			/// <param name="start">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_instance_data_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_instance_data_buffer(in InstanceDataBuffer idb, uint start, uint num);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="idb">Transient instance data buffer.</param>
			/// <param name="start">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_instance_data_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void set_instance_data_buffer(InstanceDataBuffer* idb, uint start, uint num);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Vertex buffer.</param>
			/// <param name="startVertex">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_instance_data_from_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_instance_data_from_vertex_buffer(VertexBufferHandle handle, uint startVertex, uint num);

			/// <summary>
			/// Set instance data buffer for draw primitive.
			/// </summary>
			///
			/// <param name="handle">Dynamic vertex buffer.</param>
			/// <param name="startVertex">First instance data.</param>
			/// <param name="num">Number of data instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_instance_data_from_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_instance_data_from_dynamic_vertex_buffer(DynamicVertexBufferHandle handle, uint startVertex, uint num);

			/// <summary>
			/// Set number of instances for auto generated instances use in conjunction
			/// with gl_InstanceID.
			///
			///
			/// </summary>
			///
			/// <param name="numInstances">Number of instances.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_instance_count", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_instance_count(uint numInstances);

			/// <summary>
			/// Set texture stage for draw primitive.
			/// </summary>
			///
			/// <param name="stage">Texture unit.</param>
			/// <param name="sampler">Program sampler.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_texture", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_texture(byte stage, UniformHandle sampler, TextureHandle handle, uint flags);

			/// <summary>
			/// Set texture stage for draw primitive, selecting a sub-range of the
			/// texture's array layers and mip levels.
			/// </summary>
			///
			/// <param name="stage">Texture unit.</param>
			/// <param name="sampler">Program sampler.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="firstLayer">First array layer.</param>
			/// <param name="numLayers">Number of array layers.</param>
			/// <param name="firstMip">First (most detailed) mip level.</param>
			/// <param name="numMips">Number of mip levels.</param>
			/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
			/// <param name="lodMin">Lowest (most detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`.</param>
			/// <param name="lodMax">Highest (least detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`. `UINT8_MAX` leaves it unclamped.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_texture_view", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_texture_view(byte stage, UniformHandle sampler, TextureHandle handle, ushort firstLayer, ushort numLayers, byte firstMip, byte numMips, uint flags, byte lodMin, byte lodMax);

			/// <summary>
			/// Submit an empty primitive for rendering. Uniforms and draw state
			/// will be applied but no geometry will be submitted.
			///
			/// @remark
			///   These empty draw calls will sort before ordinary draw calls.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_touch", CallingConvention = CallingConvention.Cdecl)]
			public static extern void touch(ushort id);

			/// <summary>
			/// Submit primitive for rendering.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_submit", CallingConvention = CallingConvention.Cdecl)]
			public static extern void submit(ushort id, ProgramHandle program, uint depth, byte flags);

			/// <summary>
			/// Submit primitive with occlusion query for rendering.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="occlusionQuery">Occlusion query.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_submit_occlusion_query", CallingConvention = CallingConvention.Cdecl)]
			public static extern void submit_occlusion_query(ushort id, ProgramHandle program, OcclusionQueryHandle occlusionQuery, uint depth, byte flags);

			/// <summary>
			/// Submit primitive for rendering with index and instance data info from
			/// indirect buffer.
			///
			/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT`.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="indirectHandle">Indirect buffer.</param>
			/// <param name="start">First element in indirect buffer.</param>
			/// <param name="num">Number of draws.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_submit_indirect", CallingConvention = CallingConvention.Cdecl)]
			public static extern void submit_indirect(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, uint num, uint depth, byte flags);

			/// <summary>
			/// Submit primitive for rendering with index and instance data info and
			/// draw count from indirect buffers.
			///
			/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT_COUNT`.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Program.</param>
			/// <param name="indirectHandle">Indirect buffer.</param>
			/// <param name="start">First element in indirect buffer.</param>
			/// <param name="numHandle">Buffer for number of draws. Must be   created with `BGFX_BUFFER_INDEX32` and `BGFX_BUFFER_DRAW_INDIRECT`.</param>
			/// <param name="numIndex">Element in number buffer.</param>
			/// <param name="numMax">Max number of draws.</param>
			/// <param name="depth">Depth for sorting.</param>
			/// <param name="flags">Which states to discard for next draw. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_submit_indirect_count", CallingConvention = CallingConvention.Cdecl)]
			public static extern void submit_indirect_count(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, IndexBufferHandle numHandle, uint numIndex, uint numMax, uint depth, byte flags);

			/// <summary>
			/// Set compute index buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Index buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_compute_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_compute_index_buffer(byte stage, IndexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute vertex buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Vertex buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_compute_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_compute_vertex_buffer(byte stage, VertexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute dynamic index buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Dynamic index buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_compute_dynamic_index_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_compute_dynamic_index_buffer(byte stage, DynamicIndexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute dynamic vertex buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Dynamic vertex buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
			/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_compute_dynamic_vertex_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_compute_dynamic_vertex_buffer(byte stage, DynamicVertexBufferHandle handle, Access access, uint offset, uint size);

			/// <summary>
			/// Set compute indirect buffer.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Indirect buffer handle.</param>
			/// <param name="access">Buffer access. See `Access::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_compute_indirect_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_compute_indirect_buffer(byte stage, IndirectBufferHandle handle, Access access);

			/// <summary>
			/// Set compute image from texture.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="access">Image access. See `Access::Enum`.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_image", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_image(byte stage, TextureHandle handle, byte mip, Access access, TextureFormat format);

			/// <summary>
			/// Set compute image stage for draw primitive, selecting a sub-range of the
			/// texture's array layers and mip levels.
			/// </summary>
			///
			/// <param name="stage">Compute stage.</param>
			/// <param name="handle">Texture handle.</param>
			/// <param name="firstLayer">First array layer.</param>
			/// <param name="numLayers">Number of array layers.</param>
			/// <param name="mip">Mip level.</param>
			/// <param name="access">Image access. See `Access::Enum`.</param>
			/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_set_image_view", CallingConvention = CallingConvention.Cdecl)]
			public static extern void set_image_view(byte stage, TextureHandle handle, ushort firstLayer, ushort numLayers, byte mip, Access access, TextureFormat format);

			/// <summary>
			/// Dispatch compute.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Compute program.</param>
			/// <param name="numX">Number of groups X.</param>
			/// <param name="numY">Number of groups Y.</param>
			/// <param name="numZ">Number of groups Z.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_dispatch", CallingConvention = CallingConvention.Cdecl)]
			public static extern void dispatch(ushort id, ProgramHandle program, uint numX, uint numY, uint numZ, byte flags);

			/// <summary>
			/// Dispatch compute indirect.
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="program">Compute program.</param>
			/// <param name="indirectHandle">Indirect buffer.</param>
			/// <param name="start">First element in indirect buffer.</param>
			/// <param name="num">Number of dispatches.</param>
			/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_dispatch_indirect", CallingConvention = CallingConvention.Cdecl)]
			public static extern void dispatch_indirect(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, uint num, byte flags);

			/// <summary>
			/// Discard previously set state for draw or compute call.
			/// </summary>
			///
			/// <param name="flags">Draw/compute states to discard.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_discard", CallingConvention = CallingConvention.Cdecl)]
			public static extern void discard(byte flags);

			/// <summary>
			/// Blit texture region between two textures.
			///
			/// @remarks
			///   The copy covers the region the two sides have in common: each side gives
			///   the origin it starts at, and the size is the smaller of the two extents.
			///   A zero `width`, `height` or `depth` extends to the rest of that mip.
			///
			///   Blit is performed on GPU, and it is ordered within the view. In views, all
			///   draw commands are executed after blit and compute commands.
			///
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// @attention A depth texture, or one created with `BGFX_TEXTURE_MSAA_SAMPLE`, can only
			///   be blitted whole: both sides start at the origin of mips of the same size, and
			///   the copy covers the whole mip.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit", CallingConvention = CallingConvention.Cdecl)]
			public static extern void blit(ushort id, in TextureRegion dst, in TextureRegion src);

			/// <summary>
			/// Blit texture region between two textures.
			///
			/// @remarks
			///   The copy covers the region the two sides have in common: each side gives
			///   the origin it starts at, and the size is the smaller of the two extents.
			///   A zero `width`, `height` or `depth` extends to the rest of that mip.
			///
			///   Blit is performed on GPU, and it is ordered within the view. In views, all
			///   draw commands are executed after blit and compute commands.
			///
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// @attention A depth texture, or one created with `BGFX_TEXTURE_MSAA_SAMPLE`, can only
			///   be blitted whole: both sides start at the origin of mips of the same size, and
			///   the copy covers the whole mip.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void blit(ushort id, TextureRegion* dst, TextureRegion* src);

			/// <summary>
			/// Blit buffer region between two buffers.
			///
			/// @remarks
			///   The source region gives the number of bytes copied, and the destination
			///   region gives only the offset they land at. A zero `size` copies the rest of
			///   the source buffer. `rowPitch` and `slicePitch` are unused.
			///
			///   Buffer blit is performed on GPU, and it is ordered within the view, same as
			///   texture blit. In views, all draw commands are executed after blit and compute
			///   commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			/// @attention Source and destination buffer must be different.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void blit_buffer(ushort id, in BufferRegion dst, in BufferRegion src);

			/// <summary>
			/// Blit buffer region between two buffers.
			///
			/// @remarks
			///   The source region gives the number of bytes copied, and the destination
			///   region gives only the offset they land at. A zero `size` copies the rest of
			///   the source buffer. `rowPitch` and `slicePitch` are unused.
			///
			///   Buffer blit is performed on GPU, and it is ordered within the view, same as
			///   texture blit. In views, all draw commands are executed after blit and compute
			///   commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			/// @attention Source and destination buffer must be different.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void blit_buffer(ushort id, BufferRegion* dst, BufferRegion* src);

			/// <summary>
			/// Blit texture region into buffer.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` choose how the texels are laid out in the buffer, and 0 packs
			///   them tightly. `BufferRegion::init` fills in the layout the backend copies
			///   fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit_to_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void blit_to_buffer(ushort id, in BufferRegion dst, in TextureRegion src);

			/// <summary>
			/// Blit texture region into buffer.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` choose how the texels are laid out in the buffer, and 0 packs
			///   them tightly. `BufferRegion::init` fills in the layout the backend copies
			///   fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination buffer region.</param>
			/// <param name="src">Source texture region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit_to_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void blit_to_buffer(ushort id, BufferRegion* dst, TextureRegion* src);

			/// <summary>
			/// Blit buffer contents into texture region.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` describe how the texels are laid out in the buffer, and 0 reads
			///   them tightly packed. `BufferRegion::init` fills in the layout the backend
			///   copies fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit_from_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern void blit_from_buffer(ushort id, in TextureRegion dst, in BufferRegion src);

			/// <summary>
			/// Blit buffer contents into texture region.
			///
			/// @remarks
			///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
			///   `slicePitch` describe how the texels are laid out in the buffer, and 0 reads
			///   them tightly packed. `BufferRegion::init` fills in the layout the backend
			///   copies fastest, and bgfx repacks internally for any other layout.
			///
			///   Blit is performed on GPU, and it is ordered within the view, same as texture
			///   blit. In views, all draw commands are executed after blit and compute commands.
			///
			/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
			///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
			/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
			///
			/// </summary>
			///
			/// <param name="id">View id.</param>
			/// <param name="dst">Destination texture region.</param>
			/// <param name="src">Source buffer region.</param>
			///
			[DllImport(DllName, EntryPoint="bgfx_blit_from_buffer", CallingConvention = CallingConvention.Cdecl)]
			public static extern unsafe void blit_from_buffer(ushort id, TextureRegion* dst, BufferRegion* src);

		}
	}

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
	}

	public partial struct TextureRegion
	{
		/// <summary>
		/// Fill in the region of a plain 2D texture. `mip`, `z` and `depth` are left
		/// at zero, which addresses mip 0 of the only slice a 2D texture has.
		/// </summary>
		///
		/// <param name="handle">Texture handle.</param>
		/// <param name="x">X position of the region.</param>
		/// <param name="y">Y position of the region.</param>
		/// <param name="width">Width of the region. 0 uses the rest of the mip from `x`.</param>
		/// <param name="height">Height of the region. 0 uses the rest of the mip from `y`.</param>
		///
		public void Init(TextureHandle handle, ushort x = 0, ushort y = 0, ushort width = 0, ushort height = 0)
			=> bgfx.Native.texture_region_init(ref this, handle, x, y, width, height);
	}

	public partial struct BufferRegion
	{
		/// <summary>
		/// Fill `rowPitch`, `slicePitch` and `size` with the layout the backend copies
		/// fastest for `texture`, and round `offset` up to `Caps::Limits::blitOffsetAlign`.
		/// `handle` is left untouched, so `size` can be used to create the buffer the
		/// region will point at.
		/// </summary>
		///
		/// <param name="texture">Texture region the buffer is copied to or from.</param>
		///
		public void Init(in TextureRegion texture)
			=> bgfx.Native.buffer_region_init_texture(ref this, in texture);

		/// <summary>
		/// Fill in the region a blit between two buffers copies. `rowPitch` and
		/// `slicePitch` are left at zero, since neither end of such a blit is a
		/// texture.
		/// </summary>
		///
		/// <param name="handle">Buffer handle.</param>
		/// <param name="offset">Byte offset into the buffer.</param>
		/// <param name="size">Number of bytes. 0 uses the rest of the buffer.</param>
		///
		public void Init(BufferHandle handle, uint offset = 0, uint size = 0)
			=> bgfx.Native.buffer_region_init_buffer(ref this, handle, offset, size);
	}

	public partial struct Attachment
	{
		/// <summary>
		/// Init attachment.
		/// </summary>
		///
		/// <param name="handle">Render target texture handle.</param>
		/// <param name="access">Access. See `Access::Enum`.</param>
		/// <param name="layer">Cubemap side or depth layer/slice to use.</param>
		/// <param name="numLayers">Number of texture layer/slice(s) in array to use.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="flags">Attachment flags. See: `BGFX_ATTACHMENT_*`</param>
		///
		public void Init(TextureHandle handle, Access access = Access.Write, ushort layer = 0, ushort numLayers = 1, ushort mip = 0, AttachmentFlags flags = AttachmentFlags.AutoGenMips)
			=> bgfx.Native.attachment_init(ref this, handle, access, layer, numLayers, mip, (byte)flags);
	}

	public partial struct VertexLayout
	{
		/// <summary>
		/// Decode attribute.
		/// </summary>
		///
		/// <param name="attrib">Attribute semantics. See: `bgfx::Attrib`</param>
		/// <param name="num">Number of elements.</param>
		/// <param name="type">Element type.</param>
		/// <param name="normalized">Attribute is normalized.</param>
		/// <param name="asInt">Attribute is packed as int.</param>
		///
		public void Decode(Attrib attrib, out byte num, out AttribType type, out bool normalized, out bool asInt)
			=> bgfx.Native.vertex_layout_decode(in this, attrib, out num, out type, out normalized, out asInt);

		/// <summary>
		/// End VertexLayout.
		/// </summary>
		///
		public void End()
			=> bgfx.Native.vertex_layout_end(ref this);
	}

	public partial struct Init
	{
		/// <summary>
		/// Fill bgfx::Init struct with default values, before using it to initialize the library.
		/// </summary>
		public static Init Default
		{
			get
			{
				var value = new Init();
				bgfx.Native.init_ctor(ref value);
				return value;
			}
		}
	}

	public partial struct IndexBufferHandle
	{
		/// <summary>
		/// Set static index buffer debug name.
		/// </summary>
		///
		/// <param name="name">Static index buffer name.</param>
		///
		public void SetName(string name)
			=> bgfx.Native.set_index_buffer_name(this, name, int.MaxValue);

		/// <summary>
		/// Destroy static index buffer.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_index_buffer(this);
	}

	public partial struct VertexLayoutHandle
	{
		/// <summary>
		/// Destroy vertex layout.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_vertex_layout(this);
	}

	public partial struct VertexBufferHandle
	{
		/// <summary>
		/// Set static vertex buffer debug name.
		/// </summary>
		///
		/// <param name="name">Static vertex buffer name.</param>
		///
		public void SetName(string name)
			=> bgfx.Native.set_vertex_buffer_name(this, name, int.MaxValue);

		/// <summary>
		/// Destroy static vertex buffer.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_vertex_buffer(this);
	}

	public partial struct DynamicIndexBufferHandle
	{
		/// <summary>
		/// Update dynamic index buffer.
		/// </summary>
		///
		/// <param name="startIndex">Start index.</param>
		/// <param name="mem">Index buffer data.</param>
		///
		public unsafe void Update(uint startIndex, Memory* mem)
			=> bgfx.Native.update_dynamic_index_buffer(this, startIndex, mem);

		/// <summary>
		/// Update dynamic index buffer.
		/// </summary>
		///
		/// <param name="startIndex">Start index.</param>
		/// <param name="mem">Index buffer data.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public unsafe void Update<T>(uint startIndex, ReadOnlySpan<T> mem) where T : unmanaged
			=> bgfx.Native.update_dynamic_index_buffer(this, startIndex, bgfx.CopyOf(mem, nameof(mem)));

		/// <summary>
		/// Destroy dynamic index buffer.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_dynamic_index_buffer(this);
	}

	public partial struct DynamicVertexBufferHandle
	{
		/// <summary>
		/// Update dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="startVertex">Start vertex.</param>
		/// <param name="mem">Vertex buffer data.</param>
		///
		public unsafe void Update(uint startVertex, Memory* mem)
			=> bgfx.Native.update_dynamic_vertex_buffer(this, startVertex, mem);

		/// <summary>
		/// Update dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="startVertex">Start vertex.</param>
		/// <param name="mem">Vertex buffer data.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public unsafe void Update<T>(uint startVertex, ReadOnlySpan<T> mem) where T : unmanaged
			=> bgfx.Native.update_dynamic_vertex_buffer(this, startVertex, bgfx.CopyOf(mem, nameof(mem)));

		/// <summary>
		/// Destroy dynamic vertex buffer.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_dynamic_vertex_buffer(this);
	}

	public partial struct IndirectBufferHandle
	{
		/// <summary>
		/// Destroy draw indirect buffer.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_indirect_buffer(this);
	}

	public partial struct ShaderHandle
	{
		/// <summary>
		/// Returns the number of uniforms and uniform handles used inside a shader.
		///
		/// @remarks
		///   Only non-predefined uniforms are returned.
		///
		/// </summary>
		///
		/// <param name="uniforms">UniformHandle array where data will be stored.</param>
		///
		/// <returns>Number of uniforms used by shader.</returns>
		///
		/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>uniforms</c> to pass NULL.</remarks>
		///
		public ushort GetUniforms(Span<UniformHandle> uniforms)
			=> bgfx.Native.get_shader_uniforms(this, uniforms);

		/// <summary>
		/// Returns the number of uniforms and uniform handles used inside a shader.
		///
		/// @remarks
		///   Only non-predefined uniforms are returned.
		///
		/// </summary>
		///
		/// <param name="max">Maximum capacity of array.</param>
		///
		/// <returns>Number of uniforms used by shader.</returns>
		///
		/// <remarks>Passes NULL for <c>uniforms</c>.</remarks>
		///
		public ushort GetUniforms(ushort max = 0)
			=> bgfx.Native.get_shader_uniforms(this, max);

		/// <summary>
		/// Set shader debug name.
		/// </summary>
		///
		/// <param name="name">Shader name.</param>
		///
		public void SetName(string name)
			=> bgfx.Native.set_shader_name(this, name, int.MaxValue);

		/// <summary>
		/// Destroy shader.
		///
		/// @remark Once a shader program is created with handle,
		///   it is safe to destroy that shader.
		///
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_shader(this);
	}

	public partial struct ProgramHandle
	{
		/// <summary>
		/// Destroy program.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_program(this);
	}

	public partial struct TextureHandle
	{
		/// <summary>
		/// Update 2D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture2D` for more info.
		///
		/// </summary>
		///
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		public unsafe void Update2D(ushort layer, byte mip, ushort x, ushort y, ushort width, ushort height, Memory* mem, ushort pitch = ushort.MaxValue)
			=> bgfx.Native.update_texture_2d(this, layer, mip, x, y, width, height, mem, pitch);

		/// <summary>
		/// Update 2D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture2D` for more info.
		///
		/// </summary>
		///
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public unsafe void Update2D<T>(ushort layer, byte mip, ushort x, ushort y, ushort width, ushort height, ReadOnlySpan<T> mem, ushort pitch = ushort.MaxValue) where T : unmanaged
			=> bgfx.Native.update_texture_2d(this, layer, mip, x, y, width, height, bgfx.CopyOf(mem, nameof(mem)), pitch);

		/// <summary>
		/// Update 3D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture3D` for more info.
		///
		/// </summary>
		///
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="z">Z offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="depth">Depth of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		///
		public unsafe void Update3D(byte mip, ushort x, ushort y, ushort z, ushort width, ushort height, ushort depth, Memory* mem)
			=> bgfx.Native.update_texture_3d(this, mip, x, y, z, width, height, depth, mem);

		/// <summary>
		/// Update 3D texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTexture3D` for more info.
		///
		/// </summary>
		///
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="z">Z offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="depth">Depth of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public unsafe void Update3D<T>(byte mip, ushort x, ushort y, ushort z, ushort width, ushort height, ushort depth, ReadOnlySpan<T> mem) where T : unmanaged
			=> bgfx.Native.update_texture_3d(this, mip, x, y, z, width, height, depth, bgfx.CopyOf(mem, nameof(mem)));

		/// <summary>
		/// Update Cube texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTextureCube` for more info.
		///
		/// </summary>
		///
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="side">Cubemap side `BGFX_CUBE_MAP_&lt;POSITIVE or NEGATIVE&gt;_&lt;X, Y or Z&gt;`,   where 0 is +X, 1 is -X, 2 is +Y, 3 is -Y, 4 is +Z, and 5 is -Z.                  +----------+                  |-z       2|                  | ^  +y    |                  | |        |    Unfolded cube:                  | +----&gt;+x |       +----------+----------+----------+----------+       |+y       1|+y       4|+y       0|+y       5|       | ^  -x    | ^  +z    | ^  +x    | ^  -z    |       | |        | |        | |        | |        |       | +----&gt;+z | +----&gt;+x | +----&gt;-z | +----&gt;-x |       +----------+----------+----------+----------+                  |+z       3|                  | ^  -y    |                  | |        |                  | +----&gt;+x |                  +----------+</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		public unsafe void UpdateCube(ushort layer, CubeMap side, byte mip, ushort x, ushort y, ushort width, ushort height, Memory* mem, ushort pitch = ushort.MaxValue)
			=> bgfx.Native.update_texture_cube(this, layer, (byte)side, mip, x, y, width, height, mem, pitch);

		/// <summary>
		/// Update Cube texture.
		///
		/// @attention It's valid to update only mutable texture. See `bgfx::createTextureCube` for more info.
		///
		/// </summary>
		///
		/// <param name="layer">Layer in texture array.</param>
		/// <param name="side">Cubemap side `BGFX_CUBE_MAP_&lt;POSITIVE or NEGATIVE&gt;_&lt;X, Y or Z&gt;`,   where 0 is +X, 1 is -X, 2 is +Y, 3 is -Y, 4 is +Z, and 5 is -Z.                  +----------+                  |-z       2|                  | ^  +y    |                  | |        |    Unfolded cube:                  | +----&gt;+x |       +----------+----------+----------+----------+       |+y       1|+y       4|+y       0|+y       5|       | ^  -x    | ^  +z    | ^  +x    | ^  -z    |       | |        | |        | |        | |        |       | +----&gt;+z | +----&gt;+x | +----&gt;-z | +----&gt;-x |       +----------+----------+----------+----------+                  |+z       3|                  | ^  -y    |                  | |        |                  | +----&gt;+x |                  +----------+</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="x">X offset in texture.</param>
		/// <param name="y">Y offset in texture.</param>
		/// <param name="width">Width of texture block.</param>
		/// <param name="height">Height of texture block.</param>
		/// <param name="mem">Texture update data.</param>
		/// <param name="pitch">Pitch of input image (bytes). When pitch is set to UINT16_MAX, it will be calculated internally based on width.</param>
		///
		/// <typeparam name="T">What <c>mem</c> is a span of.</typeparam>
		///
		/// <remarks>Copies <c>mem</c> into memory bgfx owns, so the span only has to live as long as the call.</remarks>
		///
		public unsafe void UpdateCube<T>(ushort layer, CubeMap side, byte mip, ushort x, ushort y, ushort width, ushort height, ReadOnlySpan<T> mem, ushort pitch = ushort.MaxValue) where T : unmanaged
			=> bgfx.Native.update_texture_cube(this, layer, (byte)side, mip, x, y, width, height, bgfx.CopyOf(mem, nameof(mem)), pitch);

		/// <summary>
		/// Clear a texture subresource range to zero.
		///
		/// </summary>
		///
		/// <param name="mip">First mip level.</param>
		/// <param name="numMips">Number of mip levels.</param>
		/// <param name="layer">First array layer (or 3D depth slice base).</param>
		/// <param name="numLayers">Number of layers.</param>
		///
		public void Clear(byte mip = 0, byte numMips = byte.MaxValue, ushort layer = 0, ushort numLayers = ushort.MaxValue)
			=> bgfx.Native.clear_texture(this, mip, numMips, layer, numLayers);

		/// <summary>
		/// Set texture debug name.
		/// </summary>
		///
		/// <param name="name">Texture name.</param>
		///
		public void SetName(string name)
			=> bgfx.Native.set_texture_name(this, name, int.MaxValue);

		/// <summary>
		/// Returns texture direct access pointer.
		///
		/// @attention Availability depends on: `BGFX_CAPS_TEXTURE_DIRECT_ACCESS`. This feature
		///   is available on GPUs that have unified memory architecture (UMA) support.
		///
		/// </summary>
		///
		/// <returns>Pointer to texture memory. If returned pointer is `NULL` direct access is not available for this texture. If pointer is `UINTPTR_MAX` sentinel value it means texture is pending creation. Pointer returned can be cached and it will be valid until texture is destroyed.</returns>
		///
		public unsafe void* GetDirectAccessPtr()
			=> bgfx.Native.get_direct_access_ptr(this);

		/// <summary>
		/// Destroy texture.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_texture(this);
	}

	public partial struct FrameBufferHandle
	{
		/// <summary>
		/// Change a swap chain's size, format or per-surface flags, in place.
		///
		/// The frame buffer handle stays valid, so nothing that refers to it has to be
		/// rebuilt. Pass `BGFX_INVALID_HANDLE` to address the window bgfx was
		/// initialized with.
		///
		/// @attention Availability depends on: `BGFX_CAPS_SWAP_CHAIN`.
		///
		/// </summary>
		///
		/// <param name="desc">Swap chain description. See: `bgfx::SwapChain`.</param>
		///
		public void UpdateSwapChain(in SwapChain desc)
			=> bgfx.Native.update_swap_chain(this, in desc);

		/// <summary>
		/// Set frame buffer debug name.
		/// </summary>
		///
		/// <param name="name">Frame buffer name.</param>
		///
		public void SetName(string name)
			=> bgfx.Native.set_frame_buffer_name(this, name, int.MaxValue);

		/// <summary>
		/// Obtain texture handle of frame buffer attachment.
		/// </summary>
		///
		public TextureHandle GetTexture(byte attachment = 0)
			=> bgfx.Native.get_texture(this, attachment);

		/// <summary>
		/// Destroy frame buffer.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_frame_buffer(this);

		/// <summary>
		/// Request screen shot of window back buffer.
		///
		/// @remarks
		///   `bgfx::CallbackI::screenShot` must be implemented.
		/// @attention Frame buffer handle must be created with OS' target native window handle.
		///
		/// </summary>
		///
		/// <param name="filePath">Will be passed to `bgfx::CallbackI::screenShot` callback. If the device is lost before the screenshot is taken, `bgfx::CallbackI::fatal` reports `Fatal::DeviceLost` in that frame and `screenShot` is not called for this request.</param>
		///
		public void RequestScreenShot(string filePath)
			=> bgfx.Native.request_screen_shot(this, filePath);
	}

	public partial struct UniformHandle
	{
		/// <summary>
		/// Retrieve uniform info.
		/// </summary>
		///
		/// <param name="info">Uniform info.</param>
		///
		public void GetInfo(out UniformInfo info)
			=> bgfx.Native.get_uniform_info(this, out info);

		/// <summary>
		/// Destroy shader uniform parameter.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_uniform(this);
	}

	public partial struct OcclusionQueryHandle
	{
		/// <summary>
		/// Retrieve occlusion query result from previous frame.
		/// </summary>
		///
		/// <param name="result">Number of pixels that passed test. This argument can be `NULL` if result of occlusion query is not needed.</param>
		///
		/// <returns>Occlusion query result.</returns>
		///
		/// <remarks>Never passes NULL for <c>result</c>. Use the overload without <c>result</c> to pass NULL.</remarks>
		///
		public OcclusionQueryResult GetResult(out int result)
			=> bgfx.Native.get_result(this, out result);

		/// <summary>
		/// Retrieve occlusion query result from previous frame.
		/// </summary>
		///
		/// <returns>Occlusion query result.</returns>
		///
		/// <remarks>Passes NULL for <c>result</c>.</remarks>
		///
		public OcclusionQueryResult GetResult()
			=> bgfx.Native.get_result(this);

		/// <summary>
		/// Destroy occlusion query.
		/// </summary>
		///
		public void Destroy()
			=> bgfx.Native.destroy_occlusion_query(this);
	}

	public readonly partial struct View
	{
		/// <summary>
		/// Set view name.
		///
		/// @remarks
		///   This is debug only feature.
		///
		///   In graphics debugger view name will appear as:
		///
		///       "nnnnc &lt;view name&gt;"
		///        ^   ^ ^
		///        |   +--- compute (C)
		///        +------- view id
		///
		/// </summary>
		///
		/// <param name="name">View name.</param>
		///
		public void SetName(string name)
			=> bgfx.Native.set_view_name(Id, name, int.MaxValue);

		/// <summary>
		/// Set view rectangle. Draw primitive outside view will be clipped.
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="y">Position y from the top corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="width">Width of view port region.</param>
		/// <param name="height">Height of view port region.</param>
		/// <param name="minDepth">Viewport minimum depth (maps clip-space z=0).</param>
		/// <param name="maxDepth">Viewport maximum depth (maps clip-space z=1).</param>
		///
		public void SetRect(short x, short y, ushort width, ushort height, float minDepth = 0.0f, float maxDepth = 1.0f)
			=> bgfx.Native.set_view_rect(Id, x, y, width, height, minDepth, maxDepth);

		/// <summary>
		/// Set view rectangle. Draw primitive outside view will be clipped.
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="y">Position y from the top corner of the window. Can be negative to place view origin outside of the window.</param>
		/// <param name="ratio">Width and height will be set in respect to back-buffer size. See: `BackbufferRatio::Enum`.</param>
		///
		public void SetRect(short x, short y, BackbufferRatio ratio)
			=> bgfx.Native.set_view_rect_ratio(Id, x, y, ratio);

		/// <summary>
		/// Set view scissor. Draw primitive outside view will be clipped. When
		/// x, y, width and height are set to 0, scissor will be disabled.
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window.</param>
		/// <param name="y">Position y from the top corner of the window.</param>
		/// <param name="width">Width of view scissor region.</param>
		/// <param name="height">Height of view scissor region.</param>
		///
		public void SetScissor(ushort x = 0, ushort y = 0, ushort width = 0, ushort height = 0)
			=> bgfx.Native.set_view_scissor(Id, x, y, width, height);

		/// <summary>
		/// Set view depth bias. Applies to all draws in the view unless overridden per-draw
		/// with `bgfx::setDepthControl`.
		/// </summary>
		///
		/// <param name="constant">Constant depth bias.</param>
		/// <param name="slopeScale">Slope-scaled depth bias.</param>
		/// <param name="clamp">Depth bias clamp.</param>
		///
		public void SetDepthBias(int constant = 0, float slopeScale = 0.0f, float clamp = 0.0f)
			=> bgfx.Native.set_view_depth_bias(Id, constant, slopeScale, clamp);

		/// <summary>
		/// Set view multisample coverage mask. Combined with the per-draw mask set by
		/// `bgfx::setSampleMask`, so a draw can narrow the view's mask but not widen it.
		/// </summary>
		///
		/// <param name="mask">Sample coverage mask.</param>
		///
		public void SetSampleMask(uint mask = uint.MaxValue)
			=> bgfx.Native.set_view_sample_mask(Id, mask);

		/// <summary>
		/// Set view clear flags.
		/// </summary>
		///
		/// <param name="flags">Clear flags. Use `BGFX_CLEAR_NONE` to remove any clear operation. See: `BGFX_CLEAR_*`.</param>
		/// <param name="rgba">Color clear value.</param>
		/// <param name="depth">Depth clear value.</param>
		/// <param name="stencil">Stencil clear value.</param>
		///
		public void SetClear(ClearFlags flags, uint rgba = 0x000000ff, float depth = 1.0f, byte stencil = 0)
			=> bgfx.Native.set_view_clear(Id, (ushort)flags, rgba, depth, stencil);

		/// <summary>
		/// Set view clear flags with different clear color for each
		/// frame buffer texture. `bgfx::setPaletteColor` must be used to set up a
		/// clear color palette. Frame buffer attachment with palette index set to
		/// `UINT8_MAX` is not cleared.
		/// </summary>
		///
		/// <param name="flags">Clear flags. Use `BGFX_CLEAR_NONE` to remove any clear operation. See: `BGFX_CLEAR_*`.</param>
		/// <param name="depth">Depth clear value.</param>
		/// <param name="stencil">Stencil clear value.</param>
		/// <param name="c0">Palette index for frame buffer attachment 0.</param>
		/// <param name="c1">Palette index for frame buffer attachment 1.</param>
		/// <param name="c2">Palette index for frame buffer attachment 2.</param>
		/// <param name="c3">Palette index for frame buffer attachment 3.</param>
		/// <param name="c4">Palette index for frame buffer attachment 4.</param>
		/// <param name="c5">Palette index for frame buffer attachment 5.</param>
		/// <param name="c6">Palette index for frame buffer attachment 6.</param>
		/// <param name="c7">Palette index for frame buffer attachment 7.</param>
		///
		public void SetClear(ClearFlags flags, float depth, byte stencil, byte c0 = byte.MaxValue, byte c1 = byte.MaxValue, byte c2 = byte.MaxValue, byte c3 = byte.MaxValue, byte c4 = byte.MaxValue, byte c5 = byte.MaxValue, byte c6 = byte.MaxValue, byte c7 = byte.MaxValue)
			=> bgfx.Native.set_view_clear_mrt(Id, (ushort)flags, depth, stencil, c0, c1, c2, c3, c4, c5, c6, c7);

		/// <summary>
		/// Set view sorting mode.
		///
		/// @remarks
		///   View mode must be set prior calling `bgfx::submit` for the view.
		///
		/// </summary>
		///
		/// <param name="mode">View sort mode. See `ViewMode::Enum`.</param>
		///
		public void SetMode(ViewMode mode = ViewMode.Default)
			=> bgfx.Native.set_view_mode(Id, mode);

		/// <summary>
		/// Set view frame buffer.
		///
		/// @remarks
		///   Not persistent after `bgfx::reset` call.
		///
		/// </summary>
		///
		/// <param name="handle">Frame buffer handle. Passing `BGFX_INVALID_HANDLE` as frame buffer handle will draw primitives from this view into default back buffer.</param>
		///
		public void SetFrameBuffer(FrameBufferHandle handle)
			=> bgfx.Native.set_view_frame_buffer(Id, handle);

		/// <summary>
		/// Set view's view matrix and projection matrix,
		/// all draw primitives in this view will use these two matrices.
		/// </summary>
		///
		/// <param name="view">View matrix.</param>
		/// <param name="proj">Projection matrix.</param>
		///
		public unsafe void SetTransform(void* view, void* proj)
			=> bgfx.Native.set_view_transform(Id, view, proj);

		/// <summary>
		/// Post submit view reordering. A view in `order` that currently renders
		/// outside the remapped range swaps places with the view it displaces, so the
		/// order stays a permutation of all view ids.
		/// </summary>
		///
		/// <param name="order">View remap id table. Passing `NULL` will reset view ids to default state.</param>
		///
		/// <remarks>The span's length supplies the count, and always passes a buffer. Use the overload without <c>order</c> to pass NULL.</remarks>
		///
		public void SetOrder(ReadOnlySpan<ushort> order)
			=> bgfx.Native.set_view_order(Id, order);

		/// <summary>
		/// Post submit view reordering. A view in `order` that currently renders
		/// outside the remapped range swaps places with the view it displaces, so the
		/// order stays a permutation of all view ids.
		/// </summary>
		///
		/// <param name="num">Number of views to remap.</param>
		///
		/// <remarks>Passes NULL for <c>order</c>.</remarks>
		///
		public void SetOrder(ushort num = ushort.MaxValue)
			=> bgfx.Native.set_view_order(Id, num);

		/// <summary>
		/// Set view shading rate.
		///
		/// @attention Availability depends on: `BGFX_CAPS_VARIABLE_RATE_SHADING`.
		///
		/// </summary>
		///
		/// <param name="shadingRate">Shading rate.</param>
		///
		public void SetShadingRate(ShadingRate shadingRate = ShadingRate.Rate1x1)
			=> bgfx.Native.set_view_shading_rate(Id, shadingRate);

		/// <summary>
		/// Reset all view settings to default, including the view name.
		/// </summary>
		///
		public void Reset()
			=> bgfx.Native.reset_view(Id);
	}

	public partial struct Encoder
	{
		/// <summary>
		/// End submitting draw calls from thread. Returns the encoder obtained from
		/// `bgfx::begin` back to the encoder pool.
		///
		/// After this call the `Encoder` pointer is no longer valid and must not
		/// be used. The encoder's recorded draw calls and state changes are finalized
		/// and will be included in the next frame when `bgfx::frame` is called.
		///
		/// @remarks
		///   Must be called from the same thread that called `bgfx::begin` for
		///   this encoder. All encoders must be ended before `bgfx::frame` is
		///   called. The default encoder (encoder 0, used by the legacy API) is
		///   managed internally and does not need to be passed to `bgfx::end`;
		///   passing it is harmless but has no effect.
		///   See also: `bgfx::begin`, `bgfx::frame`.
		///
		/// </summary>
		///
		public void End()
			=> bgfx.Native.encoder_end(this);

		/// <summary>
		/// Sets a debug marker. This allows you to group graphics calls together for easy browsing in
		/// graphics debugging tools.
		/// </summary>
		///
		/// <param name="name">Marker name.</param>
		///
		public void SetMarker(string name)
			=> bgfx.Native.encoder_set_marker(this, name, int.MaxValue);

		/// <summary>
		/// Set render states for draw primitive.
		///
		/// @remarks
		///   1. To set up more complex states use:
		///      `BGFX_STATE_ALPHA_REF(_ref)`,
		///      `BGFX_STATE_POINT_SIZE(_size)`,
		///      `BGFX_STATE_BLEND_FUNC(_src, _dst)`,
		///      `BGFX_STATE_BLEND_FUNC_SEPARATE(_srcRGB, _dstRGB, _srcA, _dstA)`,
		///      `BGFX_STATE_BLEND_EQUATION(_equation)`,
		///      `BGFX_STATE_BLEND_EQUATION_SEPARATE(_equationRGB, _equationA)`
		///   2. `BGFX_STATE_BLEND_EQUATION_ADD` is set when no other blend
		///      equation is specified.
		///
		/// </summary>
		///
		/// <param name="state">State flags. Default state for primitive type is   triangles. See: `BGFX_STATE_DEFAULT`.   - `BGFX_STATE_DEPTH_TEST_*` - Depth test function.   - `BGFX_STATE_BLEND_*` - See remark 1 about BGFX_STATE_BLEND_FUNC.   - `BGFX_STATE_BLEND_EQUATION_*` - See remark 2.   - `BGFX_STATE_CULL_*` - Backface culling mode.   - `BGFX_STATE_WRITE_*` - Enable R, G, B, A or Z write.   - `BGFX_STATE_MSAA` - Enable hardware multisample antialiasing.   - `BGFX_STATE_PT_[TRISTRIP/LINES/POINTS]` - Primitive type.</param>
		/// <param name="rgba">Sets blend factor used by `BGFX_STATE_BLEND_FACTOR` and   `BGFX_STATE_BLEND_INV_FACTOR` blend modes.</param>
		///
		public void SetState(StateFlags state, uint rgba = 0)
			=> bgfx.Native.encoder_set_state(this, (ulong)state, rgba);

		/// <summary>
		/// Set condition for rendering.
		/// </summary>
		///
		/// <param name="handle">Occlusion query handle.</param>
		/// <param name="visible">Render if occlusion query is visible.</param>
		///
		public void SetCondition(OcclusionQueryHandle handle, bool visible)
			=> bgfx.Native.encoder_set_condition(this, handle, visible);

		/// <summary>
		/// Set stencil test state.
		/// </summary>
		///
		/// <param name="fstencil">Front stencil state.</param>
		/// <param name="bstencil">Back stencil state. If back is set to `BGFX_STENCIL_NONE` fstencil is applied to both front and back facing primitives.</param>
		///
		public void SetStencil(StencilFlags fstencil, StencilFlags bstencil = StencilFlags.None)
			=> bgfx.Native.encoder_set_stencil(this, (uint)fstencil, (uint)bstencil);

		/// <summary>
		/// Set multisample coverage mask for draw primitive. Samples whose bit is clear
		/// in the mask are never written, regardless of the coverage the rasterizer
		/// computes. Only has an effect when rendering to a multisampled target.
		/// </summary>
		///
		/// <param name="mask">Sample coverage mask.</param>
		///
		public void SetSampleMask(uint mask = uint.MaxValue)
			=> bgfx.Native.encoder_set_sample_mask(this, mask);

		/// <summary>
		/// Set scissor for draw primitive.
		///
		/// @remark
		///   To scissor for all primitives in view see `bgfx::setViewScissor`.
		///
		/// </summary>
		///
		/// <param name="x">Position x from the left corner of the window.</param>
		/// <param name="y">Position y from the top corner of the window.</param>
		/// <param name="width">Width of view scissor region.</param>
		/// <param name="height">Height of view scissor region.</param>
		///
		/// <returns>Scissor cache index.</returns>
		///
		public ushort SetScissor(ushort x, ushort y, ushort width, ushort height)
			=> bgfx.Native.encoder_set_scissor(this, x, y, width, height);

		/// <summary>
		/// Set scissor from cache for draw primitive.
		///
		/// @remark
		///   To scissor for all primitives in view see `bgfx::setViewScissor`.
		///
		/// </summary>
		///
		/// <param name="cache">Index in scissor cache.</param>
		///
		public void SetScissor(ushort cache = ushort.MaxValue)
			=> bgfx.Native.encoder_set_scissor_cached(this, cache);

		/// <summary>
		/// Set depth control (depth bias and depth clip) for draw primitive. Overrides the
		/// view depth bias for this draw.
		/// </summary>
		///
		/// <param name="constant">Constant depth bias.</param>
		/// <param name="slopeScale">Slope-scaled depth bias.</param>
		/// <param name="clamp">Depth bias clamp.</param>
		/// <param name="depthClamp">Disable depth clipping and clamp NDC depth to the [0,1] range instead.</param>
		///
		/// <returns>Depth control cache index.</returns>
		///
		public ushort SetDepthControl(int constant, float slopeScale, float clamp = 0.0f, bool depthClamp = false)
			=> bgfx.Native.encoder_set_depth_control(this, constant, slopeScale, clamp, depthClamp);

		/// <summary>
		/// Set depth control from depth-control cache for draw primitive.
		/// </summary>
		///
		/// <param name="cache">Index in depth control cache.</param>
		///
		public void SetDepthControl(ushort cache = ushort.MaxValue)
			=> bgfx.Native.encoder_set_depth_control_cached(this, cache);

		/// <summary>
		/// Set model matrix for draw primitive. If it is not called,
		/// the model will be rendered with an identity model matrix.
		/// </summary>
		///
		/// <param name="mtx">Pointer to first matrix in array.</param>
		/// <param name="num">Number of matrices in array.</param>
		///
		/// <returns>Index into matrix cache in case the same model matrix has to be used for other draw primitive call.</returns>
		///
		public unsafe uint SetTransform(void* mtx, ushort num = 1)
			=> bgfx.Native.encoder_set_transform(this, mtx, num);

		/// <summary>
		///  Set model matrix from matrix cache for draw primitive.
		/// </summary>
		///
		/// <param name="cache">Index in matrix cache.</param>
		/// <param name="num">Number of matrices from cache.</param>
		///
		public void SetTransform(uint cache, ushort num = 1)
			=> bgfx.Native.encoder_set_transform_cached(this, cache, num);

		/// <summary>
		/// Reserve matrices in internal matrix cache.
		///
		/// @attention Pointer returned can be modified until `bgfx::frame` is called.
		///
		/// </summary>
		///
		/// <param name="transform">Pointer to `Transform` structure.</param>
		/// <param name="num">Number of matrices.</param>
		///
		/// <returns>Index in matrix cache.</returns>
		///
		public uint AllocTransform(out Transform transform, ushort num)
			=> bgfx.Native.encoder_alloc_transform(this, out transform, num);

		/// <summary>
		/// Set shader uniform parameter for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Uniform.</param>
		/// <param name="value">Pointer to uniform data.</param>
		/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
		///
		public unsafe void SetUniform(UniformHandle handle, void* value, ushort num = 1)
			=> bgfx.Native.encoder_set_uniform(this, handle, value, num);

		/// <summary>
		/// Set shader uniform parameter by reference. Unlike `Encoder::setUniform`, the data
		/// is not copied immediately; the renderer reads it from `value` at frame render
		/// time. The pointer must remain valid and unchanged until the frame is rendered
		/// (up to two `bgfx::frame` calls with multithreaded submission).
		/// </summary>
		///
		/// <param name="handle">Uniform.</param>
		/// <param name="value">Pointer to uniform data. Must stay valid until the frame is rendered.</param>
		/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
		///
		public unsafe void SetUniformRef(UniformHandle handle, void* value, ushort num = ushort.MaxValue)
			=> bgfx.Native.encoder_set_uniform_ref(this, handle, value, num);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public void SetIndexBuffer(IndexBufferHandle handle, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.encoder_set_index_buffer(this, handle, firstIndex, numIndices);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Dynamic index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public void SetIndexBuffer(DynamicIndexBufferHandle handle, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.encoder_set_dynamic_index_buffer(this, handle, firstIndex, numIndices);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="tib">Transient index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public void SetIndexBuffer(in TransientIndexBuffer tib, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.encoder_set_transient_index_buffer(this, in tib, firstIndex, numIndices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		///
		public void SetVertexBuffer(byte stream, VertexBufferHandle handle, uint startVertex = 0, uint numVertices = uint.MaxValue)
			=> bgfx.Native.encoder_set_vertex_buffer(this, stream, handle, startVertex, numVertices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
		///
		public void SetVertexBuffer(byte stream, VertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle? layoutHandle = null)
			=> bgfx.Native.encoder_set_vertex_buffer_with_layout(this, stream, handle, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Dynamic vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		///
		public void SetVertexBuffer(byte stream, DynamicVertexBufferHandle handle, uint startVertex = 0, uint numVertices = uint.MaxValue)
			=> bgfx.Native.encoder_set_dynamic_vertex_buffer(this, stream, handle, startVertex, numVertices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="handle">Dynamic vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
		///
		public void SetVertexBuffer(byte stream, DynamicVertexBufferHandle handle, uint startVertex, uint numVertices, VertexLayoutHandle? layoutHandle = null)
			=> bgfx.Native.encoder_set_dynamic_vertex_buffer_with_layout(this, stream, handle, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="tvb">Transient vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		///
		public void SetVertexBuffer(byte stream, in TransientVertexBuffer tvb, uint startVertex = 0, uint numVertices = uint.MaxValue)
			=> bgfx.Native.encoder_set_transient_vertex_buffer(this, stream, in tvb, startVertex, numVertices);

		/// <summary>
		/// Set vertex buffer for draw primitive.
		/// </summary>
		///
		/// <param name="stream">Vertex stream.</param>
		/// <param name="tvb">Transient vertex buffer.</param>
		/// <param name="startVertex">First vertex to render.</param>
		/// <param name="numVertices">Number of vertices to render.</param>
		/// <param name="layoutHandle">Vertex layout for aliasing vertex buffer. If invalid handle is used, vertex layout used for creation of vertex buffer will be used.</param>
		///
		public void SetVertexBuffer(byte stream, in TransientVertexBuffer tvb, uint startVertex, uint numVertices, VertexLayoutHandle? layoutHandle = null)
			=> bgfx.Native.encoder_set_transient_vertex_buffer_with_layout(this, stream, in tvb, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

		/// <summary>
		/// Set number of vertices for auto generated vertices use in conjunction
		/// with gl_VertexID.
		///
		///
		/// </summary>
		///
		/// <param name="numVertices">Number of vertices.</param>
		///
		public void SetVertexCount(uint numVertices)
			=> bgfx.Native.encoder_set_vertex_count(this, numVertices);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="idb">Transient instance data buffer.</param>
		/// <param name="start">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public void SetInstanceDataBuffer(in InstanceDataBuffer idb, uint start = 0, uint num = uint.MaxValue)
			=> bgfx.Native.encoder_set_instance_data_buffer(this, in idb, start, num);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Vertex buffer.</param>
		/// <param name="startVertex">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public void SetInstanceDataBuffer(VertexBufferHandle handle, uint startVertex, uint num)
			=> bgfx.Native.encoder_set_instance_data_from_vertex_buffer(this, handle, startVertex, num);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Dynamic vertex buffer.</param>
		/// <param name="startVertex">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public void SetInstanceDataBuffer(DynamicVertexBufferHandle handle, uint startVertex, uint num)
			=> bgfx.Native.encoder_set_instance_data_from_dynamic_vertex_buffer(this, handle, startVertex, num);

		/// <summary>
		/// Set number of instances for auto generated instances use in conjunction
		/// with gl_InstanceID.
		///
		///
		/// </summary>
		///
		/// <param name="numInstances">Number of instances.</param>
		///
		public void SetInstanceCount(uint numInstances)
			=> bgfx.Native.encoder_set_instance_count(this, numInstances);

		/// <summary>
		/// Set texture stage for draw primitive.
		/// </summary>
		///
		/// <param name="stage">Texture unit.</param>
		/// <param name="sampler">Program sampler.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
		///
		public void SetTexture(byte stage, UniformHandle sampler, TextureHandle handle, SamplerFlags flags = (SamplerFlags)uint.MaxValue)
			=> bgfx.Native.encoder_set_texture(this, stage, sampler, handle, (uint)flags);

		/// <summary>
		/// Set texture stage for draw primitive, selecting a sub-range of the
		/// texture's array layers and mip levels.
		/// </summary>
		///
		/// <param name="stage">Texture unit.</param>
		/// <param name="sampler">Program sampler.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="firstLayer">First array layer.</param>
		/// <param name="numLayers">Number of array layers.</param>
		/// <param name="firstMip">First (most detailed) mip level.</param>
		/// <param name="numMips">Number of mip levels.</param>
		/// <param name="flags">Texture sampling mode. Default value UINT32_MAX uses   texture sampling settings from the texture.   - `BGFX_SAMPLER_[U/V/W]_[MIRROR/CLAMP]` - Mirror or clamp to edge wrap     mode.   - `BGFX_SAMPLER_[MIN/MAG/MIP]_[POINT/ANISOTROPIC]` - Point or anisotropic     sampling.</param>
		/// <param name="lodMin">Lowest (most detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`.</param>
		/// <param name="lodMax">Highest (least detailed) level of detail the sampler may use, in quarter-mip steps, relative to `firstMip`. `UINT8_MAX` leaves it unclamped.</param>
		///
		public void SetTexture(byte stage, UniformHandle sampler, TextureHandle handle, ushort firstLayer, ushort numLayers, byte firstMip, byte numMips, SamplerFlags flags = (SamplerFlags)uint.MaxValue, byte lodMin = 0, byte lodMax = byte.MaxValue)
			=> bgfx.Native.encoder_set_texture_view(this, stage, sampler, handle, firstLayer, numLayers, firstMip, numMips, (uint)flags, lodMin, lodMax);

		/// <summary>
		/// Submit an empty primitive for rendering. Uniforms and draw state
		/// will be applied but no geometry will be submitted. Useful in cases
		/// when no other draw/compute primitive is submitted to view, but it's
		/// desired to execute clear view.
		///
		/// @remark
		///   These empty draw calls will sort before ordinary draw calls.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		///
		public void Touch(ushort id)
			=> bgfx.Native.encoder_touch(this, id);

		/// <summary>
		/// Submit primitive for rendering.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Submit(ushort id, ProgramHandle program, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_submit(this, id, program, depth, (byte)flags);

		/// <summary>
		/// Submit primitive with occlusion query for rendering.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="occlusionQuery">Occlusion query.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Submit(ushort id, ProgramHandle program, OcclusionQueryHandle occlusionQuery, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_submit_occlusion_query(this, id, program, occlusionQuery, depth, (byte)flags);

		/// <summary>
		/// Submit primitive for rendering with index and instance data info from
		/// indirect buffer.
		///
		/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT`.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="indirectHandle">Indirect buffer.</param>
		/// <param name="start">First element in indirect buffer.</param>
		/// <param name="num">Number of draws.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Submit(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start = 0, uint num = 1, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_submit_indirect(this, id, program, indirectHandle, start, num, depth, (byte)flags);

		/// <summary>
		/// Submit primitive for rendering with index and instance data info and
		/// draw count from indirect buffers.
		///
		/// @attention Availability depends on: `BGFX_CAPS_DRAW_INDIRECT_COUNT`.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Program.</param>
		/// <param name="indirectHandle">Indirect buffer.</param>
		/// <param name="start">First element in indirect buffer.</param>
		/// <param name="numHandle">Buffer for number of draws. Must be   created with `BGFX_BUFFER_INDEX32` and `BGFX_BUFFER_DRAW_INDIRECT`.</param>
		/// <param name="numIndex">Element in number buffer.</param>
		/// <param name="numMax">Max number of draws.</param>
		/// <param name="depth">Depth for sorting.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Submit(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start, IndexBufferHandle numHandle, uint numIndex = 0, uint numMax = uint.MaxValue, uint depth = 0, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_submit_indirect_count(this, id, program, indirectHandle, start, numHandle, numIndex, numMax, depth, (byte)flags);

		/// <summary>
		/// Set compute index buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Index buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public void SetBuffer(byte stage, IndexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.encoder_set_compute_index_buffer(this, stage, handle, access, offset, size);

		/// <summary>
		/// Set compute vertex buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Vertex buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public void SetBuffer(byte stage, VertexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.encoder_set_compute_vertex_buffer(this, stage, handle, access, offset, size);

		/// <summary>
		/// Set compute dynamic index buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Dynamic index buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public void SetBuffer(byte stage, DynamicIndexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.encoder_set_compute_dynamic_index_buffer(this, stage, handle, access, offset, size);

		/// <summary>
		/// Set compute dynamic vertex buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Dynamic vertex buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		/// <param name="offset">Byte offset the shader's view of the buffer starts at. Must be a multiple of 256 bytes.</param>
		/// <param name="size">Bytes bound from the offset, `UINT32_MAX` for the rest of the buffer.</param>
		///
		public void SetBuffer(byte stage, DynamicVertexBufferHandle handle, Access access, uint offset = 0, uint size = uint.MaxValue)
			=> bgfx.Native.encoder_set_compute_dynamic_vertex_buffer(this, stage, handle, access, offset, size);

		/// <summary>
		/// Set compute indirect buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Indirect buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		///
		public void SetBuffer(byte stage, IndirectBufferHandle handle, Access access)
			=> bgfx.Native.encoder_set_compute_indirect_buffer(this, stage, handle, access);

		/// <summary>
		/// Set compute image from texture.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="access">Image access. See `Access::Enum`.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		///
		public void SetImage(byte stage, TextureHandle handle, byte mip, Access access, TextureFormat format = TextureFormat.Count)
			=> bgfx.Native.encoder_set_image(this, stage, handle, mip, access, format);

		/// <summary>
		/// Set compute image stage for draw primitive, selecting a sub-range of the
		/// texture's array layers and mip levels.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Texture handle.</param>
		/// <param name="firstLayer">First array layer.</param>
		/// <param name="numLayers">Number of array layers.</param>
		/// <param name="mip">Mip level.</param>
		/// <param name="access">Image access. See `Access::Enum`.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		///
		public void SetImage(byte stage, TextureHandle handle, ushort firstLayer, ushort numLayers, byte mip, Access access, TextureFormat format = TextureFormat.Count)
			=> bgfx.Native.encoder_set_image_view(this, stage, handle, firstLayer, numLayers, mip, access, format);

		/// <summary>
		/// Dispatch compute.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Compute program.</param>
		/// <param name="numX">Number of groups X.</param>
		/// <param name="numY">Number of groups Y.</param>
		/// <param name="numZ">Number of groups Z.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Dispatch(ushort id, ProgramHandle program, uint numX = 1, uint numY = 1, uint numZ = 1, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_dispatch(this, id, program, numX, numY, numZ, (byte)flags);

		/// <summary>
		/// Dispatch compute indirect.
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="program">Compute program.</param>
		/// <param name="indirectHandle">Indirect buffer.</param>
		/// <param name="start">First element in indirect buffer.</param>
		/// <param name="num">Number of dispatches.</param>
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Dispatch(ushort id, ProgramHandle program, IndirectBufferHandle indirectHandle, uint start = 0, uint num = 1, DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_dispatch_indirect(this, id, program, indirectHandle, start, num, (byte)flags);

		/// <summary>
		/// Discard previously set state for draw or compute call.
		/// </summary>
		///
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Discard(DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_discard(this, (byte)flags);

		/// <summary>
		/// Blit texture region between two textures.
		///
		/// @remarks
		///   The copy covers the region the two sides have in common: each side gives
		///   the origin it starts at, and the size is the smaller of the two extents.
		///   A zero `width`, `height` or `depth` extends to the rest of that mip.
		///
		///   Blit is performed on GPU, and it is ordered within the view. In views, all
		///   draw commands are executed after blit and compute commands.
		///
		/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
		///
		/// @attention A depth texture, or one created with `BGFX_TEXTURE_MSAA_SAMPLE`, can only
		///   be blitted whole: both sides start at the origin of mips of the same size, and
		///   the copy covers the whole mip.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination texture region.</param>
		/// <param name="src">Source texture region.</param>
		///
		public void Blit(ushort id, in TextureRegion dst, in TextureRegion src)
			=> bgfx.Native.encoder_blit(this, id, in dst, in src);

		/// <summary>
		/// Blit buffer region between two buffers.
		///
		/// @remarks
		///   The source region gives the number of bytes copied, and the destination
		///   region gives only the offset they land at. A zero `size` copies the rest of
		///   the source buffer. `rowPitch` and `slicePitch` are unused.
		///
		///   Buffer blit is performed on GPU, and it is ordered within the view, same as
		///   texture blit. In views, all draw commands are executed after blit and compute
		///   commands.
		///
		/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
		/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
		/// @attention Source and destination buffer must be different.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination buffer region.</param>
		/// <param name="src">Source buffer region.</param>
		///
		public void Blit(ushort id, in BufferRegion dst, in BufferRegion src)
			=> bgfx.Native.encoder_blit_buffer(this, id, in dst, in src);

		/// <summary>
		/// Blit texture region into buffer.
		///
		/// @remarks
		///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
		///   `slicePitch` choose how the texels are laid out in the buffer, and 0 packs
		///   them tightly. `BufferRegion::init` fills in the layout the backend copies
		///   fastest, and bgfx repacks internally for any other layout.
		///
		///   Blit is performed on GPU, and it is ordered within the view, same as texture
		///   blit. In views, all draw commands are executed after blit and compute commands.
		///
		/// @attention Destination buffer must be created with `BGFX_BUFFER_COMPUTE_WRITE`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flag.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination buffer region.</param>
		/// <param name="src">Source texture region.</param>
		///
		public void Blit(ushort id, in BufferRegion dst, in TextureRegion src)
			=> bgfx.Native.encoder_blit_to_buffer(this, id, in dst, in src);

		/// <summary>
		/// Blit buffer contents into texture region.
		///
		/// @remarks
		///   The texture region gives the size of the copy. `BufferRegion::rowPitch` and
		///   `slicePitch` describe how the texels are laid out in the buffer, and 0 reads
		///   them tightly packed. `BufferRegion::init` fills in the layout the backend
		///   copies fastest, and bgfx repacks internally for any other layout.
		///
		///   Blit is performed on GPU, and it is ordered within the view, same as texture
		///   blit. In views, all draw commands are executed after blit and compute commands.
		///
		/// @attention Source buffer must be created with one of `BGFX_BUFFER_COMPUTE_*`, or
		///   `BGFX_BUFFER_DRAW_INDIRECT` flags.
		/// @attention Destination texture must be created with `BGFX_TEXTURE_BLIT_DST` flag.
		///
		/// </summary>
		///
		/// <param name="id">View id.</param>
		/// <param name="dst">Destination texture region.</param>
		/// <param name="src">Source buffer region.</param>
		///
		public void Blit(ushort id, in TextureRegion dst, in BufferRegion src)
			=> bgfx.Native.encoder_blit_from_buffer(this, id, in dst, in src);
	}

	/// <summary>
	/// The member functions of <see cref="VertexLayout"/> that return it, to chain as in C++.
	/// </summary>
	public static class VertexLayoutExtensions
	{
		/// <summary>
		/// Start VertexLayout.
		/// </summary>
		///
		/// <param name="rendererType">Renderer backend type. See: `bgfx::RendererType`</param>
		///
		/// <param name="vertexLayout">The <see cref="VertexLayout"/> to change, which is returned to chain on.</param>
		///
		/// <returns>Returns itself.</returns>
		///
		public static unsafe ref VertexLayout Begin(this ref VertexLayout vertexLayout, RendererType rendererType = RendererType.Noop)
		{
			bgfx.Native.vertex_layout_begin(ref vertexLayout, rendererType);
			return ref vertexLayout;
		}

		/// <summary>
		/// Add attribute to VertexLayout.
		///
		/// @remarks Must be called between begin/end.
		///
		/// </summary>
		///
		/// <param name="attrib">Attribute semantics. See: `bgfx::Attrib`</param>
		/// <param name="num">Number of elements 1, 2, 3 or 4.</param>
		/// <param name="type">Element type.</param>
		/// <param name="normalized">When using fixed point AttribType (f.e. Uint8) value will be normalized for vertex shader usage. When normalized is set to true, AttribType::Uint8 value in range 0-255 will be in range 0.0-1.0 in vertex shader.</param>
		/// <param name="asInt">Packaging rule for vertexPack, vertexUnpack, and vertexConvert for AttribType::Uint8 and AttribType::Int16. Unpacking code must be implemented inside vertex shader.</param>
		///
		/// <param name="vertexLayout">The <see cref="VertexLayout"/> to change, which is returned to chain on.</param>
		///
		/// <returns>Returns itself.</returns>
		///
		public static unsafe ref VertexLayout Add(this ref VertexLayout vertexLayout, Attrib attrib, byte num, AttribType type, bool normalized = false, bool asInt = false)
		{
			bgfx.Native.vertex_layout_add(ref vertexLayout, attrib, num, type, normalized, asInt);
			return ref vertexLayout;
		}

		/// <summary>
		/// Skip `num` bytes in vertex stream.
		/// </summary>
		///
		/// <param name="num">Number of bytes to skip.</param>
		///
		/// <param name="vertexLayout">The <see cref="VertexLayout"/> to change, which is returned to chain on.</param>
		///
		/// <returns>Returns itself.</returns>
		///
		public static unsafe ref VertexLayout Skip(this ref VertexLayout vertexLayout, byte num)
		{
			bgfx.Native.vertex_layout_skip(ref vertexLayout, num);
			return ref vertexLayout;
		}
	}
}
