using System;

namespace Leadtools.Internal
{
	// Token: 0x020002CC RID: 716
	internal static class LtSystemExports
	{
		// Token: 0x06000A32 RID: 2610 RVA: 0x0001AAB0 File Offset: 0x00019EB0
		public static int L_GetScreenDpiX()
		{
			return <Module>.L_GetScreenDpiX();
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0001AAC4 File Offset: 0x00019EC4
		public static int L_GetScreenDpiY()
		{
			return <Module>.L_GetScreenDpiY();
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0001AAD8 File Offset: 0x00019ED8
		public unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
		{
			return <Module>.L_MemoryCopy(dest, src, count);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0009E95C File Offset: 0x0009DD5C
		public unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
		{
			<Module>.L_MemoryMove(dest, src, count);
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0009FCCC File Offset: 0x0009F0CC
		public unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
		{
			return <Module>.L_MemoryCompare(dest, src, count);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0001AAF0 File Offset: 0x00019EF0
		public unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
		{
			return <Module>.L_MemoryCompareI(dest, src, count);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0002E520 File Offset: 0x0002D920
		public unsafe static void L_MemorySet(void* dest, int c, ulong count)
		{
			<Module>.L_MemorySet(dest, c, count);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0001AB08 File Offset: 0x00019F08
		public unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
		{
			return <Module>.L_MemoryChr(buf, c, count);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0001AB20 File Offset: 0x00019F20
		public unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
		{
			return <Module>.L_GlobalAlloc(num, size, line, fileName);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0001AB38 File Offset: 0x00019F38
		public unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
		{
			return <Module>.L_GlobalAllocInit(num, size, line, fileName);
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0001AB50 File Offset: 0x00019F50
		public unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
		{
			return <Module>.L_GlobalRealloc(ptr, size, line, fileName);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0001AB68 File Offset: 0x00019F68
		public unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
		{
			return <Module>.L_GlobalFree(ptr, line, fileName);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0001AB80 File Offset: 0x00019F80
		public unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
		{
			return <Module>.L_LocalAlloc(num, size, line, fileName);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0001AB98 File Offset: 0x00019F98
		public unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
		{
			return <Module>.L_LocalAllocInit(num, size, line, fileName);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0001ABB0 File Offset: 0x00019FB0
		public unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
		{
			return <Module>.L_LocalRealloc(ptr, size, line, fileName);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0001ABC8 File Offset: 0x00019FC8
		public unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
		{
			return <Module>.L_LocalReallocInit(ptr, size, line, fileName);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0001ABE0 File Offset: 0x00019FE0
		public unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
		{
			<Module>.L_LocalFree(ptr, line, fileName);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0001ABF8 File Offset: 0x00019FF8
		public unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
		{
			return <Module>.L_OsAllocHandle(type, size, line, fileName);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0001AC10 File Offset: 0x0001A010
		public unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
		{
			return <Module>.L_OsAllocHandleInit(flags, size, line, fileName);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0001AC28 File Offset: 0x0001A028
		public unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
		{
			return <Module>.L_OsReallocHandle(handle, size, flags, line, fileName);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0001AC40 File Offset: 0x0001A040
		public unsafe static void* L_OsLockHandle(void* handle)
		{
			return <Module>.L_OsLockHandle(handle);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0001AC54 File Offset: 0x0001A054
		public unsafe static int L_OsUnlockHandle(void* handle)
		{
			return <Module>.L_OsUnlockHandle(handle);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0001AC68 File Offset: 0x0001A068
		public unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
		{
			return <Module>.L_OsFreeHandle(handle, line, fileName);
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0001AC80 File Offset: 0x0001A080
		public static void L_ResourceLogStart(uint maxAllocSize)
		{
			<Module>.L_ResourceLogStart(maxAllocSize);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0001AC94 File Offset: 0x0001A094
		public unsafe static void L_ResourceLogStop(char* logFileName)
		{
			<Module>.L_ResourceLogStop(logFileName);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0001ACA8 File Offset: 0x0001A0A8
		public unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
		{
			<Module>.L_ResourceLog(type, size, width, height, bitsPerPixel, line, fileName);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0001ACC4 File Offset: 0x0001A0C4
		public unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
		{
			<Module>.L_ResourceAdd(type, handle, line, fileName);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0001ACDC File Offset: 0x0001A0DC
		public unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
		{
			<Module>.L_ResourceRemove(type, handle, line, fileName);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0001ACF4 File Offset: 0x0001A0F4
		public static void L_ResourceLeakDetect(int enable)
		{
			<Module>.L_ResourceLeakDetect(enable);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0001AD08 File Offset: 0x0001A108
		public unsafe static void L_ResourceLeakReport(char* fileName)
		{
			<Module>.L_ResourceLeakReport(fileName);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0001AD1C File Offset: 0x0001A11C
		public unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
		{
			return <Module>.L_Setlocale(category, locale);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0001AD30 File Offset: 0x0001A130
		public unsafe static void* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, void* pdm, int line, char* fileName)
		{
			return <Module>.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (_devicemodeA*)pdm, line, fileName);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0001AD4C File Offset: 0x0001A14C
		public unsafe static void* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, void* pdm, int line, char* fileName)
		{
			return <Module>.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (_devicemodeW*)pdm, line, fileName);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0001AD68 File Offset: 0x0001A168
		public unsafe static void* L_WinCreateCompatibleDC(void* hdc, int line, char* fileName)
		{
			return <Module>.L_WinCreateCompatibleDC((HDC__*)hdc, line, fileName);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0001AD80 File Offset: 0x0001A180
		public unsafe static int L_WinDeleteDC(void* hdc, int line, char* fileName)
		{
			return <Module>.L_WinDeleteDC((HDC__*)hdc, line, fileName);
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0001AD98 File Offset: 0x0001A198
		public unsafe static void* L_WinGetDC(void* hWnd, int line, char* fileName)
		{
			return <Module>.L_WinGetDC((HWND__*)hWnd, line, fileName);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0001ADB0 File Offset: 0x0001A1B0
		public unsafe static void* L_WinGetDCEx(void* hWnd, void* hrgnClip, uint flags, int line, char* fileName)
		{
			return <Module>.L_WinGetDCEx((HWND__*)hWnd, (HRGN__*)hrgnClip, flags, line, fileName);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0001ADC8 File Offset: 0x0001A1C8
		public unsafe static void* L_WinGetWindowDC(void* hWnd, int line, char* fileName)
		{
			return <Module>.L_WinGetWindowDC((HWND__*)hWnd, line, fileName);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0001ADE0 File Offset: 0x0001A1E0
		public unsafe static int L_WinReleaseDC(void* hWnd, void* hDC, int line, char* fileName)
		{
			return <Module>.L_WinReleaseDC((HWND__*)hWnd, (HDC__*)hDC, line, fileName);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0001ADF8 File Offset: 0x0001A1F8
		public unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
		{
			return <Module>.L_WinDeleteObject(ho, line, fileName);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0001AE10 File Offset: 0x0001A210
		public unsafe static void* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
		{
			return <Module>.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0001AE2C File Offset: 0x0001A22C
		public unsafe static void* L_WinCreateBitmapIndirect(void* pbm, int line, char* fileName)
		{
			return <Module>.L_WinCreateBitmapIndirect((tagBITMAP*)pbm, line, fileName);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0001AE44 File Offset: 0x0001A244
		public unsafe static void* L_WinCreateCompatibleBitmap(void* hdc, int cx, int cy, int line, char* fileName)
		{
			return <Module>.L_WinCreateCompatibleBitmap((HDC__*)hdc, cx, cy, line, fileName);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0001AE5C File Offset: 0x0001A25C
		public unsafe static void* L_WinCreateDIBitmap(void* hdc, void* pbmih, uint flInit, void* pjBits, void* pbmi, uint iUsage, int line, char* fileName)
		{
			return <Module>.L_WinCreateDIBitmap((HDC__*)hdc, (tagBITMAPINFOHEADER*)pbmih, flInit, pjBits, (tagBITMAPINFO*)pbmi, iUsage, line, fileName);
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0001AE7C File Offset: 0x0001A27C
		public unsafe static void* L_WinCreateDIBSection(void* hdc, void* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
		{
			return <Module>.L_WinCreateDIBSection((HDC__*)hdc, (tagBITMAPINFO*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0001AE9C File Offset: 0x0001A29C
		public unsafe static void* L_WinLoadBitmapA(void* hInstance, sbyte* lpBitmapName, int line, char* fileName)
		{
			return <Module>.L_WinLoadBitmapA((HINSTANCE__*)hInstance, lpBitmapName, line, fileName);
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0001AEB4 File Offset: 0x0001A2B4
		public unsafe static void* L_WinLoadBitmapW(void* hInstance, char* lpBitmapName, int line, char* fileName)
		{
			return <Module>.L_WinLoadBitmapW((HINSTANCE__*)hInstance, lpBitmapName, line, fileName);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0001AECC File Offset: 0x0001A2CC
		public unsafe static void* L_WinLoadImageA(void* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
		{
			return <Module>.L_WinLoadImageA((HINSTANCE__*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0001AEEC File Offset: 0x0001A2EC
		public unsafe static void* L_WinLoadImageW(void* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
		{
			return <Module>.L_WinLoadImageW((HINSTANCE__*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0001AF0C File Offset: 0x0001A30C
		public unsafe static void* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
		{
			return <Module>.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0001AF24 File Offset: 0x0001A324
		public unsafe static void* L_WinCreatePenIndirect(void* plpen, int line, char* fileName)
		{
			return <Module>.L_WinCreatePenIndirect((tagLOGPEN*)plpen, line, fileName);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0001AF3C File Offset: 0x0001A33C
		public unsafe static void* L_WinExtCreatePen(uint iPenStyle, uint cWidth, void* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
		{
			return <Module>.L_WinExtCreatePen(iPenStyle, cWidth, (tagLOGBRUSH*)plbrush, cStyle, pstyle, line, fileName);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0001AF58 File Offset: 0x0001A358
		public unsafe static void* L_WinCreateBrushIndirect(void* plbrush, int line, char* fileName)
		{
			return <Module>.L_WinCreateBrushIndirect((tagLOGBRUSH*)plbrush, line, fileName);
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0001AF70 File Offset: 0x0001A370
		public unsafe static void* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
		{
			return <Module>.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0001AF88 File Offset: 0x0001A388
		public unsafe static void* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
		{
			return <Module>.L_WinCreateHatchBrush(iHatch, color, line, fileName);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0001AFA0 File Offset: 0x0001A3A0
		public unsafe static void* L_WinCreatePatternBrush(void* hbm, int line, char* fileName)
		{
			return <Module>.L_WinCreatePatternBrush((HBITMAP__*)hbm, line, fileName);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0001AFB8 File Offset: 0x0001A3B8
		public unsafe static void* L_WinCreateSolidBrush(uint color, int line, char* fileName)
		{
			return <Module>.L_WinCreateSolidBrush(color, line, fileName);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0001AFD0 File Offset: 0x0001A3D0
		public unsafe static void* L_WinCreatePalette(void* plpal, int line, char* fileName)
		{
			return <Module>.L_WinCreatePalette((tagLOGPALETTE*)plpal, line, fileName);
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0001AFE8 File Offset: 0x0001A3E8
		public unsafe static void* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
		{
			return <Module>.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0001B018 File Offset: 0x0001A418
		public unsafe static void* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
		{
			return <Module>.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0001B048 File Offset: 0x0001A448
		public unsafe static void* L_WinCreateFontIndirectA(void* lplf, int line, char* fileName)
		{
			return <Module>.L_WinCreateFontIndirectA((tagLOGFONTA*)lplf, line, fileName);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0001B060 File Offset: 0x0001A460
		public unsafe static void* L_WinCreateFontIndirectW(void* lplf, int line, char* fileName)
		{
			return <Module>.L_WinCreateFontIndirectW((tagLOGFONTW*)lplf, line, fileName);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0001B078 File Offset: 0x0001A478
		public unsafe static void* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
		{
			return <Module>.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0001B094 File Offset: 0x0001A494
		public unsafe static void* L_WinCreateEllipticRgnIndirect(void* lprect, int line, char* fileName)
		{
			return <Module>.L_WinCreateEllipticRgnIndirect((tagRECT*)lprect, line, fileName);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0001B0AC File Offset: 0x0001A4AC
		public unsafe static void* L_WinCreatePolygonRgn(void* pptl, int cPoint, int iMode, int line, char* fileName)
		{
			return <Module>.L_WinCreatePolygonRgn((tagPOINT*)pptl, cPoint, iMode, line, fileName);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0001B0C4 File Offset: 0x0001A4C4
		public unsafe static void* L_WinCreatePolyPolygonRgn(void* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
		{
			return <Module>.L_WinCreatePolyPolygonRgn((tagPOINT*)pptl, pc, cPoly, iMode, line, fileName);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0001B0E0 File Offset: 0x0001A4E0
		public unsafe static void* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
		{
			return <Module>.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0001B0FC File Offset: 0x0001A4FC
		public unsafe static void* L_WinCreateRectRgnIndirect(void* lprect, int line, char* fileName)
		{
			return <Module>.L_WinCreateRectRgnIndirect((tagRECT*)lprect, line, fileName);
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0001B114 File Offset: 0x0001A514
		public unsafe static void* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
		{
			return <Module>.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0001B134 File Offset: 0x0001A534
		public unsafe static void* L_WinExtCreateRegion(void* lpx, uint nCount, void* lpData, int line, char* fileName)
		{
			return <Module>.L_WinExtCreateRegion((tagXFORM*)lpx, nCount, (_RGNDATA*)lpData, line, fileName);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0001B14C File Offset: 0x0001A54C
		public unsafe static void* L_WinPathToRegion(void* hdc, int line, char* fileName)
		{
			return <Module>.L_WinPathToRegion((HDC__*)hdc, line, fileName);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0001B164 File Offset: 0x0001A564
		public unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
		{
			return <Module>.L_WinCloseHandle(hObject, line, fileName);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0001B17C File Offset: 0x0001A57C
		public unsafe static void* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, void* hWndParent, void* hMenu, void* hInstance, void* lpParam, int line, char* fileName)
		{
			return <Module>.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (HWND__*)hWndParent, (HMENU__*)hMenu, (HINSTANCE__*)hInstance, lpParam, line, fileName);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0001B1A8 File Offset: 0x0001A5A8
		public unsafe static void* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, void* hWndParent, void* hMenu, void* hInstance, void* lpParam, int line, char* fileName)
		{
			return <Module>.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (HWND__*)hWndParent, (HMENU__*)hMenu, (HINSTANCE__*)hInstance, lpParam, line, fileName);
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0001B1D4 File Offset: 0x0001A5D4
		public unsafe static int L_WinDestroyWindow(void* hWnd, int line, char* fileName)
		{
			return <Module>.L_WinDestroyWindow((HWND__*)hWnd, line, fileName);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0001B1EC File Offset: 0x0001A5EC
		public unsafe static void* L_WinCreateDialogIndirectParamA(void* hInstance, void* lpTemplate, void* hWndParent, void* lpDialogFunc, long dwInitParam, int line, char* fileName)
		{
			return <Module>.L_WinCreateDialogIndirectParamA((HINSTANCE__*)hInstance, (DLGTEMPLATE*)lpTemplate, (HWND__*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0001B208 File Offset: 0x0001A608
		public unsafe static void* L_WinCreateDialogIndirectParamW(void* hInstance, void* lpTemplate, void* hWndParent, void* lpDialogFunc, long dwInitParam, int line, char* fileName)
		{
			return <Module>.L_WinCreateDialogIndirectParamW((HINSTANCE__*)hInstance, (DLGTEMPLATE*)lpTemplate, (HWND__*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0001B224 File Offset: 0x0001A624
		public unsafe static void* L_WinCreateDialogParamA(void* hInstance, sbyte* lpTemplateName, void* hWndParent, void* lpDialogFunc, long dwInitParam, int line, char* fileName)
		{
			return <Module>.L_WinCreateDialogParamA((HINSTANCE__*)hInstance, lpTemplateName, (HWND__*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0001B240 File Offset: 0x0001A640
		public unsafe static void* L_WinCreateDialogParamW(void* hInstance, char* lpTemplateName, void* hWndParent, void* lpDialogFunc, long dwInitParam, int line, char* fileName)
		{
			return <Module>.L_WinCreateDialogParamW((HINSTANCE__*)hInstance, lpTemplateName, (HWND__*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0001B25C File Offset: 0x0001A65C
		public unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, void* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
		{
			return <Module>.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (_SECURITY_ATTRIBUTES*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0001B27C File Offset: 0x0001A67C
		public unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, void* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
		{
			return <Module>.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (_SECURITY_ATTRIBUTES*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0001B29C File Offset: 0x0001A69C
		public unsafe static void* L_WinCreateFileMappingA(void* hFile, void* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
		{
			return <Module>.L_WinCreateFileMappingA(hFile, (_SECURITY_ATTRIBUTES*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0001B2BC File Offset: 0x0001A6BC
		public unsafe static void* L_WinCreateFileMappingW(void* hFile, void* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
		{
			return <Module>.L_WinCreateFileMappingW(hFile, (_SECURITY_ATTRIBUTES*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0001B2DC File Offset: 0x0001A6DC
		public unsafe static void* L_WinCloseEnhMetaFile(void* hdc, int line, char* fileName)
		{
			return <Module>.L_WinCloseEnhMetaFile((HDC__*)hdc, line, fileName);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0001B2F4 File Offset: 0x0001A6F4
		public unsafe static void* L_WinCopyEnhMetaFileA(void* hEnh, sbyte* lpFileName, int line, char* fileName)
		{
			return <Module>.L_WinCopyEnhMetaFileA((HENHMETAFILE__*)hEnh, lpFileName, line, fileName);
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0001B30C File Offset: 0x0001A70C
		public unsafe static void* L_WinCopyEnhMetaFileW(void* hEnh, char* lpFileName, int line, char* fileName)
		{
			return <Module>.L_WinCopyEnhMetaFileW((HENHMETAFILE__*)hEnh, lpFileName, line, fileName);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0001B324 File Offset: 0x0001A724
		public unsafe static void* L_WinCreateEnhMetaFileA(void* hdc, sbyte* lpFilename, void* lprc, sbyte* lpDesc, int line, char* fileName)
		{
			return <Module>.L_WinCreateEnhMetaFileA((HDC__*)hdc, lpFilename, (tagRECT*)lprc, lpDesc, line, fileName);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0001B340 File Offset: 0x0001A740
		public unsafe static void* L_WinCreateEnhMetaFileW(void* hdc, char* lpFilename, void* lprc, char* lpDesc, int line, char* fileName)
		{
			return <Module>.L_WinCreateEnhMetaFileW((HDC__*)hdc, lpFilename, (tagRECT*)lprc, lpDesc, line, fileName);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0001B35C File Offset: 0x0001A75C
		public unsafe static int L_WinDeleteEnhMetaFile(void* hmf, int line, char* fileName)
		{
			return <Module>.L_WinDeleteEnhMetaFile((HENHMETAFILE__*)hmf, line, fileName);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0001B374 File Offset: 0x0001A774
		public unsafe static void* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
		{
			return <Module>.L_WinGetEnhMetaFileA(lpName, line, fileName);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0001B38C File Offset: 0x0001A78C
		public unsafe static void* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
		{
			return <Module>.L_WinGetEnhMetaFileW(lpName, line, fileName);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0001B3A4 File Offset: 0x0001A7A4
		public unsafe static void* L_WinCloseMetaFile(void* hdc, int line, char* fileName)
		{
			return <Module>.L_WinCloseMetaFile((HDC__*)hdc, line, fileName);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0001B3BC File Offset: 0x0001A7BC
		public unsafe static void* L_WinCopyMetaFileA(void* hmf, sbyte* pszFile, int line, char* fileName)
		{
			return <Module>.L_WinCopyMetaFileA((HMETAFILE__*)hmf, pszFile, line, fileName);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0001B3D4 File Offset: 0x0001A7D4
		public unsafe static void* L_WinCopyMetaFileW(void* hmf, char* pszFile, int line, char* fileName)
		{
			return <Module>.L_WinCopyMetaFileW((HMETAFILE__*)hmf, pszFile, line, fileName);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0001B3EC File Offset: 0x0001A7EC
		public unsafe static void* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
		{
			return <Module>.L_WinCreateMetaFileA(pszFile, line, fileName);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0001B404 File Offset: 0x0001A804
		public unsafe static void* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
		{
			return <Module>.L_WinCreateMetaFileW(pszFile, line, fileName);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0001B41C File Offset: 0x0001A81C
		public unsafe static int L_WinDeleteMetaFile(void* hmf, int line, char* fileName)
		{
			return <Module>.L_WinDeleteMetaFile((HMETAFILE__*)hmf, line, fileName);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0001B434 File Offset: 0x0001A834
		public unsafe static void* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
		{
			return <Module>.L_WinGetMetaFileA(lpName, line, fileName);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0001B44C File Offset: 0x0001A84C
		public unsafe static void* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
		{
			return <Module>.L_WinGetMetaFileW(lpName, line, fileName);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0001B464 File Offset: 0x0001A864
		public unsafe static void* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
		{
			return <Module>.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0001B47C File Offset: 0x0001A87C
		public unsafe static void* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
		{
			return <Module>.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0001B494 File Offset: 0x0001A894
		public unsafe static void* L_WinCreateThread(void* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
		{
			return <Module>.L_WinCreateThread((_SECURITY_ATTRIBUTES*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0001B4B4 File Offset: 0x0001A8B4
		public unsafe static void* L_WinCreateEventA(void* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
		{
			return <Module>.L_WinCreateEventA((_SECURITY_ATTRIBUTES*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0001B4D0 File Offset: 0x0001A8D0
		public unsafe static void* L_WinCreateEventW(void* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
		{
			return <Module>.L_WinCreateEventW((_SECURITY_ATTRIBUTES*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0001B4EC File Offset: 0x0001A8EC
		public unsafe static void* L_WinCreateMutexA(void* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
		{
			return <Module>.L_WinCreateMutexA((_SECURITY_ATTRIBUTES*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0001B504 File Offset: 0x0001A904
		public unsafe static void* L_WinCreateMutexW(void* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
		{
			return <Module>.L_WinCreateMutexW((_SECURITY_ATTRIBUTES*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0001B51C File Offset: 0x0001A91C
		public unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
		{
			return <Module>.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0001B53C File Offset: 0x0001A93C
		public unsafe static int L_LeadThreadCreateAndRun(void* pData)
		{
			return <Module>.L_LeadThreadCreateAndRun((_LEAD_THREAD_DATA*)pData);
		}
	}
}
