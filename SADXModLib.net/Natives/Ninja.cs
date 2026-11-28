// Ninja Library reimplemented in .NET
// COPYRIGHT (C) SEGA ENTERPRISES,LTD. from the original source
// Originally chopped up by MainMemory for your convenience.
// Reimplemented by Joshua Vanderzee

global using Float  = float;
global using Uint32 = uint;
global using Uint16 = ushort;
global using Uint8  = byte;
global using Sint32 = int;
global using Angle  = int;
global using Sint8  = sbyte;
global using Sint16 = short;
global using Int = int;
global using Bool = int;
global using unsafe NJS_MATRIX_PTR = float *;
global using unsafe NJS_LIGHT_CAL_PTR = SADXModLib.net.Natives.Ninja.NJS_LIGHT_CAL *;
global using unsafe NJS_LIGHT_ATTR_PTR = SADXModLib.net.Natives.Ninja.NJS_LIGHT_ATTR *;
global using unsafe NJS_LIGHT_PTR = SADXModLib.net.Natives.Ninja.NJS_LIGHT *;
global using NJS_CNK_OBJECT = SADXModLib.net.Natives.Ninja.NJS_OBJECT;
global using NJS_MKEY_A1 = SADXModLib.net.Natives.Ninja.NJS_MKEY_SI32;
global using unsafe NJS_INT_FUNC = delegate* unmanaged[Cdecl]<void>;
global using unsafe NJF_LIGHT_FUNC = delegate* unmanaged[Cdecl]<SADXModLib.net.Natives.Ninja.NJS_ARGB*, SADXModLib.net.Natives.Ninja.NJS_POINT3*, SADXModLib.net.Natives.Ninja.NJS_VECTOR*, SADXModLib.net.Natives.Ninja.NJS_LIGHT*, void >;
global using NJS_SCLATTR = uint;
global using NJS_SCLMTRX = SADXModLib.net.Natives.NJS_SCLMTRX_ARRAY;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SADXModLib.net.Natives;

[InlineArray(4)]
[StructLayout(LayoutKind.Sequential)]
public struct NJS_SCLMTRX_ARRAY
{
	private float _element0;
}

public static class NjsObjectExtensions
{
	public static unsafe Ninja.NJS_OBJECT* getnode(this ref Ninja.NJS_OBJECT obj, int index)
	{
		return Ninja.NJS_OBJECT._getNodeByIndex((Ninja.NJS_OBJECT*)Unsafe.AsPointer(ref obj), ref index);
	}
}

public class Ninja
{
    static class Bit
    {
        public const uint BIT_0 = (1u << 0);
        public const uint BIT_1 = (1u << 1);
        public const uint BIT_2 = (1u << 2);
        public const uint BIT_3 = (1u << 3);
        public const uint BIT_4 = (1u << 4);
        public const uint BIT_5 = (1u << 5);
        public const uint BIT_6 = (1u << 6);
        public const uint BIT_7 = (1u << 7);
        public const uint BIT_8 = (1u << 8);
        public const uint BIT_9 = (1u << 9);
        public const uint BIT_10 = (1u << 10);
        public const uint BIT_11 = (1u << 11);
        public const uint BIT_12 = (1u << 12);
        public const uint BIT_13 = (1u << 13);
        public const uint BIT_14 = (1u << 14);
        public const uint BIT_15 = (1u << 15);
        public const uint BIT_16 = (1u << 16);
        public const uint BIT_17 = (1u << 17);
        public const uint BIT_18 = (1u << 18);
        public const uint BIT_19 = (1u << 19);
        public const uint BIT_20 = (1u << 20);
        public const uint BIT_21 = (1u << 21);
        public const uint BIT_22 = (1u << 22);
        public const uint BIT_23 = (1u << 23);
        public const uint BIT_24 = (1u << 24);
        public const uint BIT_25 = (1u << 25);
        public const uint BIT_26 = (1u << 26);
        public const uint BIT_27 = (1u << 27);
        public const uint BIT_28 = (1u << 28);
        public const uint BIT_29 = (1u << 29);
        public const uint BIT_30 = (1u << 30);
        public const uint BIT_31 = (1u << 31);
    }
    
    [InlineArray(16)]
    [StructLayout(LayoutKind.Sequential)]
    public struct NJS_MATRIX
    {
        private float _element0;
    }
    
    [InlineArray(128)]
    [StructLayout(LayoutKind.Sequential)]
    public struct NJS_FOG_TABLE
    {
        private float _element0;
    }
    
    /*--------------------------------------*/
    /*      SCREEN RESOLUTION               */
    /*--------------------------------------*/
    public const uint NJD_DSP_NTSC = (0x0);
    public const uint NJD_DSP_VGA = (0x1);
    public const uint NJD_DSP_PAL = (0x2);

    public const uint NJD_DSP_NONINTER = (0x00);
    public const uint NJD_DSP_INTER = (0x04);
    public const uint NJD_DSP_PSINTER = (0x08);

    public const uint NJD_DSP_WIDTH_320 = (0x000);
    public const uint NJD_DSP_WIDTH_640 = (0x010);

    public const uint NJD_DSP_HEIGHT_240 = (0x000);
    public const uint NJD_DSP_HEIGHT_480 = (0x020);
    public const uint NJD_DSP_HEIGHT_NRM = (0x000);
    public const uint NJD_DSP_HEIGHT_EXT = (0x040);


    public const uint NJD_DSP_ANTI = (0x00010000);
    public const uint NJD_PALEXT_HEIGHT_RATIO_1_033 = (0x00000000);
    public const uint NJD_PALEXT_HEIGHT_RATIO_1_066 = (0x00020000);
    public const uint NJD_PALEXT_HEIGHT_RATIO_1_100 = (0x00040000);
    public const uint NJD_PALEXT_HEIGHT_RATIO_1_133 = (0x00060000);
    public const uint NJD_PALEXT_HEIGHT_RATIO_1_166 = (0x00080000);

    public const uint NJD_DSP_320x240 = (NJD_DSP_WIDTH_320 | NJD_DSP_HEIGHT_240);
    public const uint NJD_DSP_640x240 = (NJD_DSP_WIDTH_640 | NJD_DSP_HEIGHT_240);
    public const uint NJD_DSP_320x480 = (NJD_DSP_WIDTH_320 | NJD_DSP_HEIGHT_480);
    public const uint NJD_DSP_640x480 = (NJD_DSP_WIDTH_640 | NJD_DSP_HEIGHT_480);
    public const uint NJD_DSP_640x240_EXT = (NJD_DSP_WIDTH_640 | NJD_DSP_HEIGHT_240 | NJD_DSP_HEIGHT_EXT);
    public const uint NJD_DSP_640x480_EXT = (NJD_DSP_WIDTH_640 | NJD_DSP_HEIGHT_480 | NJD_DSP_HEIGHT_EXT);

