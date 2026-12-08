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
	/// <summary>
	/// `BGFX_STATE_*` flags.
	/// </summary>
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

		/// <summary>
		/// Depth test state bit shift.
		/// </summary>
		DepthTestShift         = 4,

		/// <summary>
		/// Depth test state bit mask.
		/// </summary>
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

		/// <summary>
		/// Blend state bit shift.
		/// </summary>
		BlendShift             = 12,

		/// <summary>
		/// Blend state bit mask.
		/// </summary>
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

		/// <summary>
		/// Blend equation bit shift.
		/// </summary>
		BlendEquationShift     = 28,

		/// <summary>
		/// Blend equation bit mask.
		/// </summary>
		BlendEquationMask      = 0x00000003f0000000,

		/// <summary>
		/// Cull clockwise triangles.
		/// </summary>
		CullCw                 = 0x0000001000000000,

		/// <summary>
		/// Cull counter-clockwise triangles.
		/// </summary>
		CullCcw                = 0x0000002000000000,

		/// <summary>
		/// Culling mode bit shift.
		/// </summary>
		CullShift              = 36,

		/// <summary>
		/// Culling mode bit mask.
		/// </summary>
		CullMask               = 0x0000003000000000,

		/// <summary>
		/// Alpha reference bit shift.
		/// </summary>
		AlphaRefShift          = 40,

		/// <summary>
		/// Alpha reference bit mask.
		/// </summary>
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

		/// <summary>
		/// Primitive type bit shift.
		/// </summary>
		PtShift                = 48,

		/// <summary>
		/// Primitive type bit mask.
		/// </summary>
		PtMask                 = 0x0007000000000000,

		/// <summary>
		/// Point size bit shift.
		/// </summary>
		PointSizeShift         = 52,

		/// <summary>
		/// Point size bit mask.
		/// </summary>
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

		/// <summary>
		/// State bit mask.
		/// </summary>
		Mask                   = 0xffffffffffffffff,

		/// <summary>
		/// `BGFX_STATE_RESERVED_SHIFT`
		/// </summary>
		ReservedShift          = 61,

		/// <summary>
		/// `BGFX_STATE_RESERVED_MASK`
		/// </summary>
		ReservedMask           = 0xe000000000000000,
	}

	/// <summary>
	/// `BGFX_STENCIL_*` flags.
	/// </summary>
	[Flags]
	public enum StencilFlags : uint
	{
		/// <summary>
		/// `BGFX_STENCIL_FUNC_REF_SHIFT`
		/// </summary>
		FuncRefShift           = 0,

		/// <summary>
		/// `BGFX_STENCIL_FUNC_REF_MASK`
		/// </summary>
		FuncRefMask            = 0x000000ff,

		/// <summary>
		/// `BGFX_STENCIL_FUNC_RMASK_SHIFT`
		/// </summary>
		FuncRmaskShift         = 8,

		/// <summary>
		/// `BGFX_STENCIL_FUNC_RMASK_MASK`
		/// </summary>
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

		/// <summary>
		/// Stencil test bit shift.
		/// </summary>
		TestShift              = 16,

		/// <summary>
		/// Stencil test bit mask.
		/// </summary>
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

		/// <summary>
		/// Stencil operation fail bit shift.
		/// </summary>
		OpFailSShift           = 20,

		/// <summary>
		/// Stencil operation fail bit mask.
		/// </summary>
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

		/// <summary>
		/// Stencil operation depth fail bit shift.
		/// </summary>
		OpFailZShift           = 24,

		/// <summary>
		/// Stencil operation depth fail bit mask.
		/// </summary>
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

		/// <summary>
		/// Stencil operation depth pass bit shift.
		/// </summary>
		OpPassZShift           = 28,

		/// <summary>
		/// Stencil operation depth pass bit mask.
		/// </summary>
		OpPassZMask            = 0xf0000000,
	}

	/// <summary>
	/// `BGFX_CLEAR_*` flags.
	/// </summary>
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

		/// <summary>
		/// `BGFX_CLEAR_DISCARD_COLOR_MASK`
		/// </summary>
		DiscardColorMask       = 0x07f8,

		/// <summary>
		/// `BGFX_CLEAR_DISCARD_MASK`
		/// </summary>
		DiscardMask            = 0x1ff8,
	}

	/// <summary>
	/// Rendering state discard. When state is preserved in submit, rendering states can be discarded
	/// on a finer grain.
	/// </summary>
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

	/// <summary>
	/// `BGFX_DEBUG_*` flags.
	/// </summary>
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

	/// <summary>
	/// `BGFX_DIAGNOSTIC_*` flags.
	/// </summary>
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

	/// <summary>
	/// `BGFX_BUFFER_*` flags.
	/// </summary>
	[Flags]
	public enum BufferFlags : ushort
	{
		/// <summary>
		/// `BGFX_BUFFER_NONE`
		/// </summary>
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

		/// <summary>
		/// `BGFX_BUFFER_COMPUTE_READ_WRITE`
		/// </summary>
		ComputeReadWrite       = 0x0300,
	}

	/// <summary>
	/// `BGFX_TEXTURE_*` flags.
	/// </summary>
	[Flags]
	public enum TextureFlags : ulong
	{
		/// <summary>
		/// `BGFX_TEXTURE_NONE`
		/// </summary>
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

		/// <summary>
		/// `BGFX_TEXTURE_RESERVED_SHIFT`
		/// </summary>
		ReservedShift          = 60,

		/// <summary>
		/// `BGFX_TEXTURE_RESERVED_MASK`
		/// </summary>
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

		/// <summary>
		/// `BGFX_TEXTURE_RT_MSAA_SHIFT`
		/// </summary>
		RtMsaaShift            = 36,

		/// <summary>
		/// `BGFX_TEXTURE_RT_MSAA_MASK`
		/// </summary>
		RtMsaaMask             = 0x0000007000000000,

		/// <summary>
		/// Render target will be used for writing
		/// </summary>
		RtWriteOnly            = 0x0000008000000000,

		/// <summary>
		/// `BGFX_TEXTURE_RT_SHIFT`
		/// </summary>
		RtShift                = 36,

		/// <summary>
		/// `BGFX_TEXTURE_RT_MASK`
		/// </summary>
		RtMask                 = 0x000000f000000000,

		/// <summary>
		/// Mip level count bit shift.
		/// </summary>
		MipCountShift          = 49,

		/// <summary>
		/// Mip level count bit mask.
		/// </summary>
		MipCountMask           = 0x003e000000000000,
	}

	/// <summary>
	/// `BGFX_SAMPLER_*` flags.
	/// </summary>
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

		/// <summary>
		/// `BGFX_SAMPLER_U_SHIFT`
		/// </summary>
		UShift                 = 0,

		/// <summary>
		/// `BGFX_SAMPLER_U_MASK`
		/// </summary>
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

		/// <summary>
		/// `BGFX_SAMPLER_V_SHIFT`
		/// </summary>
		VShift                 = 2,

		/// <summary>
		/// `BGFX_SAMPLER_V_MASK`
		/// </summary>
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

		/// <summary>
		/// `BGFX_SAMPLER_W_SHIFT`
		/// </summary>
		WShift                 = 4,

		/// <summary>
		/// `BGFX_SAMPLER_W_MASK`
		/// </summary>
		WMask                  = 0x00000030,

		/// <summary>
		/// Min sampling mode: Point
		/// </summary>
		MinPoint               = 0x00000040,

		/// <summary>
		/// Min sampling mode: Anisotropic
		/// </summary>
		MinAnisotropic         = 0x00000080,

		/// <summary>
		/// `BGFX_SAMPLER_MIN_SHIFT`
		/// </summary>
		MinShift               = 6,

		/// <summary>
		/// `BGFX_SAMPLER_MIN_MASK`
		/// </summary>
		MinMask                = 0x000000c0,

		/// <summary>
		/// Mag sampling mode: Point
		/// </summary>
		MagPoint               = 0x00000100,

		/// <summary>
		/// Mag sampling mode: Anisotropic
		/// </summary>
		MagAnisotropic         = 0x00000200,

		/// <summary>
		/// `BGFX_SAMPLER_MAG_SHIFT`
		/// </summary>
		MagShift               = 8,

		/// <summary>
		/// `BGFX_SAMPLER_MAG_MASK`
		/// </summary>
		MagMask                = 0x00000300,

		/// <summary>
		/// Mip sampling mode: Point
		/// </summary>
		MipPoint               = 0x00000400,

		/// <summary>
		/// `BGFX_SAMPLER_MIP_SHIFT`
		/// </summary>
		MipShift               = 10,

		/// <summary>
		/// `BGFX_SAMPLER_MIP_MASK`
		/// </summary>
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

		/// <summary>
		/// `BGFX_SAMPLER_COMPARE_SHIFT`
		/// </summary>
		CompareShift           = 16,

		/// <summary>
		/// `BGFX_SAMPLER_COMPARE_MASK`
		/// </summary>
		CompareMask            = 0x000f0000,

		/// <summary>
		/// `BGFX_SAMPLER_BORDER_COLOR_SHIFT`
		/// </summary>
		BorderColorShift       = 24,

		/// <summary>
		/// `BGFX_SAMPLER_BORDER_COLOR_MASK`
		/// </summary>
		BorderColorMask        = 0x0f000000,

		/// <summary>
		/// `BGFX_SAMPLER_RESERVED_SHIFT`
		/// </summary>
		ReservedShift          = 28,

		/// <summary>
		/// `BGFX_SAMPLER_RESERVED_MASK`
		/// </summary>
		ReservedMask           = 0xf0000000,

		/// <summary>
		/// `BGFX_SAMPLER_NONE`
		/// </summary>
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

		/// <summary>
		/// `BGFX_SAMPLER_POINT`
		/// </summary>
		Point                  = 0x00000540,

		/// <summary>
		/// `BGFX_SAMPLER_UVW_MIRROR`
		/// </summary>
		UvwMirror              = 0x00000015,

		/// <summary>
		/// `BGFX_SAMPLER_UVW_CLAMP`
		/// </summary>
		UvwClamp               = 0x0000002a,

		/// <summary>
		/// `BGFX_SAMPLER_UVW_BORDER`
		/// </summary>
		UvwBorder              = 0x0000003f,

		/// <summary>
		/// `BGFX_SAMPLER_BITS_MASK`
		/// </summary>
		BitsMask               = 0x000f07ff,
	}

	/// <summary>
	/// `BGFX_RESET_*` flags.
	/// </summary>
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

		/// <summary>
		/// `BGFX_RESET_MSAA_SHIFT`
		/// </summary>
		MsaaShift              = 4,

		/// <summary>
		/// `BGFX_RESET_MSAA_MASK`
		/// </summary>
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

		/// <summary>
		/// Low latency mode bit shift.
		/// </summary>
		LowLatencyShift        = 10,

		/// <summary>
		/// Low latency mode bit mask.
		/// </summary>
		LowLatencyMask         = 0x00000c00,

		/// <summary>
		/// `BGFX_RESET_FULLSCREEN_SHIFT`
		/// </summary>
		FullscreenShift        = 0,

		/// <summary>
		/// `BGFX_RESET_FULLSCREEN_MASK`
		/// </summary>
		FullscreenMask         = 0x00000001,

		/// <summary>
		/// Internal bit shift.
		/// </summary>
		ReservedShift          = 31,

		/// <summary>
		/// Internal bit mask.
		/// </summary>
		ReservedMask           = 0x80000000,
	}

	/// <summary>
	/// `BGFX_SWAP_CHAIN_*` flags.
	/// </summary>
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

		/// <summary>
		/// `BGFX_SWAP_CHAIN_MSAA_SHIFT`
		/// </summary>
		MsaaShift              = 4,

		/// <summary>
		/// `BGFX_SWAP_CHAIN_MSAA_MASK`
		/// </summary>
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

		/// <summary>
		/// `BGFX_SWAP_CHAIN_FULLSCREEN_SHIFT`
		/// </summary>
		FullscreenShift        = 0,

		/// <summary>
		/// `BGFX_SWAP_CHAIN_FULLSCREEN_MASK`
		/// </summary>
		FullscreenMask         = 0x00000001,
	}

	/// <summary>
	/// `BGFX_CAPS_*` flags.
	/// </summary>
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

	/// <summary>
	/// `BGFX_CAPS_FORMAT_*` flags.
	/// </summary>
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

	/// <summary>
	/// `BGFX_CAPS_VIDEO_CODEC_*` flags.
	/// </summary>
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

	/// <summary>
	/// Video decoder lifetime flags (per `VideoDecoderInit::flags`).
	/// </summary>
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

	/// <summary>
	/// Video decoder per-frame submission flags (per `VideoDecoderFrame::flags`).
	/// </summary>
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

	/// <summary>
	/// `BGFX_ATTACHMENT_*` flags.
	/// </summary>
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

	/// <summary>
	/// `BGFX_PCI_ID_*` values.
	/// </summary>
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

	/// <summary>
	/// `BGFX_CUBE_MAP_*` values.
	/// </summary>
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

	/// <summary>
	/// `BGFX_FRAME_*` flags.
	/// </summary>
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

	/// <summary>
	/// Fatal error enum.
	/// </summary>
	public enum Fatal
	{
		/// <summary>
		/// `BGFX_FATAL_DEBUG_CHECK`
		/// </summary>
		DebugCheck,

		/// <summary>
		/// `BGFX_FATAL_INVALID_SHADER`
		/// </summary>
		InvalidShader,

		/// <summary>
		/// `BGFX_FATAL_UNABLE_TO_INITIALIZE`
		/// </summary>
		UnableToInitialize,

		/// <summary>
		/// `BGFX_FATAL_UNABLE_TO_CREATE_TEXTURE`
		/// </summary>
		UnableToCreateTexture,

		/// <summary>
		/// `BGFX_FATAL_DEVICE_LOST`
		/// </summary>
		DeviceLost,

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Renderer backend type enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Access mode enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Vertex attribute enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Vertex attribute type enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Texture format enum.
	///
	/// Notation:
	///
	///       RGBA16S
	///       ^   ^ ^
	///       |   | +-- [ ]Unorm
	///       |   |     [F]loat
	///       |   |     [S]norm
	///       |   |     [I]nt
	///       |   |     [U]int
	///       |   +---- Number of bits per component
	///       +-------- Components
	///
	/// @attention Availability depends on Caps (see: formats).
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Uniform type enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Uniform frequency enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Swap chain color space: the primaries and the transfer function the color
	/// buffer's values are presented as. The compositor takes them from there to the
	/// display. See: `SwapChain::colorSpace`, `Caps::colorSpace`.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Backbuffer ratio enum.
	///
	/// The ratio is always relative to the window bgfx was initialized with, and is
	/// re-resolved by `bgfx::reset`. It is not relative to whichever window a texture
	/// happens to be rendered to, so on a second window a ratio texture is not
	/// meaningfully sized. For that reason a ratio texture cannot be used as
	/// `SwapChain::depth`.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Occlusion query result.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Video codec enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Primitive topology.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Topology conversion function.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Topology sort order.
	/// </summary>
	public enum TopologySort
	{
		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DIRECTION_FRONT_TO_BACK_MIN`
		/// </summary>
		DirectionFrontToBackMin,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DIRECTION_FRONT_TO_BACK_AVG`
		/// </summary>
		DirectionFrontToBackAvg,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DIRECTION_FRONT_TO_BACK_MAX`
		/// </summary>
		DirectionFrontToBackMax,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DIRECTION_BACK_TO_FRONT_MIN`
		/// </summary>
		DirectionBackToFrontMin,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DIRECTION_BACK_TO_FRONT_AVG`
		/// </summary>
		DirectionBackToFrontAvg,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DIRECTION_BACK_TO_FRONT_MAX`
		/// </summary>
		DirectionBackToFrontMax,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DISTANCE_FRONT_TO_BACK_MIN`
		/// </summary>
		DistanceFrontToBackMin,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DISTANCE_FRONT_TO_BACK_AVG`
		/// </summary>
		DistanceFrontToBackAvg,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DISTANCE_FRONT_TO_BACK_MAX`
		/// </summary>
		DistanceFrontToBackMax,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DISTANCE_BACK_TO_FRONT_MIN`
		/// </summary>
		DistanceBackToFrontMin,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DISTANCE_BACK_TO_FRONT_AVG`
		/// </summary>
		DistanceBackToFrontAvg,

		/// <summary>
		/// `BGFX_TOPOLOGY_SORT_DISTANCE_BACK_TO_FRONT_MAX`
		/// </summary>
		DistanceBackToFrontMax,

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// View mode sets draw call sort order.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// View stats type.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// GPU memory types (`Stats::memoryUsed`):
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Shading Rate.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Native window handle type.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// Render frame enum.
	/// </summary>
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

		/// <summary>
		/// The number of values, and not one itself.
		/// </summary>
		Count
	}

	/// <summary>
	/// GPU info.
	/// </summary>
	public unsafe partial struct GpuCaps
	{
		/// <summary>
		/// Vendor PCI id. See `BGFX_PCI_ID_*`.
		/// </summary>
		public PciId VendorId;

		/// <summary>
		/// Device id.
		/// </summary>
		public ushort DeviceId;
	}

	/// <summary>
	/// Renderer runtime limits.
	/// </summary>
	public unsafe partial struct LimitsCaps
	{
		/// <summary>
		/// Maximum number of draw calls.
		/// </summary>
		public uint MaxDrawCalls;

		/// <summary>
		/// Maximum number of blit calls.
		/// </summary>
		public uint MaxBlits;

		/// <summary>
		/// Maximum texture size.
		/// </summary>
		public uint MaxTextureSize;

		/// <summary>
		/// Maximum texture layers.
		/// </summary>
		public uint MaxTextureLayers;

		/// <summary>
		/// Maximum number of views.
		/// </summary>
		public uint MaxViews;

		/// <summary>
		/// Maximum number of frame buffer handles.
		/// </summary>
		public uint MaxFrameBuffers;

		/// <summary>
		/// Maximum number of frame buffer attachments.
		/// </summary>
		public uint MaxFBAttachments;

		/// <summary>
		/// Maximum number of program handles.
		/// </summary>
		public uint MaxPrograms;

		/// <summary>
		/// Maximum number of shader handles.
		/// </summary>
		public uint MaxShaders;

		/// <summary>
		/// Maximum number of texture handles.
		/// </summary>
		public uint MaxTextures;

		/// <summary>
		/// Maximum number of texture samplers.
		/// </summary>
		public uint MaxTextureSamplers;

		/// <summary>
		/// Maximum number of compute bindings.
		/// </summary>
		public uint MaxComputeBindings;

		/// <summary>
		/// Maximum number of vertex format layouts.
		/// </summary>
		public uint MaxVertexLayouts;

		/// <summary>
		/// Maximum number of vertex streams.
		/// </summary>
		public uint MaxVertexStreams;

		/// <summary>
		/// Maximum number of vertex attributes.
		/// </summary>
		public uint MaxVertexAttributes;

		/// <summary>
		/// Maximum number of instance data slots.
		/// </summary>
		public uint MaxInstanceData;

		/// <summary>
		/// Maximum number of index buffer handles.
		/// </summary>
		public uint MaxIndexBuffers;

		/// <summary>
		/// Maximum number of vertex buffer handles.
		/// </summary>
		public uint MaxVertexBuffers;

		/// <summary>
		/// Maximum number of dynamic index buffer handles.
		/// </summary>
		public uint MaxDynamicIndexBuffers;

		/// <summary>
		/// Maximum number of dynamic vertex buffer handles.
		/// </summary>
		public uint MaxDynamicVertexBuffers;

		/// <summary>
		/// Maximum number of uniform handles.
		/// </summary>
		public uint MaxUniforms;

		/// <summary>
		/// Maximum number of occlusion query handles.
		/// </summary>
		public uint MaxOcclusionQueries;

		/// <summary>
		/// Maximum number of encoder threads.
		/// </summary>
		public uint MaxEncoders;

		/// <summary>
		/// Minimum resource command buffer size.
		/// </summary>
		public uint MinResourceCbSize;

		/// <summary>
		/// Minimum transient vertex buffer size, it grows on demand.
		/// </summary>
		public uint MinTransientVbSize;

		/// <summary>
		/// Minimum transient index buffer size, it grows on demand.
		/// </summary>
		public uint MinTransientIbSize;

		/// <summary>
		/// Mimimum uniform buffer size.
		/// </summary>
		public uint MinUniformBufferSize;

		/// <summary>
		/// Minimum view and frame uniform cache size.
		/// </summary>
		public uint MinUniformCacheSize;

		/// <summary>
		/// Row pitch alignment, in bytes, that buffer to texture blit copies
		/// natively. Any other `BufferRegion::rowPitch` is repacked internally.
		/// </summary>
		public uint BlitRowPitchAlign;

		/// <summary>
		/// Offset alignment, in bytes, that buffer to texture blit copies
		/// natively. Any other `BufferRegion::offset` is repacked internally.
		/// </summary>
		public uint BlitOffsetAlign;
	}

	/// <summary>
	/// Renderer capabilities.
	/// </summary>
	public unsafe partial struct Caps
	{
		/// <summary>
		/// Renderer backend type. See: `bgfx::RendererType`
		/// </summary>
		public RendererType RendererType;

		/// <summary>
		/// Supported functionality.
		///   @attention See `BGFX_CAPS_*` flags at https://bkaradzic.github.io/bgfx/bgfx.html#available-caps
		/// </summary>
		public CapsFlags Supported;

		/// <summary>
		/// Selected GPU vendor PCI id.
		/// </summary>
		public PciId VendorId;

		/// <summary>
		/// Selected GPU device id.
		/// </summary>
		public ushort DeviceId;

		/// <summary>
		/// True when NDC depth is in [-1, 1] range, otherwise its [0, 1].
		/// </summary>
		public bool HomogeneousDepth
		{
			get => homogeneousDepth != 0;
			set => homogeneousDepth = value ? (byte)1 : (byte)0;
		}

		private byte homogeneousDepth;

		/// <summary>
		/// True when NDC origin is at bottom left.
		/// </summary>
		public bool OriginBottomLeft
		{
			get => originBottomLeft != 0;
			set => originBottomLeft = value ? (byte)1 : (byte)0;
		}

		private byte originBottomLeft;

		/// <summary>
		/// Number of enumerated GPUs.
		/// </summary>
		public byte NumGPUs;

		/// <summary>
		/// Enumerated GPUs.
		/// </summary>
		private fixed uint Gpu[4];

		/// <summary>
		/// Renderer runtime limits.
		/// </summary>
		public LimitsCaps Limits;

		/// <summary>
		/// Swap chain color spaces the window bgfx was initialized with can be
		/// presented in: true for each `ColorSpace::Enum` it can. `ColorSpace::Srgb`
		/// always is. See: `SwapChain::colorSpace`.
		/// </summary>
		private fixed byte ColorSpace[5];

		/// <summary>
		/// Supported texture format capabilities flags:
		///   - `BGFX_CAPS_FORMAT_TEXTURE_NONE` - Texture format is not supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_2D` - Texture format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_2D_SRGB` - Texture as sRGB format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_2D_EMULATED` - Texture format is emulated.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_3D` - Texture format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_3D_SRGB` - Texture as sRGB format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_3D_EMULATED` - Texture format is emulated.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_CUBE` - Texture format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_CUBE_SRGB` - Texture as sRGB format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_CUBE_EMULATED` - Texture format is emulated.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_VERTEX` - Texture format can be used from vertex shader.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_IMAGE_READ` - Texture format can be used as image
		///     and read from.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_IMAGE_WRITE` - Texture format can be used as image
		///     and written to.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_FRAMEBUFFER` - Texture format can be used as frame
		///     buffer.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_FRAMEBUFFER_MSAA_X2`, `_X4`, `_X8`, `_X16` - Texture
		///     format can be used as MSAA frame buffer with that many samples. A
		///     `BGFX_TEXTURE_RT_MSAA_X*` request is clamped to the highest one set.
		///     `BGFX_CAPS_FORMAT_TEXTURE_FRAMEBUFFER_MSAA` is the mask of all of them.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_MSAA` - Texture can be sampled as MSAA.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_MIP_AUTOGEN` - Texture format supports auto-generated
		///     mips.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_BACKBUFFER` - Texture format can be used as back buffer format.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_VIDEO_DECODE_DST` - Texture format can be used as video
		///     decode destination.
		/// </summary>
		private fixed uint Formats[105];

		/// <summary>
		/// Supported video codec capabilities flags. A non-zero entry means the codec is
		/// supported for hardware decode; bits describe sample depths and chroma
		/// subsamplings:
		///   - `BGFX_CAPS_VIDEO_CODEC_NONE` - Video codec is not supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_BIT_8` - 8-bit sample depth is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_BIT_10` - 10-bit sample depth is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_BIT_12` - 12-bit sample depth is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_CHROMA_420` - 4:2:0 chroma subsampling is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_CHROMA_422` - 4:2:2 chroma subsampling is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_CHROMA_444` - 4:4:4 chroma subsampling is supported.
		/// </summary>
		private fixed uint Codecs[3];

		/// <summary>
		/// Enumerated GPUs.
		/// The one at <paramref name="index"/>. There's room for 4, and <see cref="NumGPUs"/> are filled in.
		/// </summary>
		/// <param name="index">Which one, from 0.</param>
		/// <returns>A copy of it.</returns>
		/// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> isn't less than 4.</exception>
		public GpuCaps GetGpu(int index)
		{
			if ((uint)index >= 4)
			{
				throw new ArgumentOutOfRangeException(nameof(index));
			}

			fixed (uint* items = Gpu)
			{
				return ((GpuCaps*)items)[index];
			}
		}

		/// <summary>
		/// Swap chain color spaces the window bgfx was initialized with can be
		/// presented in: true for each `ColorSpace::Enum` it can. `ColorSpace::Srgb`
		/// always is. See: `SwapChain::colorSpace`.
		/// </summary>
		/// <param name="index">Which one.</param>
		/// <returns>Whether it holds for <paramref name="index"/>.</returns>
		/// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> isn't less than <see cref="Bgfx.ColorSpace.Count"/>.</exception>
		public bool GetColorSpace(ColorSpace index)
		{
			if ((uint)index >= 5)
			{
				throw new ArgumentOutOfRangeException(nameof(index));
			}

			return ColorSpace[(int)index] != 0;
		}

		/// <summary>
		/// Supported texture format capabilities flags:
		///   - `BGFX_CAPS_FORMAT_TEXTURE_NONE` - Texture format is not supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_2D` - Texture format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_2D_SRGB` - Texture as sRGB format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_2D_EMULATED` - Texture format is emulated.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_3D` - Texture format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_3D_SRGB` - Texture as sRGB format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_3D_EMULATED` - Texture format is emulated.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_CUBE` - Texture format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_CUBE_SRGB` - Texture as sRGB format is supported.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_CUBE_EMULATED` - Texture format is emulated.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_VERTEX` - Texture format can be used from vertex shader.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_IMAGE_READ` - Texture format can be used as image
		///     and read from.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_IMAGE_WRITE` - Texture format can be used as image
		///     and written to.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_FRAMEBUFFER` - Texture format can be used as frame
		///     buffer.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_FRAMEBUFFER_MSAA_X2`, `_X4`, `_X8`, `_X16` - Texture
		///     format can be used as MSAA frame buffer with that many samples. A
		///     `BGFX_TEXTURE_RT_MSAA_X*` request is clamped to the highest one set.
		///     `BGFX_CAPS_FORMAT_TEXTURE_FRAMEBUFFER_MSAA` is the mask of all of them.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_MSAA` - Texture can be sampled as MSAA.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_MIP_AUTOGEN` - Texture format supports auto-generated
		///     mips.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_BACKBUFFER` - Texture format can be used as back buffer format.
		///   - `BGFX_CAPS_FORMAT_TEXTURE_VIDEO_DECODE_DST` - Texture format can be used as video
		///     decode destination.
		/// </summary>
		/// <param name="index">Which one.</param>
		/// <returns>Its flags.</returns>
		/// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> isn't less than <see cref="Bgfx.TextureFormat.Count"/>.</exception>
		public CapsFormatFlags GetFormat(TextureFormat index)
		{
			if ((uint)index >= 105)
			{
				throw new ArgumentOutOfRangeException(nameof(index));
			}

			return (CapsFormatFlags)Formats[(int)index];
		}

		/// <summary>
		/// Supported video codec capabilities flags. A non-zero entry means the codec is
		/// supported for hardware decode; bits describe sample depths and chroma
		/// subsamplings:
		///   - `BGFX_CAPS_VIDEO_CODEC_NONE` - Video codec is not supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_BIT_8` - 8-bit sample depth is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_BIT_10` - 10-bit sample depth is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_BIT_12` - 12-bit sample depth is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_CHROMA_420` - 4:2:0 chroma subsampling is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_CHROMA_422` - 4:2:2 chroma subsampling is supported.
		///   - `BGFX_CAPS_VIDEO_CODEC_CHROMA_444` - 4:4:4 chroma subsampling is supported.
		/// </summary>
		/// <param name="index">Which one.</param>
		/// <returns>Its flags.</returns>
		/// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> isn't less than <see cref="Bgfx.VideoCodec.Count"/>.</exception>
		public CapsVideoCodecFlags GetCodec(VideoCodec index)
		{
			if ((uint)index >= 3)
			{
				throw new ArgumentOutOfRangeException(nameof(index));
			}

			return (CapsVideoCodecFlags)Codecs[(int)index];
		}
	}

	/// <summary>
	/// Internal data.
	/// </summary>
	public unsafe partial struct InternalData
	{
		/// <summary>
		/// Renderer capabilities.
		/// </summary>
		public Caps* Caps;

		/// <summary>
		/// GL context, or D3D device.
		/// </summary>
		public void* Context;

		/// <summary>
		/// D3D12 or Metal command queue.
		/// </summary>
		public void* Queue;
	}

	/// <summary>
	/// Platform data.
	/// </summary>
	public unsafe partial struct PlatformData
	{
		/// <summary>
		/// GL context, D3D device, or Vulkan device. If `NULL`, bgfx
		/// will create context/device.
		/// </summary>
		public void* Context;

		/// <summary>
		/// D3D12 or Metal command queue. If `NULL` bgfx will create queue.
		/// </summary>
		public void* Queue;

		/// <summary>
		/// Handle type. Needed for platforms having more than one option.
		/// </summary>
		public NativeWindowHandleType Type;
	}

	/// <summary>
	/// Swap chain description.
	/// </summary>
	public unsafe partial struct SwapChain
	{
		/// <summary>
		/// Native window handle. If `NULL`, bgfx will create a headless
		/// context/device, provided the rendering API supports it.
		/// </summary>
		public void* Nwh;

		/// <summary>
		/// Native display type (*nix specific). A window that leaves this
		/// `NULL` uses the one the main window was initialized with.
		/// </summary>
		public void* Ndt;

		/// <summary>
		/// Swap chain width.
		/// </summary>
		public uint Width;

		/// <summary>
		/// Swap chain height.
		/// </summary>
		public uint Height;

		/// <summary>
		/// See: `BGFX_SWAP_CHAIN_*`.
		/// </summary>
		public SwapChainFlags Flags;

		/// <summary>
		/// Color format.
		/// </summary>
		public TextureFormat FormatColor;

		/// <summary>
		/// Color space the color buffer's values are in. `ColorSpace::Count` leaves it
		/// to `BGFX_SWAP_CHAIN_HDR10` and `formatColor`: with the flag set
		/// `TextureFormat::RGBA16F` is `ColorSpace::ScRgb` and `TextureFormat::RGB10A2`
		/// is `ColorSpace::Bt2100Pq`, otherwise it is the platform's default (sRGB; on
		/// macOS and iOS the display's own, not color managed). A color space
		/// `Caps::colorSpace` doesn't have, or the window's surface has no `formatColor`
		/// for, is ignored.
		/// </summary>
		public ColorSpace ColorSpace;

		/// <summary>
		/// Depth/stencil format, or `TextureFormat::Count` for no depth. Ignored
		/// when `depth` is valid.
		/// </summary>
		public TextureFormat FormatDepthStencil;

		/// <summary>
		/// Depth attachment. Must be created with `BGFX_TEXTURE_RT`, and match the
		/// swap chain width, height and sample count. When invalid, bgfx creates and
		/// owns a depth surface per `formatDepthStencil`. A texture supplied here is
		/// never destroyed by bgfx, and may be shared by several same-size swap chains.
		/// </summary>
		public TextureHandle Depth;

		/// <summary>
		/// Number of back buffers.
		/// </summary>
		public byte NumBackBuffers;

		/// <summary>
		/// Maximum frame latency.
		/// </summary>
		public byte MaxFrameLatency;
	}

	/// <summary>
	/// Configurable runtime limits parameters.
	/// </summary>
	public unsafe partial struct LimitsInit
	{
		/// <summary>
		/// Maximum number of encoder threads.
		/// </summary>
		public ushort MaxEncoders;

		/// <summary>
		/// Number of draw calls per frame to reserve storage for. Rounded
		/// up to a multiple of `BGFX_CONFIG_DRAW_CALL_BLOCK`, which is also
		/// the minimum. This is a reservation, not a limit: submitting more
		/// than this grows the storage during the frame, up to
		/// `BGFX_CONFIG_MAX_DRAW_CALLS`. With
		/// `BGFX_CONFIG_DYNAMIC_FRAME_STORAGE` disabled nothing grows, and
		/// this is a hard limit that `Caps::Limits::maxDrawCalls` reports
		/// back; submissions past it are dropped. See
		/// `Stats::numDrawCallsPeak` to size it.
		/// </summary>
		public uint NumDrawCalls;

		/// <summary>
		/// Number of frames the draw-call peak (high-water mark) is observed
		/// before unused storage is released. Also used for view storage,
		/// resource command buffers and uniform buffers. Set to 0 to keep
		/// whatever has been allocated for the lifetime of the context. With
		/// `BGFX_CONFIG_DYNAMIC_FRAME_STORAGE` disabled draw/blit/rect storage
		/// is not resized; unused uniform and resource command buffer space
		/// is still released.
		/// </summary>
		public uint NumDrawCallPeakFrames;

		/// <summary>
		/// Minimum number of views to keep state for. Rounded up to a
		/// multiple of 64. This is a reservation, not a limit: a view past it
		/// gets storage when it is first set, up to
		/// `Caps::Limits::maxViews`, and that storage is released again once
		/// the views sharing it are all reset. Per-frame view data is sized
		/// by the views used in a frame, see `numDrawCallPeakFrames`. With
		/// `BGFX_CONFIG_DYNAMIC_FRAME_STORAGE` disabled storage for all views
		/// is allocated up front.
		/// </summary>
		public uint MinViews;

		/// <summary>
		/// Minimum resource command buffer size.
		/// </summary>
		public uint MinResourceCbSize;

		/// <summary>
		/// Minimum transient vertex buffer size, it grows on demand.
		/// </summary>
		public uint MinTransientVbSize;

		/// <summary>
		/// Minimum transient index buffer size, it grows on demand.
		/// </summary>
		public uint MinTransientIbSize;

		/// <summary>
		/// Mimimum uniform buffer size.
		/// </summary>
		public uint MinUniformBufferSize;

		/// <summary>
		/// Minimum view and frame uniform cache size. This is a reservation,
		/// the cache grows on demand.
		/// </summary>
		public uint MinUniformCacheSize;

		/// <summary>
		/// Number of frames a transient texture or frame buffer
		/// (`bgfx::allocTransientTexture2D`, `bgfx::allocTransientFrameBuffer`)
		/// no frame allocates is kept, to be allocated again, before it's
		/// destroyed. Set to 0 to keep them for the lifetime of the context.
		/// Other values under `BGFX_CONFIG_MIN_TRANSIENT_KEEP_FRAMES` (16) are
		/// raised to it.
		/// </summary>
		public uint NumTransientKeepFrames;
	}

	/// <summary>
	/// Initialization parameters used by `bgfx::init`.
	/// </summary>
	public unsafe partial struct Init
	{
		/// <summary>
		/// Select rendering backend. When set to RendererType::Count
		/// a default rendering backend will be selected appropriate to the platform.
		/// See: `bgfx::RendererType`
		/// </summary>
		public RendererType Type;

		/// <summary>
		/// Select native API a layered rendering backend (WebGPU) runs on. When
		/// set to RendererType::Count implementation's default will be selected.
		/// </summary>
		public RendererType BackendType;

		/// <summary>
		/// Vendor PCI ID. If set to `BGFX_PCI_ID_NONE`, discrete and integrated
		/// GPUs will be prioritised.
		///   - `BGFX_PCI_ID_NONE` - Autoselect adapter.
		///   - `BGFX_PCI_ID_SOFTWARE_RASTERIZER` - Software rasterizer.
		///   - `BGFX_PCI_ID_AMD` - AMD adapter.
		///   - `BGFX_PCI_ID_APPLE` - Apple adapter.
		///   - `BGFX_PCI_ID_INTEL` - Intel adapter.
		///   - `BGFX_PCI_ID_NVIDIA` - NVIDIA adapter.
		///   - `BGFX_PCI_ID_MICROSOFT` - Microsoft adapter.
		/// </summary>
		public PciId VendorId;

		/// <summary>
		/// Device ID. If set to 0 it will select first device, or device with
		/// matching ID.
		/// </summary>
		public ushort DeviceId;

		/// <summary>
		/// Capabilities initialization mask (default: UINT64_MAX).
		/// </summary>
		public CapsFlags Capabilities;

		/// <summary>
		/// Enable device for debugging.
		/// </summary>
		public bool Debug
		{
			get => debug != 0;
			set => debug = value ? (byte)1 : (byte)0;
		}

		private byte debug;

		/// <summary>
		/// Diagnostic flags. See: `BGFX_DIAGNOSTIC_*`.
		/// </summary>
		public DiagnosticFlags Diagnostics;

		/// <summary>
		/// Enable device for profiling.
		/// </summary>
		public bool Profile
		{
			get => profile != 0;
			set => profile = value ? (byte)1 : (byte)0;
		}

		private byte profile;

		/// <summary>
		/// Enable fallback to next available renderer.
		/// </summary>
		public bool Fallback
		{
			get => fallback != 0;
			set => fallback = value ? (byte)1 : (byte)0;
		}

		private byte fallback;

		/// <summary>
		/// Enable video decoding.
		/// </summary>
		public bool VideoDecode
		{
			get => videoDecode != 0;
			set => videoDecode = value ? (byte)1 : (byte)0;
		}

		private byte videoDecode;

		/// <summary>
		/// Platform data.
		/// </summary>
		public PlatformData PlatformData;

		/// <summary>
		/// Swap chain for the window bgfx creates its device on.
		/// See: `bgfx::SwapChain`.
		/// </summary>
		public SwapChain SwapChain;

		/// <summary>
		/// Device and frame global settings. Anything that is a
		/// property of one surface belongs in `swapChain` instead.
		/// See: `BGFX_RESET_*`.
		/// </summary>
		public ResetFlags Reset;

		/// <summary>
		/// Configurable runtime limits parameters.
		/// </summary>
		public LimitsInit Limits;

		/// <summary>
		/// Provide application specific callback interface.
		/// See: `bgfx::CallbackI`
		/// </summary>
		public Callback Callback
		{
			get => Callback.FromInterface(callback);
			set => callback = Callback.InterfaceOf(value);
		}

		private IntPtr callback;

		/// <summary>
		/// Custom allocator. When a custom allocator is not
		/// specified, bgfx uses the CRT allocator. Bgfx assumes
		/// custom allocator is thread safe.
		/// </summary>
		public Allocator Allocator
		{
			get => Allocator.FromInterface(allocator);
			set => allocator = Allocator.InterfaceOf(value);
		}

		private IntPtr allocator;
	}

	/// <summary>
	/// Memory must be obtained by calling `bgfx::alloc`, `bgfx::copy`, or `bgfx::makeRef`.
	///
	/// @attention It is illegal to create this structure on stack and pass it to any bgfx API.
	/// </summary>
	public unsafe partial struct Memory
	{
		/// <summary>
		/// Pointer to data.
		/// </summary>
		public byte* Data;

		/// <summary>
		/// Data size.
		/// </summary>
		public uint Size;
	}

	/// <summary>
	/// Transient index buffer.
	/// </summary>
	public unsafe partial struct TransientIndexBuffer
	{
		/// <summary>
		/// Pointer to data.
		/// </summary>
		public byte* Data;

		/// <summary>
		/// Data size.
		/// </summary>
		public uint Size;

		/// <summary>
		/// First index.
		/// </summary>
		public uint StartIndex;

		/// <summary>
		/// Index buffer handle.
		/// </summary>
		public IndexBufferHandle Handle;

		/// <summary>
		/// Index buffer format is 16-bits if true, otherwise it is 32-bit.
		/// </summary>
		public bool IsIndex16
		{
			get => isIndex16 != 0;
			set => isIndex16 = value ? (byte)1 : (byte)0;
		}

		private byte isIndex16;
	}

	/// <summary>
	/// Transient vertex buffer.
	/// </summary>
	public unsafe partial struct TransientVertexBuffer
	{
		/// <summary>
		/// Pointer to data.
		/// </summary>
		public byte* Data;

		/// <summary>
		/// Data size.
		/// </summary>
		public uint Size;

		/// <summary>
		/// First vertex.
		/// </summary>
		public uint StartVertex;

		/// <summary>
		/// Vertex stride.
		/// </summary>
		public ushort Stride;

		/// <summary>
		/// Vertex buffer handle.
		/// </summary>
		public VertexBufferHandle Handle;

		/// <summary>
		/// Vertex layout handle.
		/// </summary>
		public VertexLayoutHandle LayoutHandle;
	}

	/// <summary>
	/// Instance data buffer info.
	/// </summary>
	public unsafe partial struct InstanceDataBuffer
	{
		/// <summary>
		/// Pointer to data.
		/// </summary>
		public byte* Data;

		/// <summary>
		/// Data size.
		/// </summary>
		public uint Size;

		/// <summary>
		/// Offset in vertex buffer.
		/// </summary>
		public uint Offset;

		/// <summary>
		/// Number of instances.
		/// </summary>
		public uint Num;

		/// <summary>
		/// Vertex buffer stride.
		/// </summary>
		public ushort Stride;

		/// <summary>
		/// Vertex buffer object handle.
		/// </summary>
		public VertexBufferHandle Handle;
	}

	/// <summary>
	/// Region of a texture, used as the source or destination of a blit, or as
	/// the region handed to `bgfx::read`.
	///
	/// Every field defaults to zero, and zero always means "the natural whole".
	/// `{ .handle = tex }` therefore addresses all of mip 0.
	/// </summary>
	public unsafe partial struct TextureRegion
	{
		/// <summary>
		/// Texture handle.
		/// </summary>
		public TextureHandle Handle;

		/// <summary>
		/// Mip level.
		/// </summary>
		public byte Mip;

		/// <summary>
		/// X position of the region.
		/// </summary>
		public ushort X;

		/// <summary>
		/// Y position of the region.
		/// </summary>
		public ushort Y;

		/// <summary>
		/// If texture is 2D this should be 0. If the texture is a cube map
		/// this is the cube face, for a 2D array it is the layer, and for a
		/// 3D texture it is the Z position.
		/// </summary>
		public ushort Z;

		/// <summary>
		/// Width of the region. 0 uses the rest of the mip from `x`.
		/// </summary>
		public ushort Width;

		/// <summary>
		/// Height of the region. 0 uses the rest of the mip from `y`.
		/// </summary>
		public ushort Height;

		/// <summary>
		/// Depth of the region for a 3D texture, or the number of layers or
		/// cube faces otherwise. 0 uses the rest from `z`.
		/// </summary>
		public ushort Depth;
	}

	/// <summary>
	/// Region of a buffer, used as the source or destination of a blit, or as the
	/// region handed to `bgfx::read`.
	///
	/// `rowPitch` and `slicePitch` describe how texture data is laid out in the
	/// buffer, and are ignored when the other end of the blit is also a buffer.
	/// Both are in bytes, and 0 selects the tightly packed layout: a row pitch of
	/// the region width in blocks multiplied by the block size, and a slice pitch
	/// of that row pitch multiplied by the region height in blocks.
	///
	/// A pitch the backend cannot copy natively is repacked by bgfx, which costs
	/// an extra pass over the data. `Caps::Limits::blitRowPitchAlign` and
	/// `blitOffsetAlign` report what the backend copies directly, and
	/// `BufferRegion::init` fills in a layout that matches them.
	/// </summary>
	public unsafe partial struct BufferRegion
	{
		/// <summary>
		/// Buffer handle.
		/// </summary>
		public BufferHandle Handle;

		/// <summary>
		/// Byte offset into the buffer.
		/// </summary>
		public uint Offset;

		/// <summary>
		/// Number of bytes. Only used when both ends of a blit are
		/// buffers, or by `bgfx::read`. 0 uses the rest of the buffer.
		/// </summary>
		public uint Size;

		/// <summary>
		/// Distance in bytes between the start of two consecutive rows
		/// of blocks. 0 is tightly packed.
		/// </summary>
		public uint RowPitch;

		/// <summary>
		/// Distance in bytes between the start of two consecutive
		/// slices, layers or cube faces. 0 is tightly packed.
		/// </summary>
		public uint SlicePitch;
	}

	/// <summary>
	/// Texture info.
	/// </summary>
	public unsafe partial struct TextureInfo
	{
		/// <summary>
		/// Texture format.
		/// </summary>
		public TextureFormat Format;

		/// <summary>
		/// Total amount of bytes required to store texture.
		/// </summary>
		public uint StorageSize;

		/// <summary>
		/// Texture width.
		/// </summary>
		public ushort Width;

		/// <summary>
		/// Texture height.
		/// </summary>
		public ushort Height;

		/// <summary>
		/// Texture depth.
		/// </summary>
		public ushort Depth;

		/// <summary>
		/// Number of layers in texture array.
		/// </summary>
		public ushort NumLayers;

		/// <summary>
		/// Number of MIP maps.
		/// </summary>
		public byte NumMips;

		/// <summary>
		/// Format bits per pixel.
		/// </summary>
		public byte BitsPerPixel;

		/// <summary>
		/// Texture is cubemap.
		/// </summary>
		public bool CubeMap
		{
			get => cubeMap != 0;
			set => cubeMap = value ? (byte)1 : (byte)0;
		}

		private byte cubeMap;
	}

	/// <summary>
	/// Video decoder initialization. Serialized into the Memory passed to
	/// `createTexture2D`. When the memory blob begins with `magic`, bgfx
	/// infers the texture is a video decode destination (the caller need not set
	/// any extra texture flag). Everything else the renderer needs about the
	/// stream (chroma format, bit depth, profile, level, coded dimensions, DPB
	/// layout, color metadata) is parsed out of the codec parameter sets at
	/// create time.
	/// </summary>
	public unsafe partial struct VideoDecoderInit
	{
		/// <summary>
		/// Structure magic. Must be `BX_MAKEFOURCC('V', 'D', 'I', 0x0)`.
		/// </summary>
		public uint Magic;

		/// <summary>
		/// Video codec. See: `VideoCodec::Enum`.
		/// </summary>
		public VideoCodec Codec;

		/// <summary>
		/// Codec parameter sets (Annex B for H.264/H.265, OBUs for AV1).
		/// </summary>
		public byte* ParameterSets;

		/// <summary>
		/// Parameter sets size in bytes.
		/// </summary>
		public uint ParameterSetsSize;

		/// <summary>
		/// Soft cap (in bytes) on the streaming access-unit FIFO (when
		/// `BGFX_VIDEO_DECODER_INIT_RETAIN` is NOT set). 0 selects the
		/// default. Ignored in RETAIN mode (the retain cache is unbounded).
		/// </summary>
		public uint CachedAuBytes;

		/// <summary>
		/// Decoder lifetime flags. See: `BGFX_VIDEO_DECODER_INIT_*`.
		/// </summary>
		public VideoDecoderInitFlags Flags;
	}

	/// <summary>
	/// One access unit entry inside a `VideoDecoderFrame` batch. The bitstream
	/// for the AU lives at offset `Σ aus[0..ii].size` inside the frame's
	/// `bitstream` buffer (access units are stored back-to-back in decode /
	/// submission order).
	/// </summary>
	public unsafe partial struct VideoDecoderAu
	{
		/// <summary>
		/// Access unit size in bytes.
		/// </summary>
		public uint Size;

		/// <summary>
		/// Presentation timestamp in microseconds for this access unit (container-provided).
		/// </summary>
		public long PtsUs;
	}

	/// <summary>
	/// Video decoder per-frame submission. Serialized into the Memory passed
	/// to `updateTexture2D` for a video decode destination texture. The
	/// renderer parses the slice / tile-group header out of the bitstream and
	/// translates it to the backend-specific decoder arguments.
	///
	/// A single call may submit a batch of access units: `bitstream` is the
	/// back-to-back concatenation of `numAus` access units, and `aus[ii]`
	/// holds the size and PTS of each. AUs are enqueued in array order
	/// (which is the codec's decode order). Set `numAus == 0` (and
	/// `bitstream == NULL`) for a presentation-only tick that only advances
	/// the playback clock.
	///
	/// The `bitstream` and `aus` pointers must remain valid until bgfx has
	/// consumed the submission (`bgfx::copy` only deep-copies the
	/// `VideoDecoderFrame` struct itself, not the buffers it references).
	/// </summary>
	public unsafe partial struct VideoDecoderFrame
	{
		/// <summary>
		/// Structure magic. Must be `BX_MAKEFOURCC('V', 'D', 'F', 0x0)`.
		/// </summary>
		public uint Magic;

		/// <summary>
		/// Concatenated access-unit bitstream (decode order). NULL for presentation-only ticks.
		/// </summary>
		public byte* Bitstream;

		/// <summary>
		/// Per-AU size and PTS array. NULL when `numAus == 0`.
		/// </summary>
		public VideoDecoderAu* Aus;

		/// <summary>
		/// Number of access units in this batch. 0 for presentation-only ticks.
		/// </summary>
		public uint NumAus;

		/// <summary>
		/// Current playback wall-clock time. Driver dispatches the picture whose `ptsUs`
		/// best matches. Must be monotonically non-decreasing between non-`SET` calls.
		/// </summary>
		public long PresentationTimeUs;

		/// <summary>
		/// Per-frame submission flags. See: `BGFX_VIDEO_DECODE_FRAME_*`.
		/// </summary>
		public VideoDecodeFrameFlags Flags;
	}

	/// <summary>
	/// Uniform info.
	/// </summary>
	public unsafe partial struct UniformInfo
	{
		/// <summary>
		/// Uniform name.
		/// </summary>
		public fixed byte Name[256];

		/// <summary>
		/// Uniform type.
		/// </summary>
		public UniformType Type;

		/// <summary>
		/// Number of elements in array.
		/// </summary>
		public ushort Num;
	}

	/// <summary>
	/// Frame buffer texture attachment info.
	/// </summary>
	public unsafe partial struct Attachment
	{
		/// <summary>
		/// Attachment access. See `Access::Enum`.
		/// </summary>
		public Access Access;

		/// <summary>
		/// Render target texture handle.
		/// </summary>
		public TextureHandle Handle;

		/// <summary>
		/// Mip level.
		/// </summary>
		public ushort Mip;

		/// <summary>
		/// Cubemap side or depth layer/slice to use.
		/// </summary>
		public ushort Layer;

		/// <summary>
		/// Number of texture layer/slice(s) in array to use.
		/// </summary>
		public ushort NumLayers;

		/// <summary>
		/// Attachment flags. See: `BGFX_ATTACHMENT_*`
		/// </summary>
		public AttachmentFlags Flags;
	}

	/// <summary>
	/// Transform data.
	/// </summary>
	public unsafe partial struct Transform
	{
		/// <summary>
		/// Pointer to first 4x4 matrix.
		/// </summary>
		public float* Data;

		/// <summary>
		/// Number of matrices.
		/// </summary>
		public ushort Num;
	}

	/// <summary>
	/// View stats.
	/// </summary>
	public unsafe partial struct ViewStats
	{
		/// <summary>
		/// View name.
		/// </summary>
		public fixed byte Name[256];

		/// <summary>
		/// View id.
		/// </summary>
		public ushort View;

		/// <summary>
		/// View stats type.
		/// </summary>
		public ViewStatsType Type;

		/// <summary>
		/// CPU (submit) begin time.
		/// </summary>
		public long CpuTimeBegin;

		/// <summary>
		/// CPU (submit) end time.
		/// </summary>
		public long CpuTimeEnd;

		/// <summary>
		/// GPU begin time.
		/// </summary>
		public long GpuTimeBegin;

		/// <summary>
		/// GPU end time.
		/// </summary>
		public long GpuTimeEnd;

		/// <summary>
		/// Frame which generated gpuTimeBegin, gpuTimeEnd.
		/// </summary>
		public uint GpuFrameNum;
	}

	/// <summary>
	/// Encoder stats.
	/// </summary>
	public unsafe partial struct EncoderStats
	{
		/// <summary>
		/// Encoder thread CPU submit begin time.
		/// </summary>
		public long CpuTimeBegin;

		/// <summary>
		/// Encoder thread CPU submit end time.
		/// </summary>
		public long CpuTimeEnd;
	}

	/// <summary>
	/// Renderer statistics data.
	///
	/// @remarks All time values are high-resolution timestamps, while
	/// time frequencies define timestamps-per-second for that hardware.
	/// </summary>
	public unsafe partial struct Stats
	{
		/// <summary>
		/// CPU time between two `bgfx::frame` calls.
		/// </summary>
		public long CpuTimeFrame;

		/// <summary>
		/// Render thread CPU submit begin time.
		/// </summary>
		public long CpuTimeBegin;

		/// <summary>
		/// Render thread CPU submit end time.
		/// </summary>
		public long CpuTimeEnd;

		/// <summary>
		/// CPU timer frequency. Timestamps-per-second
		/// </summary>
		public long CpuTimerFreq;

		/// <summary>
		/// GPU frame begin time.
		/// </summary>
		public long GpuTimeBegin;

		/// <summary>
		/// GPU frame end time.
		/// </summary>
		public long GpuTimeEnd;

		/// <summary>
		/// GPU timer frequency.
		/// </summary>
		public long GpuTimerFreq;

		/// <summary>
		/// Time spent waiting for render backend thread to finish issuing draw commands to underlying graphics API.
		/// </summary>
		public long WaitRender;

		/// <summary>
		/// Time spent waiting for submit thread to advance to next frame.
		/// </summary>
		public long WaitSubmit;

		/// <summary>
		/// Time `bgfx::frame` slept in low latency mode.
		/// </summary>
		public long LatencySleep;

		/// <summary>
		/// Time from simulation start until GPU finished the frame.
		/// </summary>
		public long LatencyTotal;

		/// <summary>
		/// Simulation, API thread time between `bgfx::frame` calls.
		/// </summary>
		public long LatencySimulation;

		/// <summary>
		/// Render thread time issuing the frame to the graphics API.
		/// </summary>
		public long LatencyRenderSubmit;

		/// <summary>
		/// Time spent in present.
		/// </summary>
		public long LatencyPresent;

		/// <summary>
		/// Time between present and GPU starting the frame.
		/// </summary>
		public long LatencyQueue;

		/// <summary>
		/// GPU time from start to end of the frame.
		/// </summary>
		public long LatencyGpu;

		/// <summary>
		/// Number of draw calls submitted.
		/// </summary>
		public uint NumDraw;

		/// <summary>
		/// Number of compute calls submitted.
		/// </summary>
		public uint NumCompute;

		/// <summary>
		/// Number of blit calls submitted.
		/// </summary>
		public uint NumBlit;

		/// <summary>
		/// Number of buffer to texture blit calls that had to be repacked,
		/// because `BufferRegion::rowPitch` or `offset` didn't match
		/// `Caps::Limits::blitRowPitchAlign` or `blitOffsetAlign`.
		/// </summary>
		public uint NumBlitRepack;

		/// <summary>
		/// Highest number of draw+compute calls requested in a single
		/// frame so far (peak demand, before any were dropped). Useful
		/// to tune `Init::Limits::numDrawCalls`.
		/// </summary>
		public uint NumDrawCallsPeak;

		/// <summary>
		/// GPU driver latency.
		/// </summary>
		public uint MaxGpuLatency;

		/// <summary>
		/// Frame which generated gpuTimeBegin, gpuTimeEnd.
		/// </summary>
		public uint GpuFrameNum;

		/// <summary>
		/// Number of used dynamic index buffers.
		/// </summary>
		public ushort NumDynamicIndexBuffers;

		/// <summary>
		/// Number of used dynamic vertex buffers.
		/// </summary>
		public ushort NumDynamicVertexBuffers;

		/// <summary>
		/// Number of used frame buffers.
		/// </summary>
		public ushort NumFrameBuffers;

		/// <summary>
		/// Number of used index buffers.
		/// </summary>
		public ushort NumIndexBuffers;

		/// <summary>
		/// Number of used occlusion queries.
		/// </summary>
		public ushort NumOcclusionQueries;

		/// <summary>
		/// Number of used programs.
		/// </summary>
		public ushort NumPrograms;

		/// <summary>
		/// Number of used shaders.
		/// </summary>
		public ushort NumShaders;

		/// <summary>
		/// Number of used textures.
		/// </summary>
		public ushort NumTextures;

		/// <summary>
		/// Number of used uniforms.
		/// </summary>
		public ushort NumUniforms;

		/// <summary>
		/// Number of used vertex buffers.
		/// </summary>
		public ushort NumVertexBuffers;

		/// <summary>
		/// Number of used vertex layouts.
		/// </summary>
		public ushort NumVertexLayouts;

		/// <summary>
		/// Estimate of texture memory used.
		/// </summary>
		public long TextureMemoryUsed;

		/// <summary>
		/// Estimate of render target memory used.
		/// </summary>
		public long RtMemoryUsed;

		/// <summary>
		/// Amount of transient vertex buffer used.
		/// </summary>
		public int TransientVbUsed;

		/// <summary>
		/// Amount of transient index buffer used.
		/// </summary>
		public int TransientIbUsed;

		/// <summary>
		/// Number of primitives rendered.
		/// </summary>
		public fixed uint NumPrims[5];

		/// <summary>
		/// Maximum available GPU memory for application.
		/// </summary>
		public long GpuMemoryMax;

		/// <summary>
		/// Amount of GPU memory used by the application.
		/// </summary>
		public long GpuMemoryUsed;

		/// <summary>
		/// Backbuffer width in pixels.
		/// </summary>
		public ushort Width;

		/// <summary>
		/// Backbuffer height in pixels.
		/// </summary>
		public ushort Height;

		/// <summary>
		/// Debug text width in characters.
		/// </summary>
		public ushort TextWidth;

		/// <summary>
		/// Debug text height in characters.
		/// </summary>
		public ushort TextHeight;

		/// <summary>
		/// Number of view stats. View has one for each type of work
		/// submitted to it. See: `bgfx::ViewStatsType`
		/// </summary>
		public ushort NumViewStats;

		/// <summary>
		/// Array of View stats.
		/// </summary>
		public ViewStats* ViewStats;

		/// <summary>
		/// Number of encoders used during frame.
		/// </summary>
		public byte NumEncoders;

		/// <summary>
		/// Array of encoder stats.
		/// </summary>
		public EncoderStats* EncoderStats;

		/// <summary>
		/// The frame's transient textures' memory
		/// (`bgfx::allocTransientTexture2D`, 3D, Cube), each its own:
		/// the renderer's sizes where it aliases them
		/// (`BGFX_CAPS_TEXTURE_ALIASING`), else an estimate.
		/// </summary>
		public long TransientTextureMemoryUsed;

		/// <summary>
		/// The frame's transient textures' memory placed by their
		/// lifetimes (their first use to their last, in the views'
		/// order), sharing it where they don't overlap: the memory
		/// the renderer needed where it aliases them, else an estimate.
		/// </summary>
		public long TransientTextureMemoryAliased;

		/// <summary>
		/// GPU memory allocated, by type (`bgfx::MemoryType`): what the
		/// renderer allocated where it reports it, else an estimate
		/// (textures and render targets) or -INT64_MAX (not reported).
		/// </summary>
		public fixed long MemoryUsed[7];
	}

	/// <summary>
	/// Vertex layout.
	/// </summary>
	public unsafe partial struct VertexLayout
	{
		/// <summary>
		/// Hash.
		/// </summary>
		public uint Hash;

		/// <summary>
		/// Stride.
		/// </summary>
		public ushort Stride;

		/// <summary>
		/// Attribute offsets.
		/// </summary>
		public fixed ushort Offset[26];

		/// <summary>
		/// Used attributes.
		/// </summary>
		public fixed ushort Attributes[26];
	}

	/// <summary>
	/// Encoders are used for submitting draw calls from multiple threads. Only one encoder
	/// per thread should be used. Use `bgfx::begin()` to obtain an encoder for a thread.
	/// </summary>
	public partial struct Encoder
	{
		/// <summary>
		/// What bgfx handed out, opaque.
		/// </summary>
		public IntPtr Ptr;

		/// <summary>
		/// Whether bgfx handed one out. Not when its pool is spent.
		/// </summary>
		public bool IsValid => Ptr != IntPtr.Zero;
	}

	/// <summary>
	/// A dynamic index buffer handle.
	/// </summary>
	public partial struct DynamicIndexBufferHandle
	{
		/// <summary>
		/// Index of the dynamic index buffer in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static DynamicIndexBufferHandle Invalid => new DynamicIndexBufferHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A dynamic vertex buffer handle.
	/// </summary>
	public partial struct DynamicVertexBufferHandle
	{
		/// <summary>
		/// Index of the dynamic vertex buffer in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static DynamicVertexBufferHandle Invalid => new DynamicVertexBufferHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A frame buffer handle.
	/// </summary>
	public partial struct FrameBufferHandle
	{
		/// <summary>
		/// Index of the frame buffer in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static FrameBufferHandle Invalid => new FrameBufferHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A index buffer handle.
	/// </summary>
	public partial struct IndexBufferHandle
	{
		/// <summary>
		/// Index of the index buffer in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static IndexBufferHandle Invalid => new IndexBufferHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A indirect buffer handle.
	/// </summary>
	public partial struct IndirectBufferHandle
	{
		/// <summary>
		/// Index of the indirect buffer in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static IndirectBufferHandle Invalid => new IndirectBufferHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A occlusion query handle.
	/// </summary>
	public partial struct OcclusionQueryHandle
	{
		/// <summary>
		/// Index of the occlusion query in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static OcclusionQueryHandle Invalid => new OcclusionQueryHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A program handle.
	/// </summary>
	public partial struct ProgramHandle
	{
		/// <summary>
		/// Index of the program in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static ProgramHandle Invalid => new ProgramHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A shader handle.
	/// </summary>
	public partial struct ShaderHandle
	{
		/// <summary>
		/// Index of the shader in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static ShaderHandle Invalid => new ShaderHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A texture handle.
	/// </summary>
	public partial struct TextureHandle
	{
		/// <summary>
		/// Index of the texture in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static TextureHandle Invalid => new TextureHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A uniform handle.
	/// </summary>
	public partial struct UniformHandle
	{
		/// <summary>
		/// Index of the uniform in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static UniformHandle Invalid => new UniformHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A vertex buffer handle.
	/// </summary>
	public partial struct VertexBufferHandle
	{
		/// <summary>
		/// Index of the vertex buffer in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static VertexBufferHandle Invalid => new VertexBufferHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A vertex layout handle.
	/// </summary>
	public partial struct VertexLayoutHandle
	{
		/// <summary>
		/// Index of the vertex layout in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static VertexLayoutHandle Invalid => new VertexLayoutHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}

	/// <summary>
	/// A buffer handle.
	/// </summary>
	public partial struct BufferHandle
	{
		/// <summary>
		/// Index of the buffer in bgfx's pool, `UInt16.MaxValue` for &lt;see cref="Invalid"/&gt;.
		/// </summary>
		public ushort Idx;

		/// <summary>
		/// Which kind of buffer &lt;see cref="Idx"/&gt; indexes.
		/// </summary>
		public ushort Type;

		/// <summary>
		/// The handle that refers to nothing, `BGFX_INVALID_HANDLE`. Creation returns it on failure.
		/// </summary>
		public static BufferHandle Invalid => new BufferHandle { Idx = UInt16.MaxValue };

		/// <summary>
		/// Whether the handle refers to something, that is, isn't <see cref="Invalid"/>.
		/// </summary>
		public bool IsValid => Idx != UInt16.MaxValue;
	}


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
		/// <remarks>The returned <see cref="EncoderScope"/> ends it when it's disposed, on this thread and once: <c>using (var scope = bgfx.BeginScope())</c>.</remarks>
		///
		public static EncoderScope BeginScope(bool forceNewEncoder = false)
			=> new EncoderScope(forceNewEncoder);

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

	/// <summary>
	/// A <see cref="Encoder"/> for the length of a scope, ended when the scope is
	/// disposed: once, and on the thread that began it. A ref struct, so it can't be kept in a
	/// field, captured by a lambda, or carried across an await. It has the methods of what it
	/// holds, but not the one that ends it, which is <see cref="Dispose"/>.
	/// </summary>
	/// <remarks>
	/// <c>using (var scope = bgfx.BeginScope())</c> needs C# 8 or later. With C# 7.3,
	/// call <see cref="Dispose"/> in a <c>finally</c>.
	/// </remarks>
	public readonly ref struct EncoderScope
	{
		private readonly Encoder encoder;

		// Begins what it holds, so it never holds one that something else can end.
		internal EncoderScope(bool forceNewEncoder)
		{
			encoder = bgfx.Native.encoder_begin(forceNewEncoder);
		}

		/// <summary>
		/// Whether bgfx handed one out. Not when its pool is spent, and then the scope's methods
		/// mustn't be called, and disposing it ends nothing.
		/// </summary>
		public bool IsValid => encoder.IsValid;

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
		/// <remarks>
		/// Ends nothing when bgfx handed out nothing. Call it once, which <c>using</c> does.
		/// </remarks>
		public void Dispose()
		{
			if (encoder.IsValid)
			{
				bgfx.Native.encoder_end(encoder);
			}
		}

		/// <summary>
		/// Sets a debug marker. This allows you to group graphics calls together for easy browsing in
		/// graphics debugging tools.
		/// </summary>
		///
		/// <param name="name">Marker name.</param>
		///
		public void SetMarker(string name)
			=> bgfx.Native.encoder_set_marker(encoder, name, int.MaxValue);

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
			=> bgfx.Native.encoder_set_state(encoder, (ulong)state, rgba);

		/// <summary>
		/// Set condition for rendering.
		/// </summary>
		///
		/// <param name="handle">Occlusion query handle.</param>
		/// <param name="visible">Render if occlusion query is visible.</param>
		///
		public void SetCondition(OcclusionQueryHandle handle, bool visible)
			=> bgfx.Native.encoder_set_condition(encoder, handle, visible);

		/// <summary>
		/// Set stencil test state.
		/// </summary>
		///
		/// <param name="fstencil">Front stencil state.</param>
		/// <param name="bstencil">Back stencil state. If back is set to `BGFX_STENCIL_NONE` fstencil is applied to both front and back facing primitives.</param>
		///
		public void SetStencil(StencilFlags fstencil, StencilFlags bstencil = StencilFlags.None)
			=> bgfx.Native.encoder_set_stencil(encoder, (uint)fstencil, (uint)bstencil);

		/// <summary>
		/// Set multisample coverage mask for draw primitive. Samples whose bit is clear
		/// in the mask are never written, regardless of the coverage the rasterizer
		/// computes. Only has an effect when rendering to a multisampled target.
		/// </summary>
		///
		/// <param name="mask">Sample coverage mask.</param>
		///
		public void SetSampleMask(uint mask = uint.MaxValue)
			=> bgfx.Native.encoder_set_sample_mask(encoder, mask);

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
			=> bgfx.Native.encoder_set_scissor(encoder, x, y, width, height);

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
			=> bgfx.Native.encoder_set_scissor_cached(encoder, cache);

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
			=> bgfx.Native.encoder_set_depth_control(encoder, constant, slopeScale, clamp, depthClamp);

		/// <summary>
		/// Set depth control from depth-control cache for draw primitive.
		/// </summary>
		///
		/// <param name="cache">Index in depth control cache.</param>
		///
		public void SetDepthControl(ushort cache = ushort.MaxValue)
			=> bgfx.Native.encoder_set_depth_control_cached(encoder, cache);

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
			=> bgfx.Native.encoder_set_transform(encoder, mtx, num);

		/// <summary>
		///  Set model matrix from matrix cache for draw primitive.
		/// </summary>
		///
		/// <param name="cache">Index in matrix cache.</param>
		/// <param name="num">Number of matrices from cache.</param>
		///
		public void SetTransform(uint cache, ushort num = 1)
			=> bgfx.Native.encoder_set_transform_cached(encoder, cache, num);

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
			=> bgfx.Native.encoder_alloc_transform(encoder, out transform, num);

		/// <summary>
		/// Set shader uniform parameter for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Uniform.</param>
		/// <param name="value">Pointer to uniform data.</param>
		/// <param name="num">Number of elements. Passing `UINT16_MAX` will use the num passed on uniform creation.</param>
		///
		public unsafe void SetUniform(UniformHandle handle, void* value, ushort num = 1)
			=> bgfx.Native.encoder_set_uniform(encoder, handle, value, num);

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
			=> bgfx.Native.encoder_set_uniform_ref(encoder, handle, value, num);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public void SetIndexBuffer(IndexBufferHandle handle, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.encoder_set_index_buffer(encoder, handle, firstIndex, numIndices);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Dynamic index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public void SetIndexBuffer(DynamicIndexBufferHandle handle, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.encoder_set_dynamic_index_buffer(encoder, handle, firstIndex, numIndices);

		/// <summary>
		/// Set index buffer for draw primitive.
		/// </summary>
		///
		/// <param name="tib">Transient index buffer.</param>
		/// <param name="firstIndex">First index to render.</param>
		/// <param name="numIndices">Number of indices to render.</param>
		///
		public void SetIndexBuffer(in TransientIndexBuffer tib, uint firstIndex = 0, uint numIndices = uint.MaxValue)
			=> bgfx.Native.encoder_set_transient_index_buffer(encoder, in tib, firstIndex, numIndices);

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
			=> bgfx.Native.encoder_set_vertex_buffer(encoder, stream, handle, startVertex, numVertices);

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
			=> bgfx.Native.encoder_set_vertex_buffer_with_layout(encoder, stream, handle, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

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
			=> bgfx.Native.encoder_set_dynamic_vertex_buffer(encoder, stream, handle, startVertex, numVertices);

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
			=> bgfx.Native.encoder_set_dynamic_vertex_buffer_with_layout(encoder, stream, handle, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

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
			=> bgfx.Native.encoder_set_transient_vertex_buffer(encoder, stream, in tvb, startVertex, numVertices);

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
			=> bgfx.Native.encoder_set_transient_vertex_buffer_with_layout(encoder, stream, in tvb, startVertex, numVertices, layoutHandle ?? VertexLayoutHandle.Invalid);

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
			=> bgfx.Native.encoder_set_vertex_count(encoder, numVertices);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="idb">Transient instance data buffer.</param>
		/// <param name="start">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public void SetInstanceDataBuffer(in InstanceDataBuffer idb, uint start = 0, uint num = uint.MaxValue)
			=> bgfx.Native.encoder_set_instance_data_buffer(encoder, in idb, start, num);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Vertex buffer.</param>
		/// <param name="startVertex">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public void SetInstanceDataBuffer(VertexBufferHandle handle, uint startVertex, uint num)
			=> bgfx.Native.encoder_set_instance_data_from_vertex_buffer(encoder, handle, startVertex, num);

		/// <summary>
		/// Set instance data buffer for draw primitive.
		/// </summary>
		///
		/// <param name="handle">Dynamic vertex buffer.</param>
		/// <param name="startVertex">First instance data.</param>
		/// <param name="num">Number of data instances.</param>
		///
		public void SetInstanceDataBuffer(DynamicVertexBufferHandle handle, uint startVertex, uint num)
			=> bgfx.Native.encoder_set_instance_data_from_dynamic_vertex_buffer(encoder, handle, startVertex, num);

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
			=> bgfx.Native.encoder_set_instance_count(encoder, numInstances);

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
			=> bgfx.Native.encoder_set_texture(encoder, stage, sampler, handle, (uint)flags);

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
			=> bgfx.Native.encoder_set_texture_view(encoder, stage, sampler, handle, firstLayer, numLayers, firstMip, numMips, (uint)flags, lodMin, lodMax);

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
			=> bgfx.Native.encoder_touch(encoder, id);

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
			=> bgfx.Native.encoder_submit(encoder, id, program, depth, (byte)flags);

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
			=> bgfx.Native.encoder_submit_occlusion_query(encoder, id, program, occlusionQuery, depth, (byte)flags);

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
			=> bgfx.Native.encoder_submit_indirect(encoder, id, program, indirectHandle, start, num, depth, (byte)flags);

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
			=> bgfx.Native.encoder_submit_indirect_count(encoder, id, program, indirectHandle, start, numHandle, numIndex, numMax, depth, (byte)flags);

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
			=> bgfx.Native.encoder_set_compute_index_buffer(encoder, stage, handle, access, offset, size);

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
			=> bgfx.Native.encoder_set_compute_vertex_buffer(encoder, stage, handle, access, offset, size);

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
			=> bgfx.Native.encoder_set_compute_dynamic_index_buffer(encoder, stage, handle, access, offset, size);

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
			=> bgfx.Native.encoder_set_compute_dynamic_vertex_buffer(encoder, stage, handle, access, offset, size);

		/// <summary>
		/// Set compute indirect buffer.
		/// </summary>
		///
		/// <param name="stage">Compute stage.</param>
		/// <param name="handle">Indirect buffer handle.</param>
		/// <param name="access">Buffer access. See `Access::Enum`.</param>
		///
		public void SetBuffer(byte stage, IndirectBufferHandle handle, Access access)
			=> bgfx.Native.encoder_set_compute_indirect_buffer(encoder, stage, handle, access);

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
			=> bgfx.Native.encoder_set_image(encoder, stage, handle, mip, access, format);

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
			=> bgfx.Native.encoder_set_image_view(encoder, stage, handle, firstLayer, numLayers, mip, access, format);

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
			=> bgfx.Native.encoder_dispatch(encoder, id, program, numX, numY, numZ, (byte)flags);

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
			=> bgfx.Native.encoder_dispatch_indirect(encoder, id, program, indirectHandle, start, num, (byte)flags);

		/// <summary>
		/// Discard previously set state for draw or compute call.
		/// </summary>
		///
		/// <param name="flags">Discard or preserve states. See `BGFX_DISCARD_*`.</param>
		///
		public void Discard(DiscardFlags flags = DiscardFlags.All)
			=> bgfx.Native.encoder_discard(encoder, (byte)flags);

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
			=> bgfx.Native.encoder_blit(encoder, id, in dst, in src);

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
			=> bgfx.Native.encoder_blit_buffer(encoder, id, in dst, in src);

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
			=> bgfx.Native.encoder_blit_to_buffer(encoder, id, in dst, in src);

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
			=> bgfx.Native.encoder_blit_from_buffer(encoder, id, in dst, in src);
	}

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
	}

	/// <summary>
	/// Callback interface to implement application specific behavior.
	/// Cached items are currently used for OpenGL and Direct3D 12 binary
	/// shaders.
	///
	/// @remarks
	///   `fatal` and `traceVargs` callbacks can be called from any thread. Other
	///   callbacks are called from the render thread.
	///
	///   `fatal`, `traceVargs`, and `screenShot` must be implemented. Other
	///   callbacks have default implementation: profiler, and capture callbacks
	///   do nothing, nothing is cached, and `parallelFor` processes all elements
	///   on calling thread.
	/// </summary>
	/// <remarks>
	/// Derive from it, and hand it to bgfx with <see cref="Init.Callback"/>.
	/// A virtual method the class doesn't override isn't called: bgfx does what it would.
	/// bgfx calls it from native code, which an exception thrown from one of its methods can't
	/// unwind through: it ends the process with <see cref="Environment.FailFast(string, Exception)"/>.
	/// Once handed to bgfx, it's kept for as long as the process runs.
	/// </remarks>
	public abstract unsafe class Callback
	{
		/// <summary>
		/// This callback is called on unrecoverable errors.
		/// It's not safe to continue (Excluding code `Fatal::DebugCheck`),
		/// inform the user and terminate the application.
		///
		/// @remarks
		///   Not thread safe and it can be called from any thread.
		/// </summary>
		///
		/// <param name="filePath">File path where fatal message was generated.</param>
		/// <param name="line">Line where fatal message was generated.</param>
		/// <param name="code">Fatal error code.</param>
		/// <param name="str">More information about error.</param>
		///
		protected abstract void Fatal(string filePath, ushort line, Fatal code, string str);

		/// <summary>
		/// Print debug message.
		///
		/// @remarks
		///   Not thread safe and it can be called from any thread.
		/// </summary>
		///
		/// <param name="filePath">File path where debug message was generated.</param>
		/// <param name="line">Line where debug message was generated.</param>
		/// <param name="message">The message, formatted by the C runtime's `vsnprintf`.</param>
		///
		protected abstract void Trace(string filePath, ushort line, string message);

		/// <summary>
		/// Profiler region begin.
		///
		/// @remarks
		///   Not thread safe and it can be called from any thread.
		/// </summary>
		///
		/// <param name="name">Region name, contains dynamic string.</param>
		/// <param name="abgr">Color of profiler region.</param>
		/// <param name="filePath">File path where `profilerBegin` was called.</param>
		/// <param name="line">Line where `profilerBegin` was called.</param>
		///
		protected virtual void ProfilerBegin(string name, uint abgr, string filePath, ushort line)
		{
		}

		/// <summary>
		/// Profiler region begin with string literal name.
		///
		/// @remarks
		///   Not thread safe and it can be called from any thread.
		/// </summary>
		///
		/// <param name="name">Region name, contains string literal.</param>
		/// <param name="abgr">Color of profiler region.</param>
		/// <param name="filePath">File path where `profilerBeginLiteral` was called.</param>
		/// <param name="line">Line where `profilerBeginLiteral` was called.</param>
		///
		protected virtual void ProfilerBeginLiteral(string name, uint abgr, string filePath, ushort line)
		{
		}

		/// <summary>
		/// Profiler region end.
		///
		/// @remarks
		///   Not thread safe and it can be called from any thread.
		/// </summary>
		///
		protected virtual void ProfilerEnd()
		{
		}

		/// <summary>
		/// Returns the size of a cached item. Returns 0 if no cached item was
		/// found.
		/// </summary>
		///
		/// <param name="id">Cache id.</param>
		///
		/// <returns>Number of bytes to read.</returns>
		///
		protected virtual uint CacheReadSize(ulong id)
			=> 0;

		/// <summary>
		/// Read cached item.
		/// </summary>
		///
		/// <param name="id">Cache id.</param>
		/// <param name="data">Buffer where to read data; its length is the size of data to read.</param>
		///
		/// <returns>True if data is read.</returns>
		///
		protected virtual bool CacheRead(ulong id, Span<byte> data)
			=> false;

		/// <summary>
		/// Write cached item.
		/// </summary>
		///
		/// <param name="id">Cache id.</param>
		/// <param name="data">Data to write; its length is the size of data to write.</param>
		///
		protected virtual void CacheWrite(ulong id, ReadOnlySpan<byte> data)
		{
		}

		/// <summary>
		/// Screenshot captured. Screenshot format is always 4-byte BGRA.
		/// </summary>
		///
		/// <param name="filePath">File path.</param>
		/// <param name="width">Image width.</param>
		/// <param name="height">Image height.</param>
		/// <param name="pitch">Number of bytes to skip between the start of each horizontal line of the image.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="data">Image data; its length is the image size.</param>
		/// <param name="yflip">If true, image origin is bottom left.</param>
		///
		protected abstract void ScreenShot(string filePath, uint width, uint height, uint pitch, TextureFormat format, ReadOnlySpan<byte> data, bool yflip);

		/// <summary>
		/// Called when a video capture begins.
		/// </summary>
		///
		/// <param name="width">Image width.</param>
		/// <param name="height">Image height.</param>
		/// <param name="pitch">Number of bytes to skip between the start of each horizontal line of the image.</param>
		/// <param name="format">Texture format. See: `TextureFormat::Enum`.</param>
		/// <param name="yflip">If true, image origin is bottom left.</param>
		///
		protected virtual void CaptureBegin(uint width, uint height, uint pitch, TextureFormat format, bool yflip)
		{
		}

		/// <summary>
		/// Called when a video capture ends.
		/// </summary>
		///
		protected virtual void CaptureEnd()
		{
		}

		/// <summary>
		/// Captured frame.
		/// </summary>
		///
		/// <param name="data">Image data; its length is the image size.</param>
		///
		protected virtual void CaptureFrame(ReadOnlySpan<byte> data)
		{
		}

		/// <summary>
		/// Process `num` elements of work bgfx can do in parallel. Range
		/// [0, num) is split into pieces of at most `grain` elements, and `job`
		/// is called once for each piece, from any thread, in any order. Every
		/// element must be processed exactly once, and all calls of `job` must
		/// be completed before function returns.
		///
		/// bgfx doesn't create threads for this work. Implement this callback to
		/// run it on application's threads, or job system. Default
		/// implementation processes all elements on calling thread.
		///
		/// @remarks
		///   `job` doesn't call bgfx API. It might call graphics driver to compile
		///   shaders, and pipelines, which can take long time, and which needs
		///   stack of regular thread (not small stack of fiber).
		/// </summary>
		///
		/// <param name="num">Number of elements.</param>
		/// <param name="grain">Maximum number of elements per call of `job`.</param>
		/// <param name="job">Job function, with its user data.</param>
		///
		protected virtual void ParallelFor(uint num, uint grain, Job job)
			=> job.Invoke(0, num);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void FatalFn(IntPtr self, IntPtr filePath, ushort line, Fatal code, IntPtr str);

		private static void FatalThunk(IntPtr self, IntPtr filePath, ushort line, Fatal code, IntPtr str)
		{
			try
			{
				Of(self).Fatal(bgfx.LiteralToString(filePath), line, code, bgfx.Utf8ToString(str));
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void TraceVargsFn(IntPtr self, IntPtr filePath, ushort line, IntPtr format, IntPtr argList);

		private static void TraceVargsThunk(IntPtr self, IntPtr filePath, ushort line, IntPtr format, IntPtr argList)
		{
			try
			{
				Of(self).Trace(bgfx.LiteralToString(filePath), line, bgfx.FormatVargs(format, argList));
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void ProfilerBeginFn(IntPtr self, IntPtr name, uint abgr, IntPtr filePath, ushort line);

		private static void ProfilerBeginThunk(IntPtr self, IntPtr name, uint abgr, IntPtr filePath, ushort line)
		{
			try
			{
				Of(self).ProfilerBegin(bgfx.Utf8ToString(name), abgr, bgfx.LiteralToString(filePath), line);
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void ProfilerBeginLiteralFn(IntPtr self, IntPtr name, uint abgr, IntPtr filePath, ushort line);

		private static void ProfilerBeginLiteralThunk(IntPtr self, IntPtr name, uint abgr, IntPtr filePath, ushort line)
		{
			try
			{
				Of(self).ProfilerBeginLiteral(bgfx.LiteralToString(name), abgr, bgfx.LiteralToString(filePath), line);
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void ProfilerEndFn(IntPtr self);

		private static void ProfilerEndThunk(IntPtr self)
		{
			try
			{
				Of(self).ProfilerEnd();
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate uint CacheReadSizeFn(IntPtr self, ulong id);

		private static uint CacheReadSizeThunk(IntPtr self, ulong id)
		{
			try
			{
				return Of(self).CacheReadSize(id);
			}
			catch (Exception exception)
			{
				Threw(exception);
				return default;
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate byte CacheReadFn(IntPtr self, ulong id, IntPtr data, uint size);

		private static byte CacheReadThunk(IntPtr self, ulong id, IntPtr data, uint size)
		{
			try
			{
				return Of(self).CacheRead(id, new Span<byte>((void*)data, checked((int)size))) ? (byte)1 : (byte)0;
			}
			catch (Exception exception)
			{
				Threw(exception);
				return default;
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void CacheWriteFn(IntPtr self, ulong id, IntPtr data, uint size);

		private static void CacheWriteThunk(IntPtr self, ulong id, IntPtr data, uint size)
		{
			try
			{
				Of(self).CacheWrite(id, new ReadOnlySpan<byte>((void*)data, checked((int)size)));
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void ScreenShotFn(IntPtr self, IntPtr filePath, uint width, uint height, uint pitch, TextureFormat format, IntPtr data, uint size, byte yflip);

		private static void ScreenShotThunk(IntPtr self, IntPtr filePath, uint width, uint height, uint pitch, TextureFormat format, IntPtr data, uint size, byte yflip)
		{
			try
			{
				Of(self).ScreenShot(bgfx.Utf8ToString(filePath), width, height, pitch, format, new ReadOnlySpan<byte>((void*)data, checked((int)size)), yflip != 0);
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void CaptureBeginFn(IntPtr self, uint width, uint height, uint pitch, TextureFormat format, byte yflip);

		private static void CaptureBeginThunk(IntPtr self, uint width, uint height, uint pitch, TextureFormat format, byte yflip)
		{
			try
			{
				Of(self).CaptureBegin(width, height, pitch, format, yflip != 0);
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void CaptureEndFn(IntPtr self);

		private static void CaptureEndThunk(IntPtr self)
		{
			try
			{
				Of(self).CaptureEnd();
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void CaptureFrameFn(IntPtr self, IntPtr data, uint size);

		private static void CaptureFrameThunk(IntPtr self, IntPtr data, uint size)
		{
			try
			{
				Of(self).CaptureFrame(new ReadOnlySpan<byte>((void*)data, checked((int)size)));
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void ParallelForFn(IntPtr self, uint num, uint grain, IntPtr fn, IntPtr userData);

		private static void ParallelForThunk(IntPtr self, uint num, uint grain, IntPtr fn, IntPtr userData)
		{
			try
			{
				Of(self).ParallelFor(num, grain, new Job(fn, userData));
			}
			catch (Exception exception)
			{
				Threw(exception);
			}
		}

		// The thunks, in the order of the C vtbl, in fields so they're never collected.
		private static readonly FatalFn fatal = FatalThunk;
		private static readonly TraceVargsFn traceVargs = TraceVargsThunk;
		private static readonly ProfilerBeginFn profilerBegin = ProfilerBeginThunk;
		private static readonly ProfilerBeginLiteralFn profilerBeginLiteral = ProfilerBeginLiteralThunk;
		private static readonly ProfilerEndFn profilerEnd = ProfilerEndThunk;
		private static readonly CacheReadSizeFn cacheReadSize = CacheReadSizeThunk;
		private static readonly CacheReadFn cacheRead = CacheReadThunk;
		private static readonly CacheWriteFn cacheWrite = CacheWriteThunk;
		private static readonly ScreenShotFn screenShot = ScreenShotThunk;
		private static readonly CaptureBeginFn captureBegin = CaptureBeginThunk;
		private static readonly CaptureEndFn captureEnd = CaptureEndThunk;
		private static readonly CaptureFrameFn captureFrame = CaptureFrameThunk;
		private static readonly ParallelForFn parallelFor = ParallelForThunk;

		// The virtual methods, for telling whether a class overrides one.
		private delegate void ProfilerBeginMethod(string name, uint abgr, string filePath, ushort line);
		private delegate void ProfilerBeginLiteralMethod(string name, uint abgr, string filePath, ushort line);
		private delegate void ProfilerEndMethod();
		private delegate uint CacheReadSizeMethod(ulong id);
		private delegate bool CacheReadMethod(ulong id, Span<byte> data);
		private delegate void CacheWriteMethod(ulong id, ReadOnlySpan<byte> data);
		private delegate void CaptureBeginMethod(uint width, uint height, uint pitch, TextureFormat format, bool yflip);
		private delegate void CaptureEndMethod();
		private delegate void CaptureFrameMethod(ReadOnlySpan<byte> data);
		private delegate void ParallelForMethod(uint num, uint grain, Job job);

		// The vtbl of each class derived from this one, by the class.
		private static readonly System.Collections.Generic.Dictionary<Type, IntPtr> vtbls
			= new System.Collections.Generic.Dictionary<Type, IntPtr>();

		private static IntPtr VtblOf(Callback value)
		{
			lock (vtbls)
			{
				if (!vtbls.TryGetValue(value.GetType(), out IntPtr vtbl))
				{
					var entries = (IntPtr*)Marshal.AllocHGlobal(13 * sizeof(IntPtr));
					entries[0] = Marshal.GetFunctionPointerForDelegate(fatal);
					entries[1] = Marshal.GetFunctionPointerForDelegate(traceVargs);
					entries[2] = Overrides(new ProfilerBeginMethod(value.ProfilerBegin)) ? Marshal.GetFunctionPointerForDelegate(profilerBegin) : IntPtr.Zero;
					entries[3] = Overrides(new ProfilerBeginLiteralMethod(value.ProfilerBeginLiteral)) ? Marshal.GetFunctionPointerForDelegate(profilerBeginLiteral) : IntPtr.Zero;
					entries[4] = Overrides(new ProfilerEndMethod(value.ProfilerEnd)) ? Marshal.GetFunctionPointerForDelegate(profilerEnd) : IntPtr.Zero;
					entries[5] = Overrides(new CacheReadSizeMethod(value.CacheReadSize)) ? Marshal.GetFunctionPointerForDelegate(cacheReadSize) : IntPtr.Zero;
					entries[6] = Overrides(new CacheReadMethod(value.CacheRead)) ? Marshal.GetFunctionPointerForDelegate(cacheRead) : IntPtr.Zero;
					entries[7] = Overrides(new CacheWriteMethod(value.CacheWrite)) ? Marshal.GetFunctionPointerForDelegate(cacheWrite) : IntPtr.Zero;
					entries[8] = Marshal.GetFunctionPointerForDelegate(screenShot);
					entries[9] = Overrides(new CaptureBeginMethod(value.CaptureBegin)) ? Marshal.GetFunctionPointerForDelegate(captureBegin) : IntPtr.Zero;
					entries[10] = Overrides(new CaptureEndMethod(value.CaptureEnd)) ? Marshal.GetFunctionPointerForDelegate(captureEnd) : IntPtr.Zero;
					entries[11] = Overrides(new CaptureFrameMethod(value.CaptureFrame)) ? Marshal.GetFunctionPointerForDelegate(captureFrame) : IntPtr.Zero;
					entries[12] = Overrides(new ParallelForMethod(value.ParallelFor)) ? Marshal.GetFunctionPointerForDelegate(parallelFor) : IntPtr.Zero;
					vtbl = (IntPtr)entries;
					vtbls.Add(value.GetType(), vtbl);
				}

				return vtbl;
			}
		}

		// Whether the method a delegate was made for, which is the override when there's one, is
		// declared by a class derived from this one.
		private static bool Overrides(Delegate method)
			=> method.Method.DeclaringType != typeof(Callback);

		// The C interface bgfx is handed: the vtbl, and then this object's GCHandle.
		private IntPtr self;

		internal static IntPtr InterfaceOf(Callback value)
		{
			if (value == null)
			{
				return IntPtr.Zero;
			}

			if (value.self == IntPtr.Zero)
			{
				var created = (IntPtr*)Marshal.AllocHGlobal(2 * sizeof(IntPtr));
				created[0] = VtblOf(value);
				created[1] = GCHandle.ToIntPtr(GCHandle.Alloc(value));
				if (System.Threading.Interlocked.CompareExchange(ref value.self, (IntPtr)created, IntPtr.Zero) != IntPtr.Zero)
				{
					GCHandle.FromIntPtr(created[1]).Free();
					Marshal.FreeHGlobal((IntPtr)created);
				}
			}

			return value.self;
		}

		// The object a C interface holds, or null when this class didn't make the C interface, and
		// it holds no object: its vtbl isn't one of this class's.
		internal static Callback FromInterface(IntPtr self)
		{
			if (self == IntPtr.Zero)
			{
				return null;
			}

			lock (vtbls)
			{
				if (!vtbls.ContainsValue(*(IntPtr*)self))
				{
					return null;
				}
			}

			return Of(self);
		}

		// The object the C interface bgfx called through holds, which this class made.
		private static Callback Of(IntPtr self)
			=> (Callback)GCHandle.FromIntPtr(((IntPtr*)self)[1]).Target;

		// An exception can't unwind through bgfx, which called the thunk.
		private static void Threw(Exception exception)
			=> Environment.FailFast("A bgfx Callback threw " + exception.GetType() + ": " + exception.Message, exception);
	}

	/// <summary>
	/// Abstract allocator interface.
	///
	/// @remarks
	///   Bgfx assumes custom allocator is thread safe.
	/// </summary>
	/// <remarks>
	/// Derive from it, and hand it to bgfx with <see cref="Init.Allocator"/>.
	/// bgfx calls it from native code, which an exception thrown from one of its methods can't
	/// unwind through: it ends the process with <see cref="Environment.FailFast(string, Exception)"/>.
	/// Once handed to bgfx, it's kept for as long as the process runs.
	/// </remarks>
	public abstract unsafe class Allocator
	{
		/// <summary>
		/// Allocates, resizes, or frees memory block.
		///
		/// @remarks
		///   - Allocate memory block: ptr == NULL &amp;&amp; size &gt; 0
		///   -   Resize memory block: ptr != NULL &amp;&amp; size &gt; 0
		///   -     Free memory block: ptr != NULL &amp;&amp; size == 0
		/// </summary>
		///
		/// <param name="ptr">If ptr is NULL new block will be allocated. If ptr is not-NULL, and size is not 0, memory block will be resized.</param>
		/// <param name="size">If ptr is set, and size is 0, memory will be freed.</param>
		/// <param name="align">Alignment.</param>
		/// <param name="filePath">Debug file path info.</param>
		/// <param name="line">Debug file line info.</param>
		///
		/// <returns>Memory block, or NULL when it's freed.</returns>
		///
		protected abstract IntPtr Realloc(IntPtr ptr, UIntPtr size, UIntPtr align, string filePath, uint line);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate IntPtr ReallocFn(IntPtr self, IntPtr ptr, UIntPtr size, UIntPtr align, IntPtr filePath, uint line);

		private static IntPtr ReallocThunk(IntPtr self, IntPtr ptr, UIntPtr size, UIntPtr align, IntPtr filePath, uint line)
		{
			try
			{
				return Of(self).Realloc(ptr, size, align, bgfx.LiteralToString(filePath), line);
			}
			catch (Exception exception)
			{
				Threw(exception);
				return default;
			}
		}

		// The thunks, in the order of the C vtbl, in fields so they're never collected.
		private static readonly ReallocFn realloc = ReallocThunk;

		// The vtbl of each class derived from this one, by the class.
		private static readonly System.Collections.Generic.Dictionary<Type, IntPtr> vtbls
			= new System.Collections.Generic.Dictionary<Type, IntPtr>();

		private static IntPtr VtblOf(Allocator value)
		{
			lock (vtbls)
			{
				if (!vtbls.TryGetValue(value.GetType(), out IntPtr vtbl))
				{
					var entries = (IntPtr*)Marshal.AllocHGlobal(1 * sizeof(IntPtr));
					entries[0] = Marshal.GetFunctionPointerForDelegate(realloc);
					vtbl = (IntPtr)entries;
					vtbls.Add(value.GetType(), vtbl);
				}

				return vtbl;
			}
		}

		// The C interface bgfx is handed: the vtbl, and then this object's GCHandle.
		private IntPtr self;

		internal static IntPtr InterfaceOf(Allocator value)
		{
			if (value == null)
			{
				return IntPtr.Zero;
			}

			if (value.self == IntPtr.Zero)
			{
				var created = (IntPtr*)Marshal.AllocHGlobal(2 * sizeof(IntPtr));
				created[0] = VtblOf(value);
				created[1] = GCHandle.ToIntPtr(GCHandle.Alloc(value));
				if (System.Threading.Interlocked.CompareExchange(ref value.self, (IntPtr)created, IntPtr.Zero) != IntPtr.Zero)
				{
					GCHandle.FromIntPtr(created[1]).Free();
					Marshal.FreeHGlobal((IntPtr)created);
				}
			}

			return value.self;
		}

		// The object a C interface holds, or null when this class didn't make the C interface, and
		// it holds no object: its vtbl isn't one of this class's.
		internal static Allocator FromInterface(IntPtr self)
		{
			if (self == IntPtr.Zero)
			{
				return null;
			}

			lock (vtbls)
			{
				if (!vtbls.ContainsValue(*(IntPtr*)self))
				{
					return null;
				}
			}

			return Of(self);
		}

		// The object the C interface bgfx called through holds, which this class made.
		private static Allocator Of(IntPtr self)
			=> (Allocator)GCHandle.FromIntPtr(((IntPtr*)self)[1]).Target;

		// An exception can't unwind through bgfx, which called the thunk.
		private static void Threw(Exception exception)
			=> Environment.FailFast("A bgfx Allocator threw " + exception.GetType() + ": " + exception.Message, exception);
	}
}