    public const uint NJD_RESOLUTION_VGA = (NJD_DSP_VGA | NJD_DSP_NONINTER | NJD_DSP_640x480);
    public const uint NJD_RESOLUTION_320x240_NTSCNI = (NJD_DSP_NTSC | NJD_DSP_NONINTER | NJD_DSP_320x240);
    public const uint NJD_RESOLUTION_320x240_NTSCI = (NJD_DSP_NTSC | NJD_DSP_INTER | NJD_DSP_320x240);
    public const uint NJD_RESOLUTION_640x240_NTSCNI = (NJD_DSP_NTSC | NJD_DSP_NONINTER | NJD_DSP_640x240);
    public const uint NJD_RESOLUTION_640x240_NTSCI = (NJD_DSP_NTSC | NJD_DSP_INTER | NJD_DSP_640x240);
    public const uint NJD_RESOLUTION_320x480_NTSCNI_FF = (NJD_DSP_NTSC | NJD_DSP_NONINTER | NJD_DSP_320x480);
    public const uint NJD_RESOLUTION_320x480_NTSCNI = (NJD_DSP_NTSC | NJD_DSP_PSINTER | NJD_DSP_320x480);
    public const uint NJD_RESOLUTION_320x480_NTSCI = (NJD_DSP_NTSC | NJD_DSP_INTER | NJD_DSP_320x480);
    public const uint NJD_RESOLUTION_640x480_NTSCNI_FF = (NJD_DSP_NTSC | NJD_DSP_NONINTER | NJD_DSP_640x480);
    public const uint NJD_RESOLUTION_640x480_NTSCNI = (NJD_DSP_NTSC | NJD_DSP_PSINTER | NJD_DSP_640x480);
    public const uint NJD_RESOLUTION_640x480_NTSCI = (NJD_DSP_NTSC | NJD_DSP_INTER | NJD_DSP_640x480);
    public const uint NJD_RESOLUTION_320x240_PALNI = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_320x240);
    public const uint NJD_RESOLUTION_320x240_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_320x240);
    public const uint NJD_RESOLUTION_640x240_PALNI = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_640x240);
    public const uint NJD_RESOLUTION_640x240_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_640x240);
    public const uint NJD_RESOLUTION_320x480_PALNI_FF = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_320x480);
    public const uint NJD_RESOLUTION_320x480_PALNI = (NJD_DSP_PAL | NJD_DSP_PSINTER | NJD_DSP_320x480);
    public const uint NJD_RESOLUTION_320x480_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_320x480);
    public const uint NJD_RESOLUTION_640x480_PALNI_FF = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_640x480);
    public const uint NJD_RESOLUTION_640x480_PALNI = (NJD_DSP_PAL | NJD_DSP_PSINTER | NJD_DSP_640x480);
    public const uint NJD_RESOLUTION_640x480_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_640x480);

    public const uint NJD_RESOLUTION_VGA_ANTI = (NJD_RESOLUTION_VGA | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x240_NTSCNI_ANTI = (NJD_RESOLUTION_320x240_NTSCNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x240_NTSCI_ANTI = (NJD_RESOLUTION_320x240_NTSCI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x240_NTSCNI_ANTI = (NJD_RESOLUTION_640x240_NTSCNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x240_NTSCI_ANTI = (NJD_RESOLUTION_640x240_NTSCI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x480_NTSCNI_FF_ANTI = (NJD_RESOLUTION_320x480_NTSCNI_FF | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x480_NTSCNI_ANTI = (NJD_RESOLUTION_320x480_NTSCNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x480_NTSCI_ANTI = (NJD_RESOLUTION_320x480_NTSCI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x480_NTSCNI_FF_ANTI = (NJD_RESOLUTION_640x480_NTSCNI_FF | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x480_NTSCNI_ANTI = (NJD_RESOLUTION_640x480_NTSCNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x480_NTSCI_ANTI = (NJD_RESOLUTION_640x480_NTSCI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x240_PALNI_ANTI = (NJD_RESOLUTION_320x240_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x240_PALI_ANTI = (NJD_RESOLUTION_320x240_PALI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x240_PALNI_ANTI = (NJD_RESOLUTION_640x240_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x240_PALI_ANTI = (NJD_RESOLUTION_640x240_PALI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x480_PALNI_FF_ANTI = (NJD_RESOLUTION_320x480_PALNI_FF | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x480_PALNI_ANTI = (NJD_RESOLUTION_320x480_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x480_PALI_ANTI = (NJD_RESOLUTION_320x480_PALI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x480_PALNI_FF_ANTI = (NJD_RESOLUTION_640x480_PALNI_FF | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x480_PALNI_ANTI = (NJD_RESOLUTION_640x480_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x480_PALI_ANTI = (NJD_RESOLUTION_640x480_PALI | NJD_DSP_ANTI);

    public const uint NJD_RESOLUTION_320x240_VGA = (NJD_DSP_VGA | NJD_DSP_NONINTER | NJD_DSP_320x240);
    public const uint NJD_RESOLUTION_320x480_VGA = (NJD_DSP_VGA | NJD_DSP_NONINTER | NJD_DSP_320x480);
    public const uint NJD_RESOLUTION_640x240_VGA = (NJD_DSP_VGA | NJD_DSP_NONINTER | NJD_DSP_640x240);
    public const uint NJD_RESOLUTION_640x480_VGA = (NJD_DSP_VGA | NJD_DSP_NONINTER | NJD_DSP_640x480);
    public const uint NJD_RESOLUTION_320x240_VGA_ANTI = (NJD_RESOLUTION_320x240_VGA | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_320x480_VGA_ANTI = (NJD_RESOLUTION_320x480_VGA | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x240_VGA_ANTI = (NJD_RESOLUTION_640x240_VGA | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x480_VGA_ANTI = (NJD_RESOLUTION_640x480_VGA | NJD_DSP_ANTI);

    public const uint NJD_RESOLUTION_640x248_PALNI = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_640x240_EXT | NJD_PALEXT_HEIGHT_RATIO_1_033);
    public const uint NJD_RESOLUTION_640x256_PALNI = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_640x240_EXT | NJD_PALEXT_HEIGHT_RATIO_1_066);
    public const uint NJD_RESOLUTION_640x264_PALNI = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_640x240_EXT | NJD_PALEXT_HEIGHT_RATIO_1_100);
    public const uint NJD_RESOLUTION_640x272_PALNI = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_640x240_EXT | NJD_PALEXT_HEIGHT_RATIO_1_133);
    public const uint NJD_RESOLUTION_640x280_PALNI = (NJD_DSP_PAL | NJD_DSP_NONINTER | NJD_DSP_640x240_EXT | NJD_PALEXT_HEIGHT_RATIO_1_166);
    public const uint NJD_RESOLUTION_640x496_PALNI = (NJD_DSP_PAL | NJD_DSP_PSINTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_033);
    public const uint NJD_RESOLUTION_640x512_PALNI = (NJD_DSP_PAL | NJD_DSP_PSINTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_066);
    public const uint NJD_RESOLUTION_640x528_PALNI = (NJD_DSP_PAL | NJD_DSP_PSINTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_100);
    public const uint NJD_RESOLUTION_640x544_PALNI = (NJD_DSP_PAL | NJD_DSP_PSINTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_133);
    public const uint NJD_RESOLUTION_640x560_PALNI = (NJD_DSP_PAL | NJD_DSP_PSINTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_166);
    
    public const uint NJD_RESOLUTION_640x496_PALI = (NJD_DSP_PAL |NJD_DSP_INTER |NJD_DSP_640x480_EXT|NJD_PALEXT_HEIGHT_RATIO_1_033);
    public const uint NJD_RESOLUTION_640x512_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_066);
    public const uint NJD_RESOLUTION_640x528_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_100);
    public const uint NJD_RESOLUTION_640x544_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_133);
    public const uint NJD_RESOLUTION_640x560_PALI = (NJD_DSP_PAL | NJD_DSP_INTER | NJD_DSP_640x480_EXT | NJD_PALEXT_HEIGHT_RATIO_1_166);

    public const uint NJD_RESOLUTION_640x248_PALNI_ANTI = (NJD_RESOLUTION_640x248_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x256_PALNI_ANTI = (NJD_RESOLUTION_640x256_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x264_PALNI_ANTI = (NJD_RESOLUTION_640x264_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x272_PALNI_ANTI = (NJD_RESOLUTION_640x272_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x280_PALNI_ANTI = (NJD_RESOLUTION_640x280_PALNI | NJD_DSP_ANTI);

    public const uint NJD_RESOLUTION_640x496_PALNI_ANTI = (NJD_RESOLUTION_640x496_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x512_PALNI_ANTI = (NJD_RESOLUTION_640x512_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x528_PALNI_ANTI = (NJD_RESOLUTION_640x528_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x544_PALNI_ANTI = (NJD_RESOLUTION_640x544_PALNI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x560_PALNI_ANTI = (NJD_RESOLUTION_640x560_PALNI | NJD_DSP_ANTI);

    public const uint NJD_RESOLUTION_640x496_PALI_ANTI = (NJD_RESOLUTION_640x496_PALI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x512_PALI_ANTI = (NJD_RESOLUTION_640x512_PALI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x528_PALI_ANTI = (NJD_RESOLUTION_640x528_PALI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x544_PALI_ANTI = (NJD_RESOLUTION_640x544_PALI | NJD_DSP_ANTI);
    public const uint NJD_RESOLUTION_640x560_PALI_ANTI = (NJD_RESOLUTION_640x560_PALI | NJD_DSP_ANTI);

    public const uint NJD_VIDEO_MASK = (0x00000003);
    public const uint NJD_DSP_MASK = (0x00000FFF);
    public const uint NJD_WIDTH_MASK = (NJD_DSP_WIDTH_640);
    public const uint NJD_HEIGHT_MASK = (NJD_DSP_HEIGHT_480);
    public const uint NJD_PALEXT_MASK = (0x000E0000);
    public const uint NJD_PALEXT_OFFSET = (17);
    
    /*--------------------------------------*/
    /*      FRAME BUFFER MODE               */
    /*--------------------------------------*/
    public const uint NJD_FRAMEBUFFER_MODE_RGB565 = 0;
    public const uint NJD_FRAMEBUFFER_MODE_RGB555 = 1;
    public const uint NJD_FRAMEBUFFER_MODE_ARGB1555 = 3;
    public const uint NJD_FRAMEBUFFER_MODE_RGB888 = 4;
    public const uint NJD_FRAMEBUFFER_MODE_ARGB8888 = 5;
    
    /*--------------------------------------*/
    /*      COLOR MODE		                */
    /*--------------------------------------*/
    public const uint NJD_ARC1_NORMAL = (0x00000002);
    public const uint NJD_ARC1_TEXTURE = (0x0000000A);
    public const uint NJD_ARC1_NORMAL_FLAT = (0x00000000);
    public const uint NJD_ARC1_TEXTURE_FLAT = (0x00000008);

    public const uint NJD_ARC1_HIGHLIGHT = (0x00000004);
    public const uint NJD_ARC1_OPAQUE = (0x00080000);
    public const uint NJD_ARC1_TRANS = (0x02100000);
    public const uint NJD_ARC1_INTENSITY = (0x00000020);
    public const uint NJD_ARC1_PACKED = (0x00000000);
    public const uint NJD_ARC1_FLOAT = (0x00000010);

    public const uint NJD_ARC1_UV32_FLOAT = (0x00000000);
    public const uint NJD_ARC1_UV16_FLOAT = (0x00000001);

    public const uint NJD_COLOR_MODE_NORMAL = (NJD_ARC1_NORMAL | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_TEXTURE = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_FLAT_NORMAL = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_FLAT_TEXTURE = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_NORMAL = (NJD_ARC1_NORMAL | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_TEXTURE = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_NORMAL = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_TEXTURE = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_NORMAL_TRANS = (NJD_ARC1_NORMAL | NJD_ARC1_TRANS | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_TEXTURE_TRANS = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_FLAT_NORMAL_TRANS = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_TRANS | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_FLAT_TEXTURE_TRANS = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_NORMAL_TRANS = (NJD_ARC1_NORMAL | NJD_ARC1_TRANS | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_TEXTURE_TRANS = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_NORMAL_TRANS = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_TRANS | NJD_ARC1_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_TEXTURE_TRANS = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT);

    public const uint NJD_COLOR_MODE_TEXTURE_UV16 = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT | NJD_ARC1_UV16_FLOAT);
    public const uint NJD_COLOR_MODE_FLAT_TEXTURE_UV16 = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT | NJD_ARC1_UV16_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_TEXTURE_UV16 = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT | NJD_ARC1_UV16_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_TEXTURE_UV16 = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT | NJD_ARC1_UV16_FLOAT);
    public const uint NJD_COLOR_MODE_TEXTURE_TRANS_UV16 = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_FLOAT | NJD_ARC1_UV16_FLOAT);
    public const uint NJD_COLOR_MODE_FLAT_TEXTURE_TRANS_UV16 = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_FLOAT | NJD_ARC1_UV16_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_TEXTURE_TRANS_UV16 = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT | NJD_ARC1_UV16_FLOAT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_TEXTURE_TRANS_UV16 = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_FLOAT | NJD_ARC1_HIGHLIGHT | NJD_ARC1_UV16_FLOAT);

    public const uint NJD_COLOR_MODE_INTENSITY_NORMAL = (NJD_ARC1_NORMAL | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_INTENSITY_TEXTURE = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_FLAT_INTENSITY_NORMAL = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_FLAT_INTENSITY_TEXTURE = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_INTENSITY_NORMAL = (NJD_ARC1_NORMAL | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_INTENSITY_TEXTURE = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_INTENSITY_NORMAL = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_INTENSITY_TEXTURE = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_INTENSITY | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_INTENSITY_NORMAL_TRANS = (NJD_ARC1_NORMAL | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_INTENSITY_TEXTURE_TRANS = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_FLAT_INTENSITY_NORMAL_TRANS = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_FLAT_INTENSITY_TEXTURE_TRANS = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_INTENSITY_NORMAL_TRANS = (NJD_ARC1_NORMAL | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_INTENSITY_TEXTURE_TRANS = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_INTENSITY_NORMAL_TRANS = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_INTENSITY_TEXTURE_TRANS = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_INTENSITY | NJD_ARC1_HIGHLIGHT);

    public const uint NJD_COLOR_MODE_PACKED_NORMAL = (NJD_ARC1_NORMAL | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_PACKED_TEXTURE = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_FLAT_PACKED_NORMAL = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_FLAT_PACKED_TEXTURE = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_PACKED_NORMAL = (NJD_ARC1_NORMAL | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_PACKED_TEXTURE = (NJD_ARC1_TEXTURE | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_PACKED_NORMAL = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_PACKED_TEXTURE = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_OPAQUE | NJD_ARC1_PACKED | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_PACKED_NORMAL_TRANS = (NJD_ARC1_NORMAL | NJD_ARC1_TRANS | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_PACKED_TEXTURE_TRANS = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_FLAT_PACKED_NORMAL_TRANS = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_TRANS | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_FLAT_PACKED_TEXTURE_TRANS = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_PACKED_NORMAL_TRANS = (NJD_ARC1_NORMAL | NJD_ARC1_TRANS | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_PACKED_TEXTURE_TRANS = (NJD_ARC1_TEXTURE | NJD_ARC1_TRANS | NJD_ARC1_PACKED | NJD_ARC1_HIGHLIGHT);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_PACKED_NORMAL_TRANS = (NJD_ARC1_NORMAL_FLAT | NJD_ARC1_TRANS | NJD_ARC1_PACKED);
    public const uint NJD_COLOR_MODE_HIGHLIGHT_FLAT_PACKED_TEXTURE_TRANS = (NJD_ARC1_TEXTURE_FLAT | NJD_ARC1_TRANS | NJD_ARC1_PACKED | NJD_ARC1_HIGHLIGHT);
    
    /*--------------------------------------*/
    /*      Render Mode Define              */
    /*--------------------------------------*/
    /* Culling Mode */
    public const uint NJD_POLYGON_NOCULLING = 0;
    public const uint NJD_POLYGON_CULLINGSMALL = 1;
    public const uint NJD_POLYGON_CULLINGACW = 2;
    public const uint NJD_POLYGON_CULLINGCW = 3;

    /* Color Blending Mode */
    /* Target */
    public const uint NJD_SOURCE_COLOR = 0;
    public const uint NJD_DESTINATION_COLOR = 1;
    
    /* Mode */
    public const uint NJD_COLOR_BLENDING_BOTHINVALPHA = 0;
    public const uint NJD_COLOR_BLENDING_BOTHSRCALPHA = 1;
    public const uint NJD_COLOR_BLENDING_DESTALPHA = 2;
    public const uint NJD_COLOR_BLENDING_DESTCOLOR = 3;
    public const uint NJD_COLOR_BLENDING_INVDESTALPHA = 4;
    public const uint NJD_COLOR_BLENDING_INVDESTCOLOR = 5;
    public const uint NJD_COLOR_BLENDING_INVSRCALPHA = 6;
    public const uint NJD_COLOR_BLENDING_INVSRCCOLOR = 7;
    public const uint NJD_COLOR_BLENDING_SRCALPHA = 8;
    public const uint NJD_COLOR_BLENDING_SRCCOLOR = 9;
    public const uint NJD_COLOR_BLENDING_ONE = 10;
    public const uint NJD_COLOR_BLENDING_ZERO = 11;

    /* Texture Shading Mode */
    public const uint NJD_TEX_SHADING_MODE_MODULATE = 0;
    public const uint NJD_TEX_SHADING_MODE_DECALALPHA = 1;
    public const uint NJD_TEX_SHADING_MODE_MODULATEALPHA = 2;
    public const uint NJD_TEX_SHADING_MODE_DECAL = 3;

    /* UserClippingMode */
    public const uint NJD_CLIP_DISABLE = 0;
    public const uint NJD_CLIP_RESERVE = 1;
    public const uint NJD_CLIP_INSIDE = 2;
    public const uint NJD_CLIP_OUTSIDE = 3;
    
    /*--------------------------------------*/
	/*      SYSTEM ATTR SIZE                */
	/*--------------------------------------*/
	public const uint NJD_SYS_ATTR_SIZE = 192;

	/*--------------------------------------*/
	/*      FATAL ERROR CALL BACK           */
	/*--------------------------------------*/
	public const uint NJD_FATAL_ERR_NOQEUE_INTR = (1);
	public const uint NJD_FATAL_ERR_OVERFLW_VTXBUF = (2);
	public const uint NJD_FATAL_ERR_TOO_MANY_VTX = (3);
	public const uint NJD_FATAL_ERR_V_NOT_RESPOND = (4);

	/*--------------------------------------*/
	/*      Texture Define                  */
	/*--------------------------------------*/
	/* Texture Size */
	public const uint NJD_TEXSIZE_1 = 1;
	public const uint NJD_TEXSIZE_2 = 2;
	public const uint NJD_TEXSIZE_4 = 4;
	public const uint NJD_TEXSIZE_8 = 8;
	public const uint NJD_TEXSIZE_16 = 16;
	public const uint NJD_TEXSIZE_32 = 32;
	public const uint NJD_TEXSIZE_64 = 64;
	public const uint NJD_TEXSIZE_128 = 128;
	public const uint NJD_TEXSIZE_256 = 256;
	public const uint NJD_TEXSIZE_512 = 512;
	public const uint NJD_TEXSIZE_1024 = 1024;

	/* Texture Attr */
	/*
		|31  -  21|20  -  17 |16           |15    -    0|
		| texattr | reserved | texcontinue | pvmentryId |
	*/
	public const uint NJD_TEXATTR_TYPE_FILE = 0;
	public const uint NJD_TEXATTR_CACHE = Bit.BIT_31;
	public const uint NJD_TEXATTR_TYPE_MEMORY = Bit.BIT_30;
	public const uint NJD_TEXATTR_BOTH = Bit.BIT_29;
	public const uint NJD_TEXATTR_TYPE_FRAMEBUFFER = Bit.BIT_28;

	public const uint NJD_TEXATTR_READAREA_MASK = (Bit.BIT_31 | Bit.BIT_29);
	public const uint NJD_TEXATTR_READTYPE_MASK = (Bit.BIT_30 | Bit.BIT_28);

	public const uint NJD_TEXATTR_PALGLOBALINDEX = Bit.BIT_24;
	public const uint NJD_TEXATTR_GLOBALINDEX = Bit.BIT_23;
	public const uint NJD_TEXATTR_AUTOMIPMAP = Bit.BIT_22;
	public const uint NJD_TEXATTR_AUTODITHER = Bit.BIT_21;
	public const uint NJD_TEXATTR_MASK = 0xFFFE0000;

	public const uint NJD_TEXATTR_TEXCONTINUE = Bit.BIT_16;


	/* texaddr */
	/*
		|31 - 26|25    -     0|
		| bank  | globalIndex |
	*/
	public const uint NJD_TEXBANK_SHIFT = (26);
	public const uint NJD_TEXBANK_MASK = (0xFC000000);
	public const uint NJD_TEXPALGLOBAL_MASK = (0x03FFFFFF);

	/* Texture Color Format */
	public const uint NJD_TEXFMT_ARGB_1555 = (0x00);
	public const uint NJD_TEXFMT_RGB_565 = (0x01);
	public const uint NJD_TEXFMT_ARGB_4444 = (0x02);
	public const uint NJD_TEXFMT_YUV_422 = (0x03);
	public const uint NJD_TEXFMT_BUMP = (0x04);
	public const uint NJD_TEXFMT_RGB_555 = (0x05);
	public const uint NJD_TEXFMT_ARGB_8888 = (0x06);
	public const uint NJD_TEXFMT_YUV_420 = (0x06);
	public const uint NJD_TEXFMT_COLOR_MASK = (0xFF);

	public const uint NJD_TEXFMT_TWIDDLED = (0x0100);
	public const uint NJD_TEXFMT_TWIDDLED_MM = (0x0200);
	public const uint NJD_TEXFMT_VQ = (0x0300);
	public const uint NJD_TEXFMT_VQ_MM = (0x0400);
	public const uint NJD_TEXFMT_PALETTIZE4 = (0x0500);
	public const uint NJD_TEXFMT_PALETTIZE4_MM = (0x0600);
	public const uint NJD_TEXFMT_PALETTIZE8 = (0x0700);
	public const uint NJD_TEXFMT_PALETTIZE8_MM = (0x0800);
	public const uint NJD_TEXFMT_RECTANGLE = (0x0900);
	public const uint NJD_TEXFMT_STRIDE = (0x0B00);
	public const uint NJD_TEXFMT_TWIDDLED_RECTANGLE = (0x0D00);
	public const uint NJD_TEXFMT_ABGR = (0x0E00);
	public const uint NJD_TEXFMT_ABGR_MM = (0x0F00);

	public const uint NJD_TEXFMT_SMALLVQ = (0x1000);
	public const uint NJD_TEXFMT_SMALLVQ_MM = (0x1100);

	public const uint NJD_TEXFMT_TYPE_MASK = (0xFF00);

	public const uint NJD_TEXMEM_FREESIZE = (0x00000000);
	public const uint NJD_TEXMEM_MAXBLOCK = (0x00000001);
	public const uint NJD_TEXMEM_MAXSIZE = (0x00000002);

	public const uint NJD_TEXERR_OTHER = (1);
	public const uint NJD_TEXERR_FILEOPEN = (2);
	public const uint NJD_TEXERR_EXTND = (3);
	public const uint NJD_TEXERR_HEADER = (4);
	public const uint NJD_TEXERR_FILELOAD = (5);
	public const uint NJD_TEXERR_SURFACE = (6);
	public const uint NJD_TEXERR_MAINMEMORY = (7);
	public const uint NJD_TEXERR_TEXMEMLOAD = (8);
	public const uint NJD_TEXERR_GLOBALINDEX = (9);

	public const uint NJD_START_GLOBALINEX = (0xFFFFFFEF);
	public const uint NJD_GLOBAXINDEX_FIRST_VAL = (0xFFFFFFFF);
	public const uint NJD_BANK_FIRST_VAL = (0xFFFFFFFF);

	public const uint NJD_TEXMEMFLAG_CACHE = Bit.BIT_0;
	public const uint NJD_TEXMEMFLAG_TEXMEM = Bit.BIT_1;
	public const uint NJD_TEXMEMFLAG_PALSRC = Bit.BIT_3;
	public const uint NJD_TEXMEMFLAG_LOADAREA_MASK = (Bit.BIT_0 | Bit.BIT_1);


	public const uint NJD_GD_SECT_SIZE = 2048;

	/* Palette Color bpp */
	public const uint NJD_TEXPALETTE_16BPP = 16;
	public const uint NJD_TEXPALETTE_32BPP = 32;

	public const uint NJD_TEX_STAT_READ = 0;
	public const uint NJD_TEX_STAT_END = 1;
	public const uint NJD_TEX_STAT_OPEN = 2;
	public const uint NJD_TEX_STAT_RWAIT = 4;
	public const uint NJD_TEX_STAT_LOAD = 5;
	public const uint NJD_TEX_STAT_LWAIT = 6;
	public const uint NJD_TEX_STAT_CLOSE = 7;
	public const int NJD_TEX_STAT_ERR = -1;

	/* Pixelformat */
	public const uint NJD_PIXELFORMAT_ARGB1555 = (0x00000000);
	public const uint NJD_PIXELFORMAT_RGB565 = (0x08000000);
	public const uint NJD_PIXELFORMAT_ARGB4444 = (0x10000000);
	public const uint NJD_PIXELFORMAT_YUV422 = (0x18000000);
	public const uint NJD_PIXELFORMAT_BUMP = (0x20000000);
	public const uint NJD_PIXELFORMAT_PALETTIZED_4BPP = (0x28000000);
	public const uint NJD_PIXELFORMAT_PALETTIZED_8BPP = (0x30000000);

	/* Surfaceflag */
	public const uint NJD_SURFACEFLAGS_MIPMAPED = Bit.BIT_0;
	public const uint NJD_SURFACEFLAGS_CHROMAKEYFIX = Bit.BIT_1;
	public const uint NJD_SURFACEFLAGS_TWIDDLED = Bit.BIT_2;
	public const uint NJD_SURFACEFLAGS_VQ = Bit.BIT_3;
	public const uint NJD_SURFACEFLAGS_STRIDE = Bit.BIT_4;
	public const uint NJD_SURFACEFLAGS_PALETTIZED = Bit.BIT_5;

/*--------------------------------------*/
/*      Model Define                    */
/*--------------------------------------*/
	public const uint NJD_EVAL_UNIT_POS = Bit.BIT_0;     /* ignore translation */
	public const uint NJD_EVAL_UNIT_ANG = Bit.BIT_1;     /* ignore rotation */
	public const uint NJD_EVAL_UNIT_SCL = Bit.BIT_2;     /* ignore scaling */
	public const uint NJD_EVAL_HIDE = Bit.BIT_3;   /* do not draw model */
	public const uint NJD_EVAL_BREAK = Bit.BIT_4;    /* terminate tracing children */
	public const uint NJD_EVAL_ZXY_ANG = Bit.BIT_5;
	public const uint NJD_EVAL_SKIP = Bit.BIT_6;
	public const uint NJD_EVAL_SHAPE_SKIP = Bit.BIT_7;
	public const uint NJD_EVAL_CLIP = Bit.BIT_8;
	public const uint NJD_EVAL_MODIFIER = Bit.BIT_9;
	public const uint NJD_EVAL_MASK = 0x3ff;

/* SRC Alpha Instr(31-29) */
	public const uint NJD_SA_ZERO = (0);			 /* 0 zero                */
	public const uint NJD_SA_ONE = (Bit.BIT_29);			 /* 1 one   	          */
	public const uint NJD_SA_OTHER = (Bit.BIT_30);			 /* 2 Other Color		  */
	public const uint NJD_SA_INV_OTHER = (Bit.BIT_30 | Bit.BIT_29);		 /* 3 Inverse Other Color */
	public const uint NJD_SA_SRC = (Bit.BIT_31);	         /* 4 SRC Alpha	          */
	public const uint NJD_SA_INV_SRC = (Bit.BIT_31 | Bit.BIT_29);       /* 5 Inverse SRC Alpha   */
	public const uint NJD_SA_DST = (Bit.BIT_31 | Bit.BIT_30);	 /* 6 DST Alpha           */
	public const uint NJD_SA_INV_DST = (Bit.BIT_31 | Bit.BIT_30 | Bit.BIT_29);  /* 7 Inverse DST Alpha   */
	public const uint NJD_SA_MASK = (Bit.BIT_31 | Bit.BIT_30 | Bit.BIT_29);	 /* MASK          		  */

/* DST Alpha Instr(28-26) */
	public const uint NJD_DA_ZERO = (0);				 /* 0 zero                */
	public const uint NJD_DA_ONE = (Bit.BIT_26);			 /* 1 one   	          */
	public const uint NJD_DA_OTHER = (Bit.BIT_27);			 /* 2 Other Color		  */
	public const uint NJD_DA_INV_OTHER = (Bit.BIT_27 | Bit.BIT_26);		 /* 3 Inverse Other Color */
	public const uint NJD_DA_SRC = (Bit.BIT_28);		 /* 4 SRC Alpha	          */
	public const uint NJD_DA_INV_SRC = (Bit.BIT_28 | Bit.BIT_26);		 /* 5 Inverse SRC Alpha   */
	public const uint NJD_DA_DST = (Bit.BIT_28 | Bit.BIT_27);		 /* 6 DST Alpha           */
	public const uint NJD_DA_INV_DST = (Bit.BIT_28 | Bit.BIT_27 | Bit.BIT_26); /* 7 Inverse DST Alpha   */
	public const uint NJD_DA_MASK = (Bit.BIT_28 | Bit.BIT_27 | Bit.BIT_26);	 /* MASK		          */

/* filter mode */
	public const uint NJD_FILTER_POINT = (0);
	public const uint NJD_FILTER_BILINEAR = (Bit.BIT_13);
	public const uint NJD_FILTER_TRILINEAR = (Bit.BIT_14);
	public const uint NJD_FILTER_BLEND = (Bit.BIT_14 | Bit.BIT_13);
	public const uint NJD_FILTER_MASK = (Bit.BIT_14 | Bit.BIT_13);

/* Mip-Map 'D' adjust */
	public const uint NJD_D_025 = (Bit.BIT_8);					/* 0.25		*/
	public const uint NJD_D_050 = (Bit.BIT_9);				/* 0.50		*/
	public const uint NJD_D_075 = (Bit.BIT_9 | Bit.BIT_8);			/* 0.75		*/
	public const uint NJD_D_100 = (Bit.BIT_10);			/* 1.00		*/
	public const uint NJD_D_125 = (Bit.BIT_10 | Bit.BIT_8);		/* 1.25		*/
	public const uint NJD_D_150 = (Bit.BIT_10 | Bit.BIT_9);		/* 1.50		*/
	public const uint NJD_D_175 = (Bit.BIT_10 | Bit.BIT_9 | Bit.BIT_8);	/* 1.75		*/
	public const uint NJD_D_200 = (Bit.BIT_11);				/* 2.00		*/
	public const uint NJD_D_225 = (Bit.BIT_11 | Bit.BIT_8);			/* 2.25		*/
	public const uint NJD_D_250 = (Bit.BIT_11 | Bit.BIT_9);		/* 2.50		*/
	public const uint NJD_D_275 = (Bit.BIT_11 | Bit.BIT_9 | Bit.BIT_8);	/* 2.75		*/
	public const uint NJD_D_300 = (Bit.BIT_11 | Bit.BIT_10);	        /* 3.00		*/
	public const uint NJD_D_325 = (Bit.BIT_11 | Bit.BIT_10 | Bit.BIT_8);	/* 3.25		*/
	public const uint NJD_D_350 = (Bit.BIT_11 | Bit.BIT_10 | Bit.BIT_9);		/* 3.50		*/
	public const uint NJD_D_375 = (Bit.BIT_11 | Bit.BIT_10 | Bit.BIT_9 | Bit.BIT_8);	/* 3.75		*/
	public const uint NJD_D_MASK = (Bit.BIT_11 | Bit.BIT_10 | Bit.BIT_9 | Bit.BIT_8);	/* MASK	        */

/* flags */
	public const uint NJD_FLAG_IGNORE_LIGHT = (Bit.BIT_25);
	public const uint NJD_FLAG_USE_FLAT = (Bit.BIT_24);
	public const uint NJD_FLAG_DOUBLE_SIDE = (Bit.BIT_23);
	public const uint NJD_FLAG_USE_ENV = (Bit.BIT_22);
	public const uint NJD_FLAG_USE_TEXTURE = (Bit.BIT_21);
	public const uint NJD_FLAG_USE_ALPHA = (Bit.BIT_20);
	public const uint NJD_FLAG_IGNORE_SPECULAR = (Bit.BIT_19);
	public const uint NJD_FLAG_FLIP_U = (Bit.BIT_18);
	public const uint NJD_FLAG_FLIP_V = (Bit.BIT_17);
	public const uint NJD_FLAG_CLAMP_U = (Bit.BIT_16);
	public const uint NJD_FLAG_CLAMP_V = (Bit.BIT_15);
	public const uint NJD_FLAG_USE_ANISOTROPIC = (Bit.BIT_12);
	public const uint NJD_FLAG_PICK = (Bit.BIT_7);

	/* Mask for flip and clamp */
	public const uint NJD_FLAG_FLIP_MASK = (NJD_FLAG_FLIP_U | NJD_FLAG_FLIP_V);
	public const uint NJD_FLAG_CLAMP_MASK = (NJD_FLAG_CLAMP_U | NJD_FLAG_CLAMP_V);

	/* Mask for the flags evaluated by H/W */
	public const uint NJD_FLAG_HARD_MASK = (NJD_FLAG_USE_ALPHA | NJD_FLAG_FLIP_MASK|NJD_FLAG_CLAMP_MASK | NJD_FLAG_USE_ANISOTROPIC);

	/* Mask for the flags evaluated by the library */
	public const uint NJD_FLAG_SOFT_MASK = (NJD_FLAG_IGNORE_LIGHT | NJD_FLAG_PICK | NJD_FLAG_USE_TEXTURE | NJD_FLAG_DOUBLE_SIDE | NJD_FLAG_USE_ENV | NJD_FLAG_USE_FLAT);

/* Mask for entire flag */
	public const uint NJD_FLAG_MASK = (NJD_FLAG_HARD_MASK | NJD_FLAG_SOFT_MASK);

/* Default user mask */
	public const uint NJD_DEFAULT_USER_MASK = (Bit.BIT_2 | Bit.BIT_1 | Bit.BIT_0);

/* Default systm mask */
	public const uint NJD_DEFAULT_SYS_MASK = (~NJD_DEFAULT_USER_MASK);

	/* Mask for the field sent direcly to the H/W */
	// No idea why NJD_SD_MASK and NJD_FOG_MASK are missing and not sure what they were supposed to be in the macro on the C side, so I am leaving it commented out until further notice. 
	// public const uint NJD_SYS_HARD_MASK = (NJD_SA_MASK | NJD_SD_MASK | NJD_FOG_MASK | NJD_FLAG_HARD_MASK | NJD_D_MASK | NJD_FILTER_MASK);
 

/* meshset type bits (type_addrId 14-15 bit) */
	public const uint NJD_MESHSET_3 = 0x0000; /* polygon3 meshset         */
	public const uint NJD_MESHSET_4 = 0x4000; /* polygon4 meshset         */
	public const uint NJD_MESHSET_N = 0x8000; /* polygonN meshset         */
	public const uint NJD_MESHSET_TRIMESH = 0xc000; /* trimesh meshset          */
	public const uint NJD_MESHSET_MASK = 0xc000; /* meshset type mask        */

/* meshset trimesh end bit */
	public const uint NJD_TRIMESH_END = 0x8000;  /* trimesh end bit          */

/* Callback bits (attr_texId 30-31 bit */
	public const uint NJD_POLYGON_CALLBACK = (Bit.BIT_31);		/* polygon callback		*/
	public const uint NJD_MATERIAL_CALLBACK = (Bit.BIT_30);		/* material callback	*/
	public const uint NJD_CALLBACK_MASK = (Bit.BIT_31 | Bit.BIT_30);	/* callback mask		*/

/*--------------------------------------*/
/*      Motion define                   */
/*--------------------------------------*/
/* motion type bits */

	public const uint NJD_MTYPE_POS_0 = Bit.BIT_0;
	public const uint NJD_MTYPE_ANG_1 = Bit.BIT_1;
	public const uint NJD_MTYPE_SCL_2 = Bit.BIT_2;
	public const uint NJD_MTYPE_VEC_3 = Bit.BIT_3;
	public const uint NJD_MTYPE_VERT_4 = Bit.BIT_4;
	public const uint NJD_MTYPE_NORM_5 = Bit.BIT_5;
	public const uint NJD_MTYPE_TARGET_3 = Bit.BIT_6;
	public const uint NJD_MTYPE_ROLL_6 = Bit.BIT_7;
	public const uint NJD_MTYPE_ANGLE_7 = Bit.BIT_8;
	public const uint NJD_MTYPE_RGB_8 = Bit.BIT_9;
	public const uint NJD_MTYPE_INTENSITY_9 = Bit.BIT_10;
	public const uint NJD_MTYPE_SPOT_10 = Bit.BIT_11;
	public const uint NJD_MTYPE_POINT_10 = Bit.BIT_12;
	public const uint NJD_MTYPE_QUAT_1 = Bit.BIT_13;

	public const uint NJD_MTYPE_LINER = 0x0000;   /* use liner                */
	public const uint NJD_MTYPE_SPLINE = 0x0040; /* use spline               */
	public const uint NJD_MTYPE_USER = 0x0080;   /* use user function        */
	public const uint NJD_MTYPE_MASK = 0x00c0;  /* motion function mask     */

/*--------------------------------------*/
/*      Light define                    */
/*--------------------------------------*/
/* light type */
	public const uint NJD_CONSTANT = 0x00;    /* constant                 */
	public const uint NJD_AMBIENT = 0x01;    /* ambient                  */
	public const uint NJD_DIR_LIGHT = 0x02;   /* directional light        */
	public const uint NJD_POINT_LIGHT = 0x04;   /* point light              */
	public const uint NJD_SPOT_LIGHT = 0x08;   /* spot light               */
	public const uint NJD_SPEC_DIR = 0x10;   /* dir. light's specular    */
	public const uint NJD_SPEC_POINT = 0x20;    /* point light's specular   */
	public const uint NJD_USER_LIGHT = 0x40;   /* user-defined funcion     */
	public const uint NJD_SIMPLE_LIGHT = 0x80;    /* simplified funcion       */
	public const uint NJD_BLOCK_LIGHT = 0xc0;   /* calculated by model      */

	public const uint NJD_LAMBERT_DIR = NJD_AMBIENT | NJD_DIR_LIGHT;
										/* dir. light's Lambertian  */
	public const uint NJD_LAMBERT_POINT = NJD_AMBIENT | NJD_POINT_LIGHT;
										/* point light's Lambertian */
	public const uint NJD_PHONG_DIR = NJD_AMBIENT | NJD_DIR_LIGHT | NJD_SPEC_DIR;
										/* dir. light's Phong       */
	public const uint NJD_PHONG_POINT = NJD_AMBIENT | NJD_POINT_LIGHT | NJD_SPEC_POINT;
										/* point light's Phong      */

/* light's ON-OFF flags */
	public const uint NJD_LIGHT_OFF = 0;      /* turning off a light      */
	public const uint NJD_LIGHT_ON = 1;      /* turning on a light       */

/* the number of light */
	public const uint NJD_LIGHT_MAX = 32;     /* the maximum of lights    */
	public const uint NJD_LIGHT_MIN = 0;       /* the minimum of lights    */


/*--------------------------------------*/
/*      Attribute define                */
/*--------------------------------------*/

	public const uint NJD_DRAW_MASK = 0x0000000f;  /* Mask for Drawing Attribute   */

	public const uint NJD_DRAW_NORMAL = 0x00000000;  /* Draw Normally                */
	public const uint NJD_DRAW_FAN = 0x00000001;  /* Draw Radially                */
	public const uint NJD_DRAW_CONNECTED = 0x00000002;  /* Draw Continuously            */
	public const uint NJD_DRAW_INSCRIBED = 0x00000010;  /* Draw Inscribed Circle        */
	public const uint NJD_FILL = 0x00000020;  /* Fill Polygon                 */
	public const uint NJD_TRANSPARENT = 0x00000040;  /* Be Transparent               */
	public const uint NJD_CALC_LIGHT = 0x40000000;  /* Put under the Light Effect   */
	public const uint NJD_USE_TEXTURE = 0x80000000;  /* Use Texture                  */


/*--------------------------------------*/
/*      Scroll define                   */
/*--------------------------------------*/
/* cell size */
	public const uint NJD_CELL_8 = 8;
	public const uint NJD_CELL_16 = 16;
	public const uint NJD_CELL_32 = 32;
	public const uint NJD_CELL_64 = 64;
	public const uint NJD_CELL_128 = 128;
	public const uint NJD_CELL_256 = 256;

/* the maximum of scroll's value */
	public const uint NJD_CELL_NUM_MAX = 0xFFFF;  /* the maximum of cell's number */
	public const uint NJD_MAP_W_MAX = 0xFF;   /* the maximum of map's width   */
	public const uint NJD_MAP_H_MAX = 0xFF;    /* the muximum of map's height  */
	public const uint NJD_MAP_MAX = (NJD_MAP_W_MAX * NJD_MAP_H_MAX);
										/* the muximum of map           */

/* 3d control */
	public const uint NJD_CONTROL_3D_DISP_AXIS = Bit.BIT_0;
	public const uint NJD_CONTROL_3D_NO_CLIP_CHECK = Bit.BIT_1;
	public const uint NJD_CONTROL_3D_CONSTANT_ATTR = Bit.BIT_2;
	public const uint NJD_CONTROL_3D_ENABLE_ALPHA = Bit.BIT_3;
	public const uint NJD_CONTROL_3D_CONSTANT_MATERIAL = Bit.BIT_4;
	public const uint NJD_CONTROL_3D_OFFSET_MATERIAL = Bit.BIT_5;
	public const uint NJD_CONTROL_3D_DEPTH_QUEUE = Bit.BIT_6;
	public const uint NJD_CONTROL_3D_VERTEX_OFFSET = Bit.BIT_7;
	public const uint NJD_CONTROL_3D_MODEL_CLIP = Bit.BIT_8;
	public const uint NJD_CONTROL_3D_CONSTANT_TEXTURE_MATERIAL = Bit.BIT_9;
	public const uint NJD_CONTROL_3D_SHADOW = Bit.BIT_10;
	public const uint NJD_CONTROL_3D_CNK_CONSTANT_ATTR = Bit.BIT_11;
	public const uint NJD_CONTROL_3D_SHADOW_OPAQUE = Bit.BIT_12;
	public const uint NJD_CONTROL_3D_TRANS_MODIFIER = Bit.BIT_13;
	public const uint NJD_CONTROL_3D_USE_PUNCHTHROUGH = Bit.BIT_14;
	public const uint NJD_CONTROL_3D_CNK_BLEND_MODE = Bit.BIT_15;
	public const uint NJD_CONTROL_3D_DISABLE_NEAR_CLIP = Bit.BIT_16;
	public const uint NJD_CONTROL_3D_ENV_UV_SCROLL = Bit.BIT_17;

	public const uint NJD_CONTROL_3D_MIRROR_MODEL = Bit.BIT_31;

/* clipping */
	public const uint NJD_CLIP_NEAR = Bit.BIT_0;
	public const uint NJD_CLIP_FAR = Bit.BIT_1;
	public const uint NJD_CLIP_LEFT = Bit.BIT_2;
	public const uint NJD_CLIP_RIGHT = Bit.BIT_3;
	public const uint NJD_CLIP_TOP = Bit.BIT_4;
	public const uint NJD_CLIP_BOTTOM = Bit.BIT_5;
	public const uint NJD_CLIP_SCREEN = (NJD_CLIP_LEFT | NJD_CLIP_RIGHT | NJD_CLIP_TOP | NJD_CLIP_BOTTOM);

/* sprite */
	public const uint NJD_SPRITE_ANGLE = Bit.BIT_0;
	public const uint NJD_SPRITE_COLOR = Bit.BIT_1;
	public const uint NJD_SPRITE_HFLIP = Bit.BIT_2;
	public const uint NJD_SPRITE_VFLIP = Bit.BIT_3;
	public const uint NJD_SPRITE_HVFLIP = (NJD_SPRITE_HFLIP | NJD_SPRITE_VFLIP);
	public const uint NJD_SPRITE_SCALE = Bit.BIT_4;
	public const uint NJD_SPRITE_ALPHA = Bit.BIT_5;

/* texture */
	public const uint NJD_TEXTUREFILTER_POINT_SAMPLE = 0;
	public const uint NJD_TEXTUREFILTER_BILINEAR = 1;
	public const uint NJD_TEXTUREFILTER_TRILINEAR = 2;

	public const uint NJD_TEXTURECLAMP_NOCLAMP = 0;
	public const uint NJD_TEXTURECLAMP_CLAMP_V = 1;
	public const uint NJD_TEXTURECLAMP_CLAMP_U = 2;
	public const uint NJD_TEXTURECLAMP_CLAMP_UV = 3;

	public const uint NJD_TEXTUREFLIP_NOFLIP = 0;
	public const uint NJD_TEXTUREFLIP_FLIP_V = 1;
	public const uint NJD_TEXTUREFLIP_FLIP_U = 2;
	public const uint NJD_TEXTUREFLIP_FLIP_UV = 3;

	/*--------------------------------------*/
	/*      Matrix                          */
	/*--------------------------------------*/

	public static class Matrix
	{
		public const int M00 = 0,  M01 = 1,  M02 = 2,  M03 = 3,
						 M10 = 4,  M11 = 5,  M12 = 6,  M13 = 7,
						 M20 = 8,  M21 = 9,  M22 = 10, M23 = 11,
						 M30 = 12, M31 = 13, M32 = 14, M33 = 15;
	}
	
	/*--------------------------------------*/
	/*      MACROS into static functions    */
	/*--------------------------------------*/
	/*
	 *  COLOR METHODS
	 */
	public static byte NJM_COLOR_A(UInt32 col) => (byte)(col >> 24);
	public static byte NJM_COLOR_R(UInt32 col) => (byte)((col >> 16) & 0xFF);
	public static byte NJM_COLOR_G(UInt32 col) => (byte)((col >> 8) & 0xFF);
	public static byte NJM_COLOR_B(UInt32 col) => (byte)(col & 0xFF);
	
	/*
	 *  ANGLE MACRO
	 */
	public const double NJD_PI = 3.141592;

	public static double NJM_DEG_RAD(double n) => n * NJD_PI / 180.0; /*  deg to rad  */
	public static Angle NJM_DEG_ANG(double n) => (Angle)((n * 65536.0) / 360.0); /*  deg to ang  */
	public static Angle NJM_RAD_ANG(double n) => (Angle)((n * 65536.0) / (2 * NJD_PI)); /*  rad to ang  */
	public static double NJM_RAD_DEG(double n) => n * 180.0 / NJD_PI; /*  rad to deg  */
	public static double NJM_ANG_DEG(Angle n) => n * 360.0 / 65536.0; /*  ang to deg  */
	public static double NJM_ANG_RAD(Angle n) => n * (2 * NJD_PI) / 65536.0; /*  ang to rad  */
	
	/*
	 *	MAX MIN MACRO
	 * Might as well leave it like the original but with overloads
	 */
	public static double NJM_MAX(double a, double b) => (a > b ? a : b);
	public static double NJM_MIN(double a, double b) => (a < b ? a : b);
	public static float NJM_MAX(float a, float b) => (a > b ? a : b);
	public static float NJM_MIN(float a, float b) => (a < b ? a : b);
	public static long NJM_MAX(long a, long b) => (a > b ? a : b);
	public static long NJM_MIN(long a, long b) => (a < b ? a : b);
	public static int NJM_MAX(int a, int b) => (a > b ? a : b);
	public static int NJM_MIN(int a, int b) => (a < b ? a : b);
	public static short NJM_MAX(short a, short b) => (a > b ? a : b);
	public static short NJM_MIN(short a, short b) => (a < b ? a : b);
	public static byte NJM_MAX(byte a, byte b) => (a > b ? a : b);
	public static byte NJM_MIN(byte a, byte b) => (a < b ? a : b);
	
	/*
	 *  SCROLL MACRO
	 */
	public static uint NJM_MAP(ushort celnum, byte u, byte v) => (uint)(celnum << 16 | u << 8 | v);
	public static ushort NJM_MAPCELL(uint map) => (ushort)((map >> 16) & 0x0000FFFF);
	public static byte NJM_MAPU(uint map) => (byte)((map >> 8) & 0x000000FF);
	public static byte NJM_MAPV(uint map) => (byte)(map & 0x000000FF);
	
	/*
	 *  LIGHT MACRO
	 */
	public static unsafe ref NJS_VECTOR NJM_LIGHT_INIT_VECTOR(NJS_LIGHT *l) => ref l->vctr;                /*  NJS_LIGHT *l */
	public static unsafe ref NJS_POINT3 NJM_LIGHT_INIT_POINT(NJS_LIGHT* l) => ref l->pnt;
	public static unsafe ref NJS_MATRIX NJM_LIGHT_MATRIX(NJS_LIGHT* l) => ref l->mtrx;

	public static unsafe ref NJS_VECTOR NJM_LIGHT_VECTOR(NJS_LIGHT* l) => ref (l->ltcal).lvctr;
	public static unsafe ref NJS_POINT3 NJM_LIGHT_POINT(NJS_LIGHT* l) => ref (l->ltcal).lpnt;
	public static unsafe ref NJS_ARGB NJM_LIGHT_AMB(NJS_LIGHT* l) => ref (l->ltcal).amb;
	public static unsafe ref NJS_ARGB NJM_LIGHT_DIF(NJS_LIGHT* l) => ref (l->ltcal).dif;
	public static unsafe ref NJS_ARGB NJM_LIGHT_SPC(NJS_LIGHT* l) => ref (l->ltcal).spc;
	public static unsafe ref int NJM_LIGHT_EXP(NJS_LIGHT* l) => ref (l->ltcal).exp;

	public static unsafe ref NJS_ARGB NJM_LIGHT_COLOR(NJS_LIGHT* l) => ref (l->attr).argb;

	/*
	 *  DEBUG MACRO
	 */
	public static int NJM_LOCATION(short x, short y) => x << 16 | y;
	public static Sint16 NJM_GET_X(int n) => (Sint16)(n >> 16);
	public static Sint16 NJM_GET_Y(int n) => (Sint16)(n & 0x0000FFFF);
	
	/*
	 *  TEXTURE MACRO
	 */
	public static uint NJM_BANKGLOBALINDEX(uint bank, uint globalIndex) => (bank << (int)NJD_TEXBANK_SHIFT) | (globalIndex & NJD_TEXPALGLOBAL_MASK);

	public static unsafe uint NJM_TEXTURE_WIDTH(NJS_TEXLIST* texlist, int n) => ((NJS_TEXMEMLIST*)texlist->textures[n].texaddr)->texinfo.texsurface.nWidth;
	public static unsafe uint NJM_TEXTURE_HEIGHT(NJS_TEXLIST* texlist, int n) => ((NJS_TEXMEMLIST*)texlist->textures[n].texaddr)->texinfo.texsurface.nHeight;
	public static unsafe uint NJM_TEXTURE_GLOBALINDEX(NJS_TEXLIST* texlist, int n) => ((NJS_TEXMEMLIST*)texlist->textures[n].texaddr)->globalIndex;
	public static unsafe uint NJM_TEXTURE_SIZE(NJS_TEXLIST* texlist, int n) => ((NJS_TEXMEMLIST*)texlist->textures[n].texaddr)->texinfo.texsurface.TextureSize;

	[InlineArray((int)NJD_SYS_ATTR_SIZE)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_SYS_ATTR
	{
		private Sint8 _element0;
	}

	// typedef void (*NJS_INT_FUNC)(void);
	// Now a global
	
	[InlineArray(5)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_SYSTEMINFO_BUFFER
	{
		private Uint32 _element0;
	}
	
	public struct NJS_SYSTEMINFO{
		public Uint32 NativeLimit;
		public Uint32 NativeCurrent;
		public Uint32 NativePeak;
		public NJS_SYSTEMINFO_BUFFER InternalVertexBufSize;
		public NJS_SYSTEMINFO_BUFFER MaxVertexBufSize;
		public Uint32 LastTATime;
		public Uint32 LastRenderTime;
		public NJS_SYSTEMINFO_BUFFER CurrentVertexBufSize;
		public Uint32 reserved0;
		public Uint32 reserved1;
		public Uint32 reserved2;
		public Uint32 reserved3;
		public Uint32 reserved4;
		public Uint32 reserved5;
		public Uint32 reserved6;
		public Uint32 reserved7;
		public Uint32 reserved8;
		public Uint32 reserved9;
		public Uint32 reserved10;
		public Uint32 reserved11;
	}

	public struct NJS_TEX{
		public Sint16 u;
		public Sint16 v;
	}

	public struct NJS_BGRA{
		public Uint8 b;
		public Uint8 g;
		public Uint8 r;
		public Uint8 a;
	}

	// I left the commented field in there too. SEGA's forgetfulness to remove a code comment shall not be erased. Hahahahahaha (Eggman laugh)
	[StructLayout(LayoutKind.Explicit)]
	public struct NJS_COLOR{
		[FieldOffset(0)] public Uint32 color;
		/*NJS_TEX tex;*/
		[FieldOffset(0)] public NJS_BGRA argb;
	}

	public struct NJS_ARGB{
		public Float a;
		public Float r;
		public Float g;
		public Float b;
	}

	public struct NJS_POINT2I{
		public Sint16 x;
		public Sint16 y;
	}

	public struct NJS_POINT2{
		public Float x;
		public Float y;
	}

	public struct NJS_POINT3 {
		public Float x;
		public Float y;
		public Float z;
	}

	public struct NJS_VECTOR {
		public Float x;
		public Float y;
		public Float z;
	}

	public unsafe struct NJS_POINT2COL {
		public NJS_POINT2  *p;
		public NJS_COLOR   *col;
		public NJS_TEX     *tex;
		public Uint32      num;
	}

	public unsafe struct NJS_POINT3COL {
		public NJS_POINT3  *p;
		public NJS_COLOR   *col;
		public NJS_TEX     *tex;
		public Uint32      num;
	}

	public struct NJS_LINE {
		public Float   px,py,pz;
		public Float   vx,vy,vz;
	}

	public struct NJS_PLANE {
		public Float   px,py,pz;
		public Float   vx,vy,vz;
	}
	
	public struct NJS_PVECTOR {
		public Float   px,py,pz;
		public Float   vx,vy,vz;
	}

	// Collision stuff
	/* コリジョン用構造体追加 */
	
	[InlineArray(8)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_BOX_POINTS
	{
		private NJS_POINT3 _element0;
	}
	
	[InlineArray(4)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_RECT_POINTS
	{
		private NJS_POINT3 _element0;
	}
	
	public struct NJS_SPHERE{
		public NJS_POINT3 c;
		public Float      r;
	}

	public struct NJS_CAPSULE{
		public NJS_POINT3 c1;
		public NJS_POINT3 c2;
		public Float      r;
	}

	public struct NJS_BOX{
		public NJS_BOX_POINTS v;
	}

	public struct NJS_RECT{
		public NJS_RECT_POINTS v;
	}
	/* 追加終わり */
	
	public struct NJS_VIEW {
		public NJS_MATRIX m;
		public Float   px,py,pz;
		public Float   vx,vy,vz;
		public Angle   roll;
		public Float   apx,apy,apz;
		public Float   avx,avy,avz;
		public Angle   aroll;
	}

	public struct NJS_SCREEN {
		public Float   dist;
		public Float   w,h;
		public Float   cx,cy;
	}

	/*--------------------------------------*/
	/*      Texture Structure               */
	/*--------------------------------------*/
	public unsafe struct NJS_TEXSURFACE {
		public Uint32 Type;
		public Uint32 BitDepth;
		public Uint32 PixelFormat;
		public Uint32 nWidth;
		public Uint32 nHeight;
		public Uint32 TextureSize;
		public Uint32 fSurfaceFlags;
		public Uint32 *pSurface;
		public Uint32 *pVirtual;
		public Uint32 *pPhysical;
	}
	
	public unsafe struct NJS_TEXINFO {
		public void*			   texaddr; /* texture address   			*/
		public NJS_TEXSURFACE	texsurface;	/* texture surface 				*/
	}

	public unsafe struct NJS_TEXNAME {
		public void            *filename;  /* texture filename strings     */
		public Uint32               attr;  /* texture attribute            */
		public Uint32            texaddr;  /* texture memory list address  */
	}

	public unsafe struct NJS_TEXLIST {
		public NJS_TEXNAME     *textures;  /* texture array                */
		public Uint32          nbTexture;  /* texture count                */
	}

	public struct NJS_TEXMEMLIST {
		public Uint32			globalIndex;/* global unique texture ID     */
		public Uint32			bank;		/* palette bank 				*/
		public Uint32			tspparambuffer;/* TSPParambuffer			*/
		public Uint32			texparambuffer;/* TextureParambuffer		*/
		public Uint32			texaddr;	/* texture flag					*/
		public NJS_TEXINFO		texinfo;	/* texinfo						*/
		public Uint16			count;		/* texture count  				*/
		public Uint16			dummy;
	}

	public unsafe struct NJS_TEXPALETTE {
		public void 			*palette;	/*	palette pointer				*/
		public Uint16 			mode;		/*	color mode					*/
		public Sint16 			bank;		/*	bank						*/
		public Sint16 			offset;		/*	entry offset				*/
		public Sint16 			count;		/*	entry count					*/
	}

	public struct NJS_TEXERRSTAT {
		public Uint32 n;
		public Uint32 globalIndex;
		public Sint32 texerr;
		public Sint32 gdstat;
		public Sint32 gderr;
		public Sint32 reserved0;
		public Sint32 reserved1;
		public Sint32 reserved2;
	}

	public struct NJS_PVRHEADERDATA {
		public Uint32 nTextureType;
		public Uint16 nWidth;
		public Uint16 nHeight;
	}

	/*--------------------------------------*/
	/*      Model Structure                 */
	/*--------------------------------------*/
	/*
	* NJS_MODEL
	*/
	public struct NJS_MATERIAL {
		public NJS_COLOR         diffuse;
		public NJS_COLOR        specular;
		public Float            exponent;
		public Uint32         attr_texId;  /* attribute and texture ID in texlist        */
		public Uint32          attrflags;  /* attribute flags */
	}

	public unsafe struct NJS_MESHSET {
		public Uint16          type_matId; /* meshset type and attr index
		                                      14-15 : meshset type bits
		                                      0-13 : material id(0-4095)  */
		public Uint16          nbMesh;     /* mesh count                   */
		public Sint16          *meshes;    /* mesh array                   */
		public Uint32          *attrs;     /* attribure                    */
		public NJS_VECTOR      *normals;   /* mesh normal list             */
		public NJS_COLOR       *vertcolor; /* polygon vertex color list    */
		public NJS_TEX         *vertuv;    /* polygon vertex uv list       */
	}

	public unsafe struct NJS_MESHSET_SADX {
		public Uint16          type_matId; /* meshset type and attr index
		                                      14-15 : meshset type bits
		                                      0-13 : material id(0-4095)  */
		public Uint16          nbMesh;     /* mesh count                   */
		public Sint16          *meshes;    /* mesh array                   */
		public Uint32          *attrs;     /* attribure                    */
		public NJS_VECTOR      *normals;   /* mesh normal list             */
		public NJS_COLOR       *vertcolor; /* polygon vertex color list    */
		public NJS_TEX         *vertuv;    /* polygon vertex uv list       */
		public void            *buffer;    /* A pointer to MeshSetBuffer. See definition in direct3d.h. */
	}

	public unsafe struct NJS_MODEL {
		public NJS_POINT3      *points;    /* vertex list                  */
		public NJS_VECTOR      *normals;   /* vertex normal list           */
		public Sint32          nbPoint;    /* vertex count                 */
		public NJS_MESHSET     *meshsets;  /* meshset list                 */
		public NJS_MATERIAL    *mats;      /* material list                */
		public Uint16          nbMeshset;  /* meshset count                */
		public Uint16          nbMat;      /* material count               */
		public NJS_POINT3      center;     /* model center                 */
		public Float			r;		   /* ??????????? */
	}

	public unsafe struct NJS_MODEL_SADX {
		public NJS_POINT3      *points;    /* vertex list                  */
		public NJS_VECTOR      *normals;   /* vertex normal list           */
		public Sint32          nbPoint;    /* vertex count                 */
		public NJS_MESHSET_SADX *meshsets;  /* meshset list                 */
		public NJS_MATERIAL    *mats;      /* material list                */
		public Uint16          nbMeshset;  /* meshset count                */
		public Uint16          nbMat;      /* material count               */
		public NJS_POINT3      center;     /* model center                 */
		public Float			r;			/* ??????????? */
		public void            *buffer;
	}

	public unsafe struct struct_0
	{
		public sbyte DataType;
		public sbyte ElementSize;
		public short ElementCount;
		public int field_4;
		public void *Data;
		public int DataSize;
	}

	public unsafe struct SA2B_Model
	{
		public struct_0 *Vertices;
		public int field_4;
		public void *Poly;
		public int field_C;
		public short PolyCount;
		public short field_12;
		public NJS_VECTOR Center;
		public float Radius;
	}

	/*
	 * NJS_OBJECT
	 */
	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_POSITION
	{
		private Float _element0;
	}
	
	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_ANGLE
	{
		private Angle _element0;
	}
	
	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_SCALE
	{
		private Float _element0;
	}
	
	public unsafe struct NJS_OBJECT {
		public Uint32          evalflags;  /* evalation flags              */
		public void            *model;     /* model data pointer           */
		public NJS_POSITION    pos;     /* translation                  */
		public NJS_ANGLE       ang;     /* rotation                     */
		public NJS_SCALE       scl;     /* scaling                      */
		public NJS_OBJECT      *child;     /* child object                 */
		public NJS_OBJECT      *sibling;   /* sibling object               */

		public NJS_MODEL* basicmodel
		{
			get { return (NJS_MODEL*)model; }
			set { model = value; }
		}

		public NJS_MODEL_SADX* basicdxmodel
		{
			get {return (NJS_MODEL_SADX*)model;}
			set { model = value; }
		}

		public NJS_CNK_MODEL* chunkmodel
		{
			get { return (NJS_CNK_MODEL*)model; }
			set { model = value; }
		}

		public SA2B_Model* sa2bmodel
		{
			get { return (SA2B_Model*)model; }
			set { model = value; }
		}

		public static NJS_OBJECT* _getNodeByIndex(NJS_OBJECT* _obj, ref int index)
		{
			do
			{
				if (index-- == 0)
					return _obj;
				if (_obj->child != null)
				{
					NJS_OBJECT* tmp = _getNodeByIndex(_obj->child, ref index);
					if (tmp != null)
						return tmp;
				}
				_obj = _obj->sibling;
			} while (_obj != null);
			return null;
		}

		// _getnode is now an extension to this struct.

		public readonly int countnodes()
		{
			int result = 1;
			if (child != null)
				result += child->countnodes();
			if (sibling != null)
				result += sibling->countnodes();
			return result;
		}

		public readonly int countanimated()
		{
			int result = (evalflags & NJD_EVAL_SKIP) == NJD_EVAL_SKIP ? 0 : 1;
			if (child != null)
				result += child->countanimated();
			if (sibling != null)
				result += sibling->countanimated();
			return result;
		}

		public readonly int countmorph()
		{
			int result = (evalflags & NJD_EVAL_SHAPE_SKIP) == NJD_EVAL_SHAPE_SKIP ? 0 : 1;
			if (child != null)
				result += child->countmorph();
			if (sibling != null)
				result += sibling->countmorph();
			return result;
		}

	}

	/*
	 * NJS_MOTION
	 */
	/* key frame animation */
	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_ANIMATION_KEY_FRAME
	{
		private Float _element0;
	}
	
	public struct NJS_MKEY_F{
		public Uint32            keyframe;
		public NJS_ANIMATION_KEY_FRAME key;
	}

	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_ANIMATION_KEY_ANGLE
	{
		private Angle _element0;
	}
	
	public struct NJS_MKEY_A{
		public Uint32                  keyframe;
		public NJS_ANIMATION_KEY_ANGLE key;     /* angle                        */
	}

	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_ANIMATION_KEY_AXIS
	{
		private Float _element0;
	}
	
	public struct NJS_MKEY_AX 
	{
		public Uint32                 keyframe;
		public Angle                  angle;      /* angle */
		public NJS_ANIMATION_KEY_AXIS axe;     /* axis vector */
	}

	public unsafe struct NJS_MKEY_P
	{
		public Uint32 keyframe;
		public void   *key;        /* pointer                     */
	}

	public struct NJS_MKEY_F1
	{
		public Uint32 keyframe;
		public Float  key;
	}

	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_ANIMATION_KEY_FRAME_2
	{
		private Float _element0;
	}
	
	public struct NJS_MKEY_F2
	{
		public Uint32                    keyframe;
		public NJS_ANIMATION_KEY_FRAME_2 key;      // light’s range maybe. Maybe someone else knows.
	}

	public struct NJS_MKEY_SPOT
	{
		public Uint32 keyframe;
		public Float  nrang;
		public Float  frang;
		public Angle  iang;
		public Angle  oang;
	}

	public struct NJS_MKEY_UI32
	{
		public Uint32 keyframe;
		public Uint32 key;
	}

	public struct NJS_MKEY_SI32
	{
		public Uint32 keyframe;
		public Sint32 key;
	}
	
	[InlineArray(4)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_ANIMATION_KEY_QUATERNION
	{
		private Float _element0;
	}
	
	public struct NJS_MKEY_QUAT
	{
		public Uint32                       keyframe;
		public NJS_ANIMATION_KEY_QUATERNION key;
	}
	
	/*
	 * NJS_MDATA
	 */
	// I'll just make all the pointer arrays single values for now until an issue comes up. Was [i] before, no indexing right now for them.
	
	[InlineArray(1)]
	[StructLayout(LayoutKind.Sequential)]
    public struct MOTION_DATA_1
    {
    	private Uint32 _element0;
    }
	
	/* 1 factor : pos or ang or scl or shape or vec */
	public unsafe struct NJS_MDATA1
	{
		public void          *p;      /* factor pointer */
		public MOTION_DATA_1 nb;      /* factor count   */
	}

	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct MOTION_DATA_2
	{
		private Uint32 _element0;
	}
	
	/* 2 factors : pos and ang, pos and vec(light motion), etc      */
	public unsafe struct NJS_MDATA2
	{
		
		public void            *p0;      /* factor pointer */
		public void            *p1;
		public MOTION_DATA_2   nb;      /* factor count */
	}

	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct MOTION_DATA_3
	{
		private Uint32 _element0;
	}
	
    /* 3 factors : pos and ang and scl, pos and ang and shape, etc  */
	public unsafe struct NJS_MDATA3
	{
		public void          *p0;   /* factor pointer */
		public void          *p1;
		public void          *p2;
		public MOTION_DATA_3 nb;    /* factor count */
	}

	[InlineArray(4)]
	[StructLayout(LayoutKind.Sequential)]
	public struct MOTION_DATA_4
	{
		private Uint32 _element0;
	}
	
	/* 4 factors : pos and ang and scl and shape, etc               */
	public unsafe struct NJS_MDATA4
	{
		public void            *p0;      /* factor pointer               */
		public void            *p1;
		public void            *p2;
		public void            *p3;
		public MOTION_DATA_4   nb;      /* factor count                 */
	}

	[InlineArray(5)]
	[StructLayout(LayoutKind.Sequential)]
	public struct MOTION_DATA_5
	{
		private Uint32 _element0;
	}
	
	/* 5 factors : etc */
	public unsafe struct NJS_MDATA5
	{
		public void          *p0;      /* factor pointer               */
		public void          *p1;
		public void          *p2;
		public void          *p3;
		public void          *p4;
		public MOTION_DATA_5 nb;       /* factor count                 */
	}

	public unsafe struct NJS_MOTION
	{
		public void            *mdata;     /* NJS_MDATA array              */
		public Uint32          nbFrame;    /* frame count                  */
		public Uint16          type;       /* motion type  NJD_MTYPE_...   */
		public Uint16          inp_fn;     /* interpolation & factor count */
	}

	public unsafe struct NJS_ACTION
	{
		public NJS_OBJECT      *@object;    /* Object Tree top pointer      */
		public NJS_MOTION      *motion;    /* motion                       */
	}

	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct MOTION_LINK_FRAMES
	{
		private Float _element0;
	}
	
	public unsafe struct NJS_MOTION_LINK
	{
		public NJS_MOTION		  *motion0;   /* motion's pointers */
		public NJS_MOTION		  *motion1;
		public MOTION_LINK_FRAMES frame;        /* current frames */
	}

	public unsafe struct NJS_ACTION_LINK
	{
		public NJS_OBJECT		*@object;		/* object's pointer */
		public NJS_MOTION_LINK	*motionlink;	/* motion-link's pointer */
	}

	/*
	 * 3DLIB WORK BUFFER
	 */
	[StructLayout(LayoutKind.Explicit)]
	public struct NJS_CLIP_BUF{
		[FieldOffset(0)] public Uint32 work;
		[FieldOffset(0)] public Uint32 clip;
	}

	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct VERTEX_BUF_INTENSITY
	{
		private Float _element0;
	}
	
	public struct NJS_VERTEX_BUF
	{
		public NJS_CLIP_BUF             a;			/* union			: 0		*/
		public Float		            sx,sy;		/* screen point		: 4 8		*/
		public Float		            oow;		/* 1/w				: 12		*/
		public NJS_POINT3	            point;		/* vertex point		: 16		*/
		public Uint32		            reserve;	/* clip				: 28		*/
		public Float		            u,v;		/* U, V				: 32 36		*/
		public VERTEX_BUF_INTENSITY		inten;	    /* Intensity		: 40		*/
		public NJS_VECTOR	            vector;		/* vertex normal	: 48		*/
		public Uint32		            flag;		/* flag				: 60		*/
	}		                                        /* TotalSize		: 64		*/

	public struct NJS_VERTEX_BUF2
	{
		public NJS_CLIP_BUF a;			/* union			: 0		*/
		public Float		sx,sy;		/* screen point		: 4 8	*/
		public Float		oow;		/* 1/w				: 12	*/
		public NJS_POINT3	point;		/* vertex point		: 16	*/
		public Uint32		reserve;	/* clip				: 28	*/
		public NJS_ARGB	    col;		/* color			: 32	*/
		public NJS_VECTOR	vector;		/* vertex normal	: 48	*/
		public Uint32		flag;		/* flag				: 60	*/
	}			                        /* TotalSize		: 64	*/
	
	public struct NJS_VERTEX_BUF_0
	{
		public NJS_CLIP_BUF         a;			/* union			: 0			*/
		public Float		        sx,sy;		/* screen point		: 4 8		*/
		public Float		        oow;		/* 1/w				: 12		*/
		public NJS_POINT3	        point;		/* vertex point		: 16		*/
		public Uint32		        reserve;	/* clip				: 28		*/
		public Float		        u,v;		/* U, V				: 32 36		*/
		public VERTEX_BUF_INTENSITY	inten;	    /* Intensity		: 40		*/
		public NJS_VECTOR	        vector;		/* vertex normal	: 48		*/
		public Uint32		        flag;		/* flag				: 60		*/
	}

	public struct NJS_VERTEX_BUF_1
	{
		public NJS_CLIP_BUF a;			/* union			: 0		*/
		public Float		sx,sy;		/* screen point		: 4 8	*/
		public Float		oow;		/* 1/w				: 12	*/
		public NJS_POINT3	point;		/* vertex point		: 16	*/
		public Uint32		reserve;	/* clip				: 28	*/
		public NJS_ARGB	    col;        /* color			: 32	*/
		public NJS_VECTOR	vector;		/* vertex normal	: 48	*/
		public Uint32		flag;		/* flag				: 60	*/
	}

	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct VERTEX_BUF_PACK_COLOR
	{
		private Uint32 _element0;
	}
	
	public struct NJS_VERTEX_BUF_3
	{
		public NJS_CLIP_BUF          a;			/* union			: 0		*/
		public Float		         sx,sy;		/* screen point		: 4 8	*/
		public Float		         oow;		/* 1/w				: 12	*/
		public Float		         u,v;		/* U V				: 16 20	*/
		public VERTEX_BUF_PACK_COLOR col;		/* pack col			: 24	*/
		public NJS_POINT3	         point;		/* vertex point		: 32	*/
		public NJS_VECTOR	         vector;	/* vertex normal	: 44	*/
		public Uint32		         flag;		/* flag				: 56	*/
		public Uint32		         reserve;	/* clip				: 60	*/
	}

	public struct NJS_VERTEX_BUF_7
	{
		public NJS_CLIP_BUF         a;			/* union			: 0		*/
		public Float		        sx,sy;		/* screen point		: 4 8	*/
		public Float		        oow;		/* 1/w				: 12	*/
		public NJS_POINT3	        point;		/* vertex point		: 16	*/
		public Uint32		        reserve;	/* clip				: 28	*/
		public Float		        u,v;		/* U, V				: 32 36	*/
		public VERTEX_BUF_INTENSITY inten;	    /* Intensity		: 40	*/
		public NJS_VECTOR	        vector;		/* vertex normal	: 48	*/
		public Uint32		        flag;		/* flag				: 60	*/
	}

	public struct NJS_VERTEX_BUF_X
	{
		public NJS_VECTOR	vector;		/* vertex normal	: 0	*/
		public Uint32		clip;		/* clip				: 12	*/
		public Float		sx,sy;		/* screen point		: 16 20	*/
		public Float		oow;		/* 1/w				: 24	*/
		public Float		inten;		/* intensity		: 28	*/
	}
	
	/*--------------------------------------*/
	/*      Light Structure                 */
	/*--------------------------------------*/
	/*
	 * NJS_LIGHT_CAL
	 */
	public struct NJS_LIGHT_CAL
	{
	/*************/
		public Float       ratten;         /* attenuation rate             */
		public Float       ipd;		    /* inner product                */
	/*************/
		public Float       nrr;            /* limit judgment value         */
		public Float       frr;            /* limit judgment value         */
		public Float       cosi;           /* limit judgment value         */
		public Float       cose;           /* limit judgment value         */
		public Float		idev;           /* judgment value of devision   */
		public Float		odev;           /* judgment value of devision   */
		public Float       rate;           /* attenuation rate(calculated) */
		public Float       intns;          /* Intensity (0-1)              */
		public Int         exp;            /* exponent(SGI):material       */
	/*************/
		public Int         reserve;        /*                              */
	/*************/
		public NJS_POINT3  lpnt;           /* point vector                 */
		public NJS_VECTOR  lvctr;          /* directional vector           */
	/*************/
		public NJS_VECTOR  lmvctr;         /* directional vector           */
	/*************/
		public NJS_ARGB    atten;          /* intns * argb                 */
		public NJS_ARGB    amb;            /* iamb*atten                   */
		public NJS_ARGB    dif;            /* idif*atten                   */
		public NJS_ARGB    spc;            /* ispc*atten                   */
	/*************/
		public NJS_ARGB    mamb;           /* amb*material                 */
		public NJS_ARGB    mdif;           /* dif*material                 */
		public NJS_ARGB    mspc;           /* spc*material                 */
	/*************/
	}

	/*
	 * NJS_LIGHT_ATTR
	 */
	public unsafe struct NJS_LIGHT_ATTR
	{
		public Int             lsrc;       /* the kind of light source     */
		public Float           iamb;       /* ambient's intensity          */
		public Float           idif;       /* deffuse light's intensity    */
		public Float           ispc;       /* specular light's intensity   */
		public Float           nrang;      /* limit value (nearest)        */
		public Float           frang;      /* limit value (farthest)       */
		public void*           func;       /* the pointer of Callback func.*/
		public Angle           iang;       /* limit value (inside)         */
		public Angle           oang;       /* limit value (outside)        */
		public NJS_ARGB        argb;       /* light's color                */
	}

	/*
	 * NJS_LIGHT
	 */
	public struct NJS_LIGHT
	{
		public NJS_MATRIX      mtrx;       /* matrix                       */
		public NJS_POINT3      pnt;        /* point vector                 */
		public NJS_VECTOR      vctr;       /* directional vector           */
		public Int             stat;       /* status                       */
		public Int             reserve;    /* reserve                      */
		public NJS_LIGHT_CAL   ltcal;      /* calculation                  */
		public NJS_LIGHT_ATTR  attr;       /* attribute                    */
	}

	/*
	 * NJS_LIGHT_MATERIAL
	 */
	public struct NJS_LIGHT_MATERIAL
	{
		public NJS_ARGB        ambient;    /* Ambient color from Material	*/
		public NJS_ARGB        diffuse;    /* Diffuse color from Material	*/
		public NJS_ARGB        specular;   /* Specular color from Material	*/
		public Float           exponent;   /* Exponent from Material		*/
	}

	/*
	 * NJF_LIGHT_FUNC
	 */
	// typedef void (*)(NJS_ARGB*, NJS_POINT3*, NJS_VECTOR*, NJS_LIGHT_PTR);
	// Is now a global delegate type.

	/*--------------------------------------*/
	/*      Camera Structure                */
	/*--------------------------------------*/

	public struct NJS_CAMERA
	{
		public Float px, py, pz;
		public Float vx, vy, vz;
		public Angle roll;
		public Angle ang;
		public Float n_clip;
		public Float f_clip;
		public NJS_VECTOR lx,ly;
	}

	/*--------------------------------------*/
	/*   Light & Camera Motion Structure    */
	/*--------------------------------------*/

	public unsafe struct NJS_LACTION
	{
		public NJS_LIGHT	*light;
		public NJS_MOTION	*motion;
	}

	public unsafe struct NJS_CACTION
	{
		public NJS_CAMERA	*camera;
		public NJS_MOTION	*motion;
	}

	public unsafe struct NJS_MOTION_DATA
	{
		public Float	*pos;
		public Angle	*ang;
		public Float	*scl;
	} ;

	public unsafe struct NJS_CMOTION_DATA
	{
		public Float	*pos;
		public Float	*vect;
		public Angle	*roll;
		public Angle	*ang;
	}

	public unsafe struct NJS_LMOTION_DATA
	{
		public Float	*pos;
		public Float	*vect;
		public Float	*rgb;
		public Float	*inten;
		public Float 	*rang;
		public Angle	*ang;
	}

	/*--------------------------------------*/
	/*      Scroll Structure                */
	/*--------------------------------------*/
	/*
	 * NJS_SCLATTR
	 */
	// typedef Uint32 NJS_SCLATTR;     /* scroll attribute structure   */
	// Now Global

	/*
	 * NJS_SCLMTRX
	 */
	// typedef Float NJS_SCLMTRX[4];   /* scroll rotation matrix       */
	// Now global

	/*
	 *NJS_SCROLL
	 */
	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_SCROLL_CLIP
	{
		private NJS_POINT2 _element0;
	}
	public unsafe struct NJS_SCROLL{
		public Uint16           celps;          /* pixel size of the cells      */
		public Uint16           mapw;           /* number of the width of map   */
		public Uint16           maph;           /* number of the height of map  */
		public Uint16           sw,sh;          /* size of the scroll draw      */
		public NJS_TEXLIST*     list;			/* texlist ID                   */
		public Uint32           *map;           /* map array pointer            */
		public Float            px,py;          /* scroll transration           */
		public Float            bx,by;          /* map draw scroll              */
		public Float            pr;             /* priority                     */
		public Uint16           sflag;          /* scale flag                   */
		public Float            sx,sy;          /* scale x,y                    */
		public Float		    spx,spy;		/* center of scale x,y			*/
		public Uint16           mflag;          /* matrix flag                  */
		public Float            cx,cy;          /* center of rotation x,y       */
		public NJS_SCLMTRX      m;              /* rotation matrix              */
		public Uint32           colmode;        /* color mode                   */
		public NJS_SCROLL_CLIP	clip;
		public NJS_SCLATTR      attr;           /* scroll attribute             */
		public NJS_COLOR	    sclc;
	}

	public static class ScrollMatrix
	{
		public const int _SM00 = 0, _SM01 = 1,
			             _SM10 = 2, _SM11 = 3;
	}

	/*--------------------------------------*/
	/*      Sprite                          */
	/*--------------------------------------*/
	public struct NJS_TEXANIM{
		public Sint16		sx,sy;			/* size				*/
		public Sint16       cx,cy;          /* center           */
		public Sint16       u1,v1;          /* upper left       */
		public Sint16       u2,v2;          /* lower right      */
		public Sint16       texid;          /* texture id       */
		public Sint16       attr;           /* attribute        */
	}

	public unsafe struct NJS_SPRITE{
		public NJS_POINT3  p;        /* point            */
		public Float             sx,sy;    /* scale            */
		public Angle             ang;      /* angle            */
		public NJS_TEXLIST *tlist;   /* texture list     */
		public NJS_TEXANIM       *tanim;   /* animation list   */
	}

	/*--------------------------------------*/
	/*      Low Level                       */
	/*--------------------------------------*/

	public struct NJS_POLYGON_VTX
	{
		public Float	x;
		public Float	y;
		public Float	z;
		public Uint32	col;
	}

	public struct NJS_TEXTURE_VTX
	{
		public Float	x;
		public Float	y;
		public Float	z;
		public Float	u;
		public Float	v;
		public Uint32	col;
	}

	public struct NJS_TEXTUREH_VTX
	{
		public Float	x;
		public Float	y;
		public Float	z;
		public Float	u;
		public Float	v;
		public Uint32	bcol;
		public Uint32	ocol;
	}

	/*--------------------------------------*/
	/*      Math                            */
	/*--------------------------------------*/
	public unsafe struct NJS_SPLINE{
		public int		keys;			/* keyframes between two points which must be interpolated */
		public int		*iparam;		/* attribute data (integer) */
		public float	*fparam;		/* attribute data (float) */
	}

	[InlineArray(3)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_QUATERNION_VECTOR
	{
		private float _element0;
	}
	
	public struct NJS_QUATERNION{
		public float	             re;				/* real (or scalor) part of quaternion		*/
		public NJS_QUATERNION_VECTOR im;				/* imaginary (or vector) part of quaternion	*/
	}
	
	/*--------------------------------------*/
	/*      Multi Pass                      */
	/*--------------------------------------*/
	[InlineArray(5)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_PASS_INFO_SIZE
	{
		private Sint32 _element0;
	}
	public struct NJS_PASS_INFO
	{
		public Bool               bPreSort;
		public NJS_PASS_INFO_SIZE nSize;
	}
	
	[InlineArray(8)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_VERTEXBUFFER_INFO_PASS_INFO
	{
		private NJS_PASS_INFO _element0;
	}
	public struct NJS_VERTEXBUFFER_INFO
	{
		public Sint32                          nNumOfMaxPass;
		public NJS_VERTEXBUFFER_INFO_PASS_INFO sPassInfo;
	}


	/*--------------------------------------*/
	/*      Quad Draw                       */
	/*--------------------------------------*/

	public struct NJS_QUAD_TEXTURE
	{
		public Float	x1,y1,x2,y2;
		public Float	u1,v1,u2,v2;
	}

	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct NJS_QUAD_TEXTURE_EX_DUMMY_2
	{
		private Uint32 _element0;
	}
	public struct NJS_QUAD_TEXTURE_EX
	{
		public Float	                   x,y,z;
		public Float	                   vx1,vy1;
		public Float	                   vx2,vy2;
		public Uint32	                   dmy;
		public Float	                   u,v;
		public Float	                   vu1,vv1;
		public Float	                   vu2,vv2;
		public NJS_QUAD_TEXTURE_EX_DUMMY_2 dmy2;
	}

	
	/*======================================*/
	/*                                      */
	/*      Chunk Table                     */
	/*                                      */
	/*======================================*/
	/* Chunk type offset */
	public const uint NJD_NULLOFF = 0; /* null chunk (16 bits size)            */
	public const uint NJD_BITSOFF = 1; /* chunk bits offset (16 bits size)     */
	public const uint NJD_TINYOFF = 8; /* chunk tiny offset (32 bits size)     */
	public const uint NJD_MATOFF = 16; /* chunk material offset (32 bits size) */
	public const uint NJD_VERTOFF = 32; /* chunk vertex offset (32 bits size)   */
	public const uint NJD_VOLOFF = 56; /* chunk volume offset (32 bits size)   */
	public const uint NJD_STRIPOFF = 64; /* chunk strip offset                   */
	public const uint NJD_ENDOFF = 255; /* end chunk offset (16 bits size)      */

	/*------------*/
	/* Chunk Null */
	/*------------*/
	/* <Format>=[ChunkHead(16)](16 bits chunk) */
	public const uint NJD_CN = (NJD_NULLOFF + 0);/* NULL chunk for boundary control      */

	/*-----------*/
	/* Chunk End */
	/*-----------*/
	/* <Format>=[ChunkHead(16)](16 bits chunk) */
	public const uint NJD_CE = (NJD_ENDOFF + 0);

	/*------------*/
	/* Chunk Bits */
	/*------------*/
	/* <Format>=[bits(8)|ChunkHead(8)](16 bits chunk) */
	/* BA  : Blend Alpha                      */
	/*       13-11 = SRC Alpha Instruction(3) */
	/*       10- 8 = DST Alpha Instruction(3) */
	/* DA  : Mipmap 'D' adjust                */
	/*       11- 8 = Mipmap 'D' adjust(4)     */
	/* EXP : Specular Exponent                */
	/*       12- 8 = Exponent(5) range:0-16   */
	/* CP  : Cache Polygon List               */
	/*       15- 8 = Cache Number range:0-255 */
	/* DP  : Draw Polygon List                */
	/*       15- 8 = Cache Number range:0-255 */
	public const uint NJD_CB_BA = (NJD_BITSOFF + 0);
	public const uint NJD_CB_DA = (NJD_BITSOFF + 1);
	public const uint NJD_CB_EXP = (NJD_BITSOFF + 2);
	public const uint NJD_CB_CP = (NJD_BITSOFF + 3);
	public const uint NJD_CB_DP = (NJD_BITSOFF + 4);
	
	/*------------*/
	/* Chunk Tiny */
	/*------------*/
	/* <Format>=[headbits(8)|ChunkHead(8)][texbits(3)|TexId(13)] (32 bits chunk) */
	/* TID : Set Texture                      */
	/*     <headbits>                         */
	/*       15-14 = FlipUV(2)                */
	/*       13-12 = ClampUV(2)               */
	/*       11- 8 = Mipmap 'D' adjust(4)     */
	/*     <texbits>                          */
	/*       15-14 = Filter Mode(2)           */
	/*       13    = Super Sample(1)          */
	/*     (TexId Max = 8191)                 */
	public const uint NJD_CT_TID = (NJD_TINYOFF + 0);

	/* 2para modifier */
	public const uint NJD_CT_TID2 = (NJD_TINYOFF + 1);

	/*----------------*/
	/* Chunk Material */
	/*----------------*/
	/* <Format>=[ChunkHead][Size][Data]                        */
	/*       13-11 = SRC Alpha Instruction(3)                  */
	/*       10- 8 = DST Alpha Instruction(3)                  */
	/* D  : Diffuse (ARGB)                            bit 0    */
	/* A  : Ambient (RGB)                             bit 1    */
	/* S  : Specular(ERGB) E:exponent(5) range:0-16   bit 2    */
	public const uint NJD_CM_D = (NJD_MATOFF + 1);    /* [CHead][4(Size)][ARGB]              */
	public const uint NJD_CM_A = (NJD_MATOFF + 2);    /* [CHead][4(Size)][NRGB] N: NOOP(255) */
	public const uint NJD_CM_DA = (NJD_MATOFF + 3);   /* [CHead][8(Size)][ARGB][NRGB]        */
	public const uint NJD_CM_S = (NJD_MATOFF + 4);    /* [CHead][4(Size)][ERGB] E: Exponent  */
	public const uint NJD_CM_DS = (NJD_MATOFF + 5);   /* [CHead][8(Size)][ARGB][ERGB]        */
	public const uint NJD_CM_AS = (NJD_MATOFF + 6);   /* [CHead][8(Size)][NRGB][ERGB]        */
	public const uint NJD_CM_DAS = (NJD_MATOFF + 7);  /* [CHead][12(Size)][ARGB][NRGB][ERGB] */

	/* Bump */
	public const uint NJD_CM_BU = (NJD_MATOFF + 8);  /* [CHead][12(Size)][dx(16)][dy(16)][dz(16)]
										                [ux(16)][uy(16)][uz(16)]            */

	/* 2para modifier */
	public const uint NJD_CM_D2 = (NJD_MATOFF + 9);    /* [CHead][4(Size)][ARGB]              */
	public const uint NJD_CM_A2 = (NJD_MATOFF + 10);   /* [CHead][4(Size)][NRGB] N: NOOP(255) */
	public const uint NJD_CM_DA2 = (NJD_MATOFF + 11);  /* [CHead][8(Size)][ARGB][NRGB]        */
	public const uint NJD_CM_S2 = (NJD_MATOFF + 12);   /* [CHead][4(Size)][ERGB] E: Exponent  */
	public const uint NJD_CM_DS2 = (NJD_MATOFF + 13);  /* [CHead][8(Size)][ARGB][ERGB]        */
	public const uint NJD_CM_AS2 = (NJD_MATOFF + 14);  /* [CHead][8(Size)][NRGB][ERGB]        */
	public const uint NJD_CM_DAS2 = (NJD_MATOFF + 15); /* [CHead][12(Size)][ARGB][NRGB][ERGB] */

	/*--------------*/
	/* Chunk Vertex */
	/*--------------*/
	/* <Format>=[headbits(8)|ChunkHead(8)]                                    */
	/*          [Size(16)][IndexOffset(16)][nbIndices(16)]                    */
	/*     <headbits>(NF only)                                                */
	/*        9- 8 = WeightStatus(2) Start, Middle, End                       */
	/* VN  : use vertex normal                                                */
	/* VNX : 32bits vertex normal  reserved(2)|x(10)|y(10)|z(10)              */
	/* SH  : SH4 optimize                                                     */
	/* D8  : Diffuse ARGB8888 only                                            */
	/* S5  : Diffuse RGB565 and Specular RGB565                               */
	/* S4  : Diffuse RGB4444 and Specular RGB565                              */
	/* IN  : Diffuse(16)|Specular(16)                                         */
	/* NF  : NinjaFlags32 for extention                                       */
	/* UF  : UserFlags32                                                      */
 
	/* optimize for SH4 */
	public const uint NJD_CV_SH = (NJD_VERTOFF + 0);     /* x,y,z,1.0F, ...                 */
	public const uint NJD_CV_VN_SH = (NJD_VERTOFF + 1);  /* x,y,z,1.0F,nx,ny,nz,0.0F,...    */

	/* chunk vertex */
	public const uint NJD_CV = (NJD_VERTOFF + 2);     /* x,y,z, ...                      */
	public const uint NJD_CV_D8 = (NJD_VERTOFF + 3);  /* x,y,z,D8888,...                 */
	public const uint NJD_CV_UF = (NJD_VERTOFF + 4);  /* x,y,z,UserFlags32, ...          */
	public const uint NJD_CV_NF = (NJD_VERTOFF + 5);  /* x,y,z,NinjaFlags32,...          */
	public const uint NJD_CV_S5 = (NJD_VERTOFF + 6);  /* x,y,z,D565|S565,...             */
	public const uint NJD_CV_S4 = (NJD_VERTOFF + 7);  /* x,y,z,D4444|S565,...            */
	public const uint NJD_CV_IN = (NJD_VERTOFF + 8);  /* x,y,z,D16|S16,...               */

	public const uint NJD_CV_VN = (NJD_VERTOFF + 9);     /* x,y,z,nx,ny,nz, ...             */
	public const uint NJD_CV_VN_D8 = (NJD_VERTOFF + 10); /* x,y,z,nx,ny,nz,D8888,...        */
	public const uint NJD_CV_VN_UF = (NJD_VERTOFF + 11); /* x,y,z,nx,ny,nz,UserFlags32,...  */
	public const uint NJD_CV_VN_NF = (NJD_VERTOFF + 12); /* x,y,z,nx,ny,nz,NinjaFlags32,... */
	public const uint NJD_CV_VN_S5 = (NJD_VERTOFF + 13); /* x,y,z,nx,ny,nz,D565|S565,...    */
	public const uint NJD_CV_VN_S4 = (NJD_VERTOFF + 14); /* x,y,z,nx,ny,nz,D4444|S565,...   */
	public const uint NJD_CV_VN_IN = (NJD_VERTOFF + 15); /* x,y,z,nx,ny,nz,D16|S16,...      */

	public const uint NJD_CV_VNX = (NJD_VERTOFF + 16);    /* x,y,z,nxyz32, ...               */
	public const uint NJD_CV_VNX_D8 = (NJD_VERTOFF + 17); /* x,y,z,nxyz32,D8888,...          */
	public const uint NJD_CV_VNX_UF = (NJD_VERTOFF + 18); /* x,y,z,nxyz32,UserFlags32,...    */


	/*--------------*/
	/* Chunk vOlume */
	/*--------------*/
	/* UserFlags N=0,1(16bit*1),2(16bit*2),3(16bit*3)                         */
	/* <Format P3>=[ChunkHead(16)][Size(16)][UserOffset(2)|nbPolygon(14)]     */
	/*            i0, i1, i2, UserflagPoly0(*N),                              */
	/*            i3, i4, i5, UserflagPoly1(*N), ...                          */
	/* <Format P4>=[ChunkHead(16)][Size(16)][UserOffset(2)|nbPolygon(14)]     */
	/*            i0, i1, i2, i3, UserflagPoly0(*N),                          */
	/*            i4, i5, i6, i7, UserflagPoly1(*N), ...                      */
	/* <Format ST>=[ChunkHead(16)][Size(16)][UserOffset(2)|nbStrip(14)]       */
	/*          [flag|len, i0, i1, i2, Userflag2(*N), i3, Userflag3(*N), ...  */
	/* P3  : Polygon3     (Modifier Volume)                                   */
	/* P4  : Polygon4                                                         */
	/* ST  : triangle STrip(Trimesh)                                          */

	public const uint NJD_CO_P3 = (NJD_VOLOFF + 0);
	public const uint NJD_CO_P4 = (NJD_VOLOFF + 1);
	public const uint NJD_CO_ST = (NJD_VOLOFF + 2);

	/*-------------*/
	/* Chunk Strip */
	/*-------------*/
	/* UserFlags N=0,1(16bit*1),2(16bit*2),3(16bit*3)                         */
	/* <Format1>=[CFlags(8)|CHead(8)][Size(16)][UserOffset(2)|nbStrip(14)]    */
	/*           [flag(1)|len(15), index0(16), index1(16),                    */
	/*            index2, UserFlag2(*N), ...]                                 */
	/* <Format2>=[CFlags(8)|CHead(8)][Size(16)][UserOffset(2)|nbStrip(14)]    */
	/*           [flag(1)|len(15),                                            */
	/*            index0(16), U0(16), V0(16),                                 */
	/*            index1, U1, V1,                                             */
	/*            index2, U2, V2, UserFlag2(*N), ... ]                        */
	/* <Format3>=[CFlags(8)|CHead(8)][Size(16)][UserOffset(2)|nbStrip(14)]    */
	/*           [flag(1)|len(15),                                            */
	/*            index0(16), vnx0(16), vny0(16), vnz0(16),                   */
	/*            index1, vnx1, vny1, vny1,                                   */
	/*            index2, vnx2, vny2, vnz2, UserFlag2(*N),                    */
	/*            index3, vnx2, vny2, vnz2, UserFlag3(*N), ... ]              */
	/* <Format4>=[CFlags(8)|CHead(8)][Size(16)][UserOffset(2)|nbStrip(14)]    */
	/*           [flag(1)|len(15),                                            */
	/*            index0(16), U0(16), V0(16), vnx0(16), vny0(16), vnz0(16),   */
	/*            index1, U1, V1, vnx1, vny1, vny1,                           */
	/*            index2, U2, V2, vnx2, vny2, vnz2, UserFlag2(*N),            */
	/*            index3, U3, V3, vnx3, vny3, vnz3, UserFlag3(*N), ... ]      */
	/* <Format5>=[CFlags(8)|CHead(8)][Size(16)][UserOffset(2)|nbStrip(14)]    */
	/*           [flag(1)|len(15),                                            */
	/*            index0(16), AR0(16), GB0(16),                               */
	/*            index1, AR1, GB1,                                           */
	/*            index2, AR2, GB2, UserFlag2(*N),                            */
	/*            index3, AR3, GB3, UserFlag3(*N), ... ]                      */
	/* <Format6>=[CFlags(8)|CHead(8)][Size(16)][UserOffset(2)|nbStrip(14)]    */
	/*           [flag(1)|len(15),                                            */
	/*            index0(16), U0(16), V0(16), AR0(16), GB0(16),               */
	/*            index1, U1, V1, AR1, GB1,                                   */
	/*            index2, U2, V2, AR2, GB2, UserFlag2(*N), ... ]              */
	/*                                                                        */
	/* << 2para modifiler >>                                                  */
	/* <Format7>=[CFlags(8)|CHead(8)][Size(16)][UserOffset(2)|nbStrip(14)]    */
	/*           [flag(1)|len(15),                                            */
	/*            index0(16), U0a(16), V0a(16), U0b(16), V0b(16),             */
	/*            index1, U1a, V1a, U1b, V1b,                                 */
	/*            index2, U2a, V2a, U2b, V2b, UserFlag2(*N), ... ]            */
	/*                                                                        */
	/* UV  : Uv (0-255)                                                       */
	/* UVH : Uv (0-1023)                                                      */
	/* VN  : Vertex Normal                                                    */
	/* D8  : Strip Color ARGB8888                                             */

	public const uint NJD_CS = (NJD_STRIPOFF + 0);      /* <Format1>   */
	public const uint NJD_CS_UVN = (NJD_STRIPOFF + 1);  /* <Format2>   */
	public const uint NJD_CS_UVH = (NJD_STRIPOFF + 2);  /* <Format2>   */

	public const uint NJD_CS_VN = (NJD_STRIPOFF + 3);      /* <Format3>   */
	public const uint NJD_CS_UVN_VN = (NJD_STRIPOFF + 4);  /* <Format4>   */
	public const uint NJD_CS_UVH_VN = (NJD_STRIPOFF + 5);  /* <Format4>   */

	public const uint NJD_CS_D8 = (NJD_STRIPOFF + 6);      /* <Format5>   */
	public const uint NJD_CS_UVN_D8 = (NJD_STRIPOFF + 7);  /* <Format6>   */
	public const uint NJD_CS_UVH_D8 = (NJD_STRIPOFF + 8);  /* <Format6>   */

	/* 2para modifier */
	public const uint NJD_CS_2 = (NJD_STRIPOFF + 9);     /* <Format1>   */
	public const uint NJD_CS_UVN2 = (NJD_STRIPOFF + 10); /* <Format7>   */
	public const uint NJD_CS_UVH2 = (NJD_STRIPOFF + 11); /* <Format7>   */

	/*======================================*/
	/*                                      */
	/*      Chunk Flags                     */
	/*                                      */
	/*======================================*/
	/*------------*/
	/* Chunk Bits */
	/*------------*/

	/** Flags Blending SRC **/

	/* ZER : Zero                                            */
	/* ONE : One                                             */
	/* OC  : `Other' Color                                   */
	/* IOC : Inverse `Other' Color                           */
	/* SA  : Src Alpha                                       */
	/* ISA : Inverse SRC Alpha                               */
	/* DA  : DST Alpha                                       */
	/* IDA : Inverse DST Alpha                               */

	/* Flag Blending Src */

	public const uint NJD_FBS_SHIFT = 11;
	public const uint NJD_FBS_ZER = (0 << (int)NJD_FBS_SHIFT);
	public const uint NJD_FBS_ONE = (1 << (int)NJD_FBS_SHIFT);
	public const uint NJD_FBS_OC = (2 << (int)NJD_FBS_SHIFT);
	public const uint NJD_FBS_IOC = (3 << (int)NJD_FBS_SHIFT);
	public const uint NJD_FBS_SA = (4 << (int)NJD_FBS_SHIFT);
	public const uint NJD_FBS_ISA = (5 << (int)NJD_FBS_SHIFT);
	public const uint NJD_FBS_DA = (6 << (int)NJD_FBS_SHIFT);
	public const uint NJD_FBS_IDA = (7 << (int)NJD_FBS_SHIFT);

	public const uint NJD_FBS_MASK = (0x7 << (int)NJD_FBS_SHIFT);

	/* Flag Blending Dst */

	public const uint NJD_FBD_SHIFT = 8;
	public const uint NJD_FBD_ZER = (0 << (int)NJD_FBD_SHIFT);
	public const uint NJD_FBD_ONE = (1 << (int)NJD_FBD_SHIFT);
	public const uint NJD_FBD_OC = (2 << (int)NJD_FBD_SHIFT);
	public const uint NJD_FBD_IOC = (3 << (int)NJD_FBD_SHIFT);
	public const uint NJD_FBD_SA = (4 << (int)NJD_FBD_SHIFT);
	public const uint NJD_FBD_ISA = (5 << (int)NJD_FBD_SHIFT);
	public const uint NJD_FBD_DA = (6 << (int)NJD_FBD_SHIFT);
	public const uint NJD_FBD_IDA = (7 << (int)NJD_FBD_SHIFT);

	public const uint NJD_FBD_MASK = (0x7 << (int)NJD_FBD_SHIFT);

	/** Flag 'D' Adjust **/

	public const uint NJD_FDA_SHIFT = 8;
	public const uint NJD_FDA_025 = (1 << (int)NJD_FDA_SHIFT);      /* 0.25 */
	public const uint NJD_FDA_050 = (2 << (int)NJD_FDA_SHIFT);      /* 0.50 */
	public const uint NJD_FDA_075 = (3 << (int)NJD_FDA_SHIFT);      /* 0.75 */
	public const uint NJD_FDA_100 = (4 << (int)NJD_FDA_SHIFT);      /* 1.00 */
	public const uint NJD_FDA_125 = (5 << (int)NJD_FDA_SHIFT);      /* 1.25 */
	public const uint NJD_FDA_150 = (6 << (int)NJD_FDA_SHIFT);      /* 1.50 */
	public const uint NJD_FDA_175 = (7 << (int)NJD_FDA_SHIFT);      /* 1.75 */
	public const uint NJD_FDA_200 = (8 << (int)NJD_FDA_SHIFT);      /* 2.00 */
	public const uint NJD_FDA_225 = (9 << (int)NJD_FDA_SHIFT);      /* 2.25 */
	public const uint NJD_FDA_250 = (10 << (int)NJD_FDA_SHIFT);     /* 2.25 */
	public const uint NJD_FDA_275 = (11 << (int)NJD_FDA_SHIFT);     /* 2.25 */
	public const uint NJD_FDA_300 = (12 << (int)NJD_FDA_SHIFT);     /* 3.00 */
	public const uint NJD_FDA_325 = (13 << (int)NJD_FDA_SHIFT);     /* 3.25 */
	public const uint NJD_FDA_350 = (14 << (int)NJD_FDA_SHIFT);     /* 3.50 */
	public const uint NJD_FDA_375 = (15 << (int)NJD_FDA_SHIFT);     /* 3.75 */

	public const uint NJD_FDA_MASK = (0xf << (int)NJD_FDA_SHIFT);

	/** Flag EXPonent range : 0-16 **/

	public const uint NJD_FEXP_SHIFT = 8;
	public const uint NJD_FEXP_00 = (0 << (int)NJD_FEXP_SHIFT);     /*  0.0 */
	public const uint NJD_FEXP_01 = (1 << (int)NJD_FEXP_SHIFT);     /*  1.0 */
	public const uint NJD_FEXP_02 = (2 << (int)NJD_FEXP_SHIFT);     /*  2.0 */
	public const uint NJD_FEXP_03 = (3 << (int)NJD_FEXP_SHIFT);     /*  3.0 */
	public const uint NJD_FEXP_04 = (4 << (int)NJD_FEXP_SHIFT);     /*  4.0 */
	public const uint NJD_FEXP_05 = (5 << (int)NJD_FEXP_SHIFT);     /*  5.0 */
	public const uint NJD_FEXP_06 = (6 << (int)NJD_FEXP_SHIFT);     /*  6.0 */
	public const uint NJD_FEXP_07 = (7 << (int)NJD_FEXP_SHIFT);     /*  7.0 */
	public const uint NJD_FEXP_08 = (8 << (int)NJD_FEXP_SHIFT);     /*  8.0 */
	public const uint NJD_FEXP_09 = (9 << (int)NJD_FEXP_SHIFT);     /*  9.0 */
	public const uint NJD_FEXP_10 = (10 << (int)NJD_FEXP_SHIFT);    /* 10.0 */
	public const uint NJD_FEXP_11 = (11 << (int)NJD_FEXP_SHIFT);    /* 11.0 */
	public const uint NJD_FEXP_12 = (12 << (int)NJD_FEXP_SHIFT);    /* 12.0 */
	public const uint NJD_FEXP_13 = (13 << (int)NJD_FEXP_SHIFT);    /* 13.0 */
	public const uint NJD_FEXP_14 = (14 << (int)NJD_FEXP_SHIFT);    /* 14.0 */
	public const uint NJD_FEXP_15 = (15 << (int)NJD_FEXP_SHIFT);    /* 15.0 */
	public const uint NJD_FEXP_16 = (16 << (int)NJD_FEXP_SHIFT);    /* 16.0 */

	public const uint NJD_FEXP_MASK = (0x1f << (int)NJD_FEXP_SHIFT);


	/*--------------------*/
	/* Chunk Multi Lights */
	/*--------------------*/
	public const uint NJD_CNK_EASY_MULTILIGHT_1 = 1;
	public const uint NJD_CNK_EASY_MULTILIGHT_2 = 2;
	public const uint NJD_CNK_EASY_MULTILIGHT_3 = 3;
	public const uint NJD_CNK_EASY_MULTILIGHT_4 = 4;
	public const uint NJD_CNK_EASY_MULTILIGHT_5 = 5;
	public const uint NJD_CNK_EASY_MULTILIGHT_6 = 6;

	public const uint NJD_CNK_EASY_MULTILIGHT_ALL = 0;

	public const uint NJD_CNK_SIMPLE_MULTILIGHT_1 = 1;
	public const uint NJD_CNK_SIMPLE_MULTILIGHT_2 = 2;
	public const uint NJD_CNK_SIMPLE_MULTILIGHT_3 = 3;
	public const uint NJD_CNK_SIMPLE_MULTILIGHT_4 = 4;
	public const uint NJD_CNK_SIMPLE_MULTILIGHT_5 = 5;
	public const uint NJD_CNK_SIMPLE_MULTILIGHT_6 = 6;

	public const uint NJD_CNK_SIMPLE_MULTILIGHT_ALL = 0;


	/*------------*/
	/* Chunk Tiny */
	/*------------*/
	/** TexId **/
	/* Flag FLip <headbits> */
	public const uint NJD_FFL_U = (Bit.BIT_15);
	public const uint NJD_FFL_V = (Bit.BIT_14);
	/* Flag CLamp <headbits> */
	public const uint NJD_FCL_U = (Bit.BIT_13);
	public const uint NJD_FCL_V = (Bit.BIT_12);

	/* Look at Chunk Bits about 'D' adust */

	/* Flag Filter Mode<texbits> */
	/* PS   : Point Sampled                   */
	/* BF   : Bilinear Filter                 */
	/* TF_A : Tri-liner Filter A              */
	/* TF_B : Tri-liner Filter B              */
	public const uint NJD_FFM_SHIFT = 14;
	public const uint NJD_FFM_PS = (0 << (int)NJD_FFM_SHIFT);
	public const uint NJD_FFM_BF = (1 << (int)NJD_FFM_SHIFT);
	public const uint NJD_FFM_TF_A = (2 << (int)NJD_FFM_SHIFT);
	public const uint NJD_FFM_TF_B = (3 << (int)NJD_FFM_SHIFT);

	public const uint NJD_FFM_MASK = (0x3 << (int)NJD_FFM_SHIFT);

	/* Flag Super Sample<texbits> */
	public const uint NJD_FSS = (Bit.BIT_13);

	public const uint NJD_TID_MASK = (~(NJD_FSS | NJD_FFM_MASK));

	/*--------------*/
	/* Chunk Vertex */
	/*--------------*/
	/* Flag Weight status (NF only) */
	public const uint NJD_FW_SHIFT = 8;
	public const uint NJD_FW_START = (0 << (int)NJD_FW_SHIFT);    /* Start  */
	public const uint NJD_FW_MIDDLE = (1 << (int)NJD_FW_SHIFT);   /* Middle */
	public const uint NJD_FW_END = (2 << (int)NJD_FW_SHIFT);      /* End    */

	public const uint NJD_FW_MASK = (0x2 << (int)NJD_FW_SHIFT);

	/* Flag Vertex */
	public const uint NJD_FV_SHIFT = 8;
	public const uint NJD_FV_CONT = (0x80 << (int)NJD_FV_SHIFT);   /* vertex calculation continue */

	/*-------------*/
	/* Chunk Strip */
	/*-------------*/
	/** Flag STrip **/
	/* <Format>=[ChunkFlags(8)|ChunkHead(8)](16 bits size)   */
	/* IL  : Ignore light                                    */
	/* IS  : Ignore specular                                 */
	/* IA  : Ignore ambient                                  */
	/* UA  : Use alpha                                       */
	/* DB  : Double side                                     */
	/* FL  : Flat shading                                    */
	/* ENV : Environment                                     */
	public const uint NJD_FST_SHIFT = 8;
	public const uint NJD_FST_IL = (0x01 << (int)NJD_FST_SHIFT);
	public const uint NJD_FST_IS = (0x02 << (int)NJD_FST_SHIFT);
	public const uint NJD_FST_IA = (0x04 << (int)NJD_FST_SHIFT);
	public const uint NJD_FST_UA = (0x08 << (int)NJD_FST_SHIFT);
	public const uint NJD_FST_DB = (0x10 << (int)NJD_FST_SHIFT);
	public const uint NJD_FST_FL = (0x20 << (int)NJD_FST_SHIFT);
	public const uint NJD_FST_ENV = (0x40 << (int)NJD_FST_SHIFT);
	public const uint NJD_FST_MASK = (0xFF << (int)NJD_FST_SHIFT);

	/** UserFlag Offset Mask **/
	public const uint NJD_UFO_SHIFT = 14;
	public const uint NJD_UFO_0 = (0 << (int)NJD_UFO_SHIFT);
	public const uint NJD_UFO_1 = (1 << (int)NJD_UFO_SHIFT);
	public const uint NJD_UFO_2 = (2 << (int)NJD_UFO_SHIFT);
	public const uint NJD_UFO_3 = (3 << (int)NJD_UFO_SHIFT);
	public const uint NJD_UFO_MASK = (0x3 << (int)NJD_UFO_SHIFT); /* 0 - 3 */
	
	/*------------------*/
	/*	Structure		*/
	/*------------------*/
	/*
	 * NJS_CNK_MODEL
	 */
	public unsafe struct NJS_CNK_MODEL
	{
		public Sint32            *vlist;   /* vertex list  */
		public Sint16            *plist;   /* polygon list */
		public NJS_POINT3        center;   /* model center */
		public Float                  r;   /* radius       */
	};


	/** Vertex Buffer    **/
	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct CNK_VERTEX_BUF_COLOR
	{
		private Uint32 _element0;
	}
	[InlineArray(2)]
	[StructLayout(LayoutKind.Sequential)]
	public struct CNK_VERTEX_BUF_INTENSITY
	{
		private Float _element0;
	}
	[StructLayout(LayoutKind.Explicit)]
	public struct NJS_CNK_VERTEX_BUF_COLOR_INTENSITY
	{
		[FieldOffset(0)] public CNK_VERTEX_BUF_COLOR argb;
		[FieldOffset(0)] public CNK_VERTEX_BUF_INTENSITY inten;
	}
	public struct NJS_CNK_VERTEX_BUF {
		public Sint32    clip;                         /* clip flag        00:04*/
		public Float    sx;                            /* Screen X         04:08*/
		public Float    sy;                            /* Screen Y         08:12*/
		public Float    ooz;                           /* One over Z       12:16*/
		public NJS_POINT3    p;                        /* 3D Point         16:28*/
		public Uint32    dmy1;                         /* dummy            28:32*/
		public Sint32    vtype;                        /* vetex type       32:36*/
		public NJS_VECTOR    v;                        /* Normal vector    36:48*/
		public NJS_CNK_VERTEX_BUF_COLOR_INTENSITY col; /* color/intensity  48:56*/
		public Sint32    NinjaFlag;                    /* Ninja Flag       56:60*/
		public Sint32    UserFlag;                     /* User Flag        60:64*/
	}

	public struct NJS_CNK_EASY_BUF
	{
		public Float    x;                /* Screen X                */
		public Float    y;                /* Screen Y                */
		public Float    ooz;              /* One over Z              */
		public Float    inten;            /* intensity               */
	}

	public struct NJS_CNK_SIMPLE_BUF
	{
		public Float    z;                /* 3D Z                    */
		public Float    x;                /* Screen X                */
		public Float    y;                /* Screen Y                */
		public Float    ooz;              /* One over Z              */
		public Float    inten;            /* Intensity               */
		public Float    spec;             /* Specular                */
		public Float    nx;               /* Normal X                */
		public Float    ny;               /* Normal Y                */
	}

	public struct NJS_CNK_EASYMULTI_BUF
	{
		public Float    z;                /* 3D Z                    */
		public Float    x;                /* Screen X                */
		public Float    y;                /* Screen Y                */
		public Float    ooz;              /* One over Z              */
		public Float    a;                /* Alpha                   */
		public Float    r;                /* Red                     */
		public Float    g;                /* Green                   */
		public Float    b;                /* Blue                    */
	}



	public unsafe struct NJS_DIRECT_HEAD
	{
		public Float		x,y,z;
		public Float		r;
		public void		*next;
		public Uint32		nOP,nTR;
		public Uint32		mode;					/* 0:normal 1:D8				*/
	}

	public struct NJS_DIRECT_GLOBAL
	{
		public Uint32		GP;
		public Uint32		mode;					/* 0:normal 1:environment map	*/
		public Float		sg,sb,sa,sr;
		public Float		dg,db,da,dr;
		public Uint32		TSPPARAM,TEXTUREADDR;
		public Uint32		GLOBALPARAM,ISPPARAM;
		public Uint32		num;
		public Uint32		texid;
	}

	public struct NJS_DIRECT_GLOBAL_D8
	{
		public Uint32		GP;
		public Uint32		mode;
		public Uint32		TSPPARAM,TEXTUREADDR;
		public Uint32		GLOBALPARAM,ISPPARAM;
		public Uint32		num;
		public Uint32		texid;
	}

	public struct NJS_DIRECT_VERTEX
	{
		public Float		px,py,pz;
		public Float		nz,nx,ny;
		public Uint32		uv;
		public Uint32		param;
	}

	public struct NJS_DIRECT_VERTEX_D8
	{
		public Float		px,py,pz,one;
		public Uint32		@base,off;
		public Uint32		param;
		public Uint32		uv;
	}

	public struct NJS_DIRECT_BUF
	{
		public Float		px,py,pz;
		public Float		nx,ny,nz;
		public Uint32		col;
		public Uint32		dmy;
	}

	public struct NJS_DIRECT_COMPILE_LIGHT
	{
		public Float	x,y,z;
		public Float	inten,ambient;
		public Float	r,g,b;
	}

	// API
	public static Float njAbs(Float n) => MathF.Abs(n);
	public static Angle njArcCos(Float n) => NJM_RAD_ANG(MathF.Acos(n));
	public static Angle njArcCosec(Float n) => NJM_RAD_ANG(MathF.Asin(1.0f / n));
	public static Angle njArcCot(Float n) => NJM_RAD_ANG(MathF.Atan(1.0f / n));
	public static Angle njArcSec(Float n) => NJM_RAD_ANG(MathF.Acos(1.0f / n));
	public static Angle njArcSin(Float n) => NJM_RAD_ANG(MathF.Asin(n));
	public static Angle njArcTan(Float n) => NJM_RAD_ANG(MathF.Atan(n));
	public static Angle njArcTan2(Float y, Float x) => NJM_RAD_ANG(MathF.Atan2(y, x));

	public static Float njCeil(Float n) => MathF.Ceiling(n);
	public static Float njCosech(Angle n) => 1.0f / MathF.Sinh((Float)NJM_ANG_RAD(n));
	public static Float njCosh(Angle n) => MathF.Cosh((Float)NJM_ANG_RAD(n));
	public static Float njCoth(Angle n) => 1.0f / MathF.Tanh((Float)NJM_ANG_RAD(n));
	public static Float njExp(Float x) => MathF.Exp(x);
	public static Float njFloor(Float n) => MathF.Floor(n);
	public static Float njHypot(Float x, Float y) => MathF.Sqrt(x * x + y * y);
	public static Float njLog(Float n) => MathF.Log(n);
	public static Float njLog10(Float n) => MathF.Log10(n);
	public static Float njLog2(Float n) => njLog(n) / njLog(2);
	public static Float njPow(Float n1, Float n2) => MathF.Pow(n1, n2);
	public static Float njSech(Angle n) => (Float)(1.0 / MathF.Cosh((Float)NJM_ANG_RAD(n)));
	public static Float njSinh(Angle n) => MathF.Sinh((Float)NJM_ANG_RAD(n));
	public static Float njTanh(Angle n) => MathF.Tanh((Float)NJM_ANG_RAD(n));
	private static Random _random = new Random();
	public static Float njRandom() => (Float)_random.NextDouble();
	public static void njRandomSeed(int n) => _random = new Random(n);

	public static unsafe Sint16 *NextChunk(Sint16 *chunk)
	{
		byte v5 = (byte)*chunk++;
		if (v5 == NJD_CE)
			return null;
		if (v5 >= NJD_TINYOFF)
		{
			if (v5 >= NJD_MATOFF)
				return chunk + *chunk + 1;
			else
				return chunk + 1;
		}
		return chunk;
	}

	public static unsafe Sint16 *FindChunk(Sint16 *chunk, byte type)
	{
		chunk = NextChunk(chunk);
		while (chunk != null)
			if ((byte)*chunk == type)
				return chunk;
			else
				chunk = NextChunk(chunk);
		return chunk;
	}

	public static unsafe Sint32 *NextChunk(Sint32 *chunk)
	{
		byte v5 = (byte)*chunk++;
		if (v5 == NJD_CE)
			return null;
		if (v5 >= NJD_TINYOFF)
		{
			if (v5 >= NJD_MATOFF)
				return chunk + *chunk + 1;
			else
				return chunk + 1;
		}
		return chunk;
	}

	public static unsafe Sint32 *FindChunk(Sint32 *chunk, byte type)
	{
		chunk = NextChunk(chunk);
		while (chunk != null)
			if ((byte)*chunk == type)
				return chunk;
			else
				chunk = NextChunk(chunk);
		return chunk;
	}

	/*
	* End Of File
	*/
}