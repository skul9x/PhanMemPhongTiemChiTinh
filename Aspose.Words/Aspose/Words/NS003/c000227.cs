using System;
using System.IO;
using Aspose.Words.NS012;

namespace Aspose.Words.NS003
{
	// Token: 0x020000B4 RID: 180
	internal class c000227
	{
		// Token: 0x0600084F RID: 2127 RVA: 0x0001CCB0 File Offset: 0x0001AEB0
		private c000227()
		{
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0001CCB8 File Offset: 0x0001AEB8
		internal static void m00001a(BinaryReader p0, int p1, int p2, Document p3)
		{
			c0001d1 p4 = p3.p000619;
			p0.BaseStream.Seek((long)p1, SeekOrigin.Begin);
			int num = (int)p0.ReadUInt16();
			p4.f0009ca = ((num & 1) != 0);
			p4.f0009fa = ((num & 2) != 0);
			p4.f0009fb = ((num & 4) != 0);
			p3.FootnoteOptions.Location = (FootnoteLocation)((num & 96) >> 5);
			num = (int)p0.ReadUInt16();
			p3.FootnoteOptions.RestartRule = (FootnoteNumberingRule)(num & 3);
			p3.FootnoteOptions.StartNumber = (num & 65532) >> 2;
			num = (int)p0.ReadUInt16();
			p4.f0009f9 = ((num & 1024) != 0);
			p4.f0009c4 = ((num & 2048) == 0);
			p4.f0009c1 = ((num & 4096) != 0);
			p4.f0009af = ((num & 16384) != 0);
			p4.f0009b8 = ((num & 32768) != 0);
			num = (int)p0.ReadUInt16();
			p4.f0009f5 = ((num & 4) != 0);
			p4.f0009f6 = ((num & 8) != 0);
			if ((num & 16) != 0)
			{
				p4.f0009be.p000152 = ProtectionType.AllowOnlyComments;
			}
			p4.f0009a6 = ((num & 32) != 0);
			if ((num & 512) != 0)
			{
				p4.f0009be.p000152 = ProtectionType.AllowOnlyFormFields;
			}
			p4.f0009be.p000154 = ((num & 1024) != 0);
			p4.p00013b = ((num & 2048) != 0);
			p4.f0009f7 = ((num & 4096) != 0);
			if ((num & 16384) != 0)
			{
				p4.f0009be.p000152 = ProtectionType.AllowOnlyRevisions;
			}
			p4.f0009a2 = ((num & 32768) != 0);
			num = (int)p0.ReadUInt16();
			p4.f0009c0 = (int)p0.ReadUInt16();
			p0.ReadUInt16();
			p4.f0009c3 = (int)p0.ReadUInt16();
			p4.f0009c2 = (int)p0.ReadUInt16();
			p0.ReadUInt16();
			p0.ReadUInt32();
			p0.ReadUInt32();
			p0.ReadUInt32();
			p0.ReadInt16();
			p0.ReadInt32();
			p0.ReadInt32();
			p0.ReadInt32();
			p0.ReadInt16();
			p0.ReadInt32();
			num = (int)p0.ReadUInt16();
			p3.EndnoteOptions.RestartRule = (FootnoteNumberingRule)(num & 3);
			p3.EndnoteOptions.StartNumber = (num & 65532) >> 2;
			num = (int)p0.ReadUInt16();
			p3.EndnoteOptions.Location = (FootnoteLocation)(num & 3);
			p4.f0009a1 = ((num & 1024) != 0);
			p4.f0009a5 = ((num & 2048) != 0);
			p4.f0009d5 = ((num & 4096) == 0);
			p0.ReadInt32();
			p0.ReadInt32();
			p0.ReadInt32();
			p0.ReadInt16();
			p0.ReadInt32();
			p0.ReadInt32();
			p4.f0009be.p000156 = p0.ReadInt32();
			num = (int)p0.ReadUInt16();
			p3.ViewOptions.ViewType = (ViewType)(num & 7);
			p3.ViewOptions.ZoomPercent = (num & 4088) >> 3;
			p3.ViewOptions.ZoomType = (ZoomType)((num & 12288) >> 12);
			p4.f0009aa = ((num & 32768) != 0);
			c000227.m000738(p4, p2);
			CompatibilityOptions f0009f = p4.f0009f2;
			if (p2 >= 500)
			{
				num = p0.ReadInt32();
				c000227.m000736(num, f0009f);
				p4.f0009b6 = (enum0001d0)p0.ReadUInt16();
				num = (int)p0.ReadUInt16();
				p4.f0009d6 = ((num & 1) != 0);
				p4.f0009d7 = (enum00007c)((num & 6) >> 1);
				p4.f0009d9 = ((num & 24) != 0);
				p4.f0009d8 = ((num & 32) != 0);
				int length = (int)p0.ReadInt16();
				int length2 = (int)p0.ReadInt16();
				char[] value = c00002c.m00005d(p0, true, 101);
				char[] value2 = c00002c.m00005d(p0, true, 51);
				p4.f0009da = new string(value, 0, length);
				p4.f0009db = new string(value2, 0, length2);
				p4.f0009d3 = (int)p0.ReadInt16();
				p4.f0009d4 = (int)p0.ReadInt16();
				p4.f0009ce = (int)p0.ReadInt16();
				p4.f0009cf = (int)p0.ReadInt16();
				num = (int)p0.ReadUInt16();
				p4.f0009d1 = (num & 127);
				p4.f0009fc = ((num & 128) != 0);
				p4.f0009d0 = (num & 32512) >> 8;
				p4.f0009d2 = ((num & 32768) != 0);
				num = (int)p0.ReadUInt16();
				p4.f0009f4 = (num & 30) >> 1;
				if ((num & 32) != 0)
				{
					p4.f0009ad = (((num & 64) != 0) ? enum0001d3.f000a08 : enum0001d3.f000a09);
				}
				else
				{
					p4.f0009ad = enum0001d3.f0000e3;
				}
				p4.f0009a4 = ((num & 128) != 0);
				p4.f0009fd = ((num & 256) != 0);
				p4.f0009f8 = ((num & 512) != 0);
				p4.f0009a7 = ((num & 2048) != 0);
				p4.f0009a8 = ((num & 4096) == 0);
				p4.f0009a9 = ((num & 8192) == 0);
				num = (int)p0.ReadUInt16();
				p4.f0009fe = ((num & 1) != 0);
				p4.f0009ff = ((num & 2) != 0);
				p0.ReadBytes(12);
				p0.ReadInt32();
				p0.ReadInt32();
				num = p0.ReadInt32();
				num = p0.ReadInt32();
				p0.ReadBytes(30);
				p0.ReadUInt32();
				p0.ReadUInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadUInt32();
				p3.FootnoteOptions.NumberStyle = (NumberStyle)p0.ReadInt16();
				p3.EndnoteOptions.NumberStyle = (NumberStyle)p0.ReadInt16();
				p0.ReadUInt16();
				p0.ReadUInt16();
			}
			if (p2 >= 544)
			{
				p0.ReadUInt16();
				p4.f0009c8 = (int)p0.ReadUInt16();
				num = p0.ReadInt32();
				p4.f0009c5 = ((num & 2) != 0);
				bool flag = (num & 268435456) != 0;
				if (flag)
				{
					p4.f0009e0 = ((num & 512) == 0);
					p4.f0009de = ((num & 1024) != 0);
					p4.f0009df = ((num & 2048) != 0);
					p4.f0009e5 = (enum0001ba)((num & 61440) >> 12);
					p4.f0009e2 = ((num & 65536) == 0);
					p4.f0009e3 = ((num & 131072) == 0);
					p4.f0009e4 = (num & 268173312) >> 18;
				}
				num = p0.ReadInt32();
				c000227.m000736(num, f0009f);
				num = p0.ReadInt32();
				f0009f.p0002d1 = ((num & 1) != 0);
				f0009f.p0002d2 = ((num & 2) != 0);
				f0009f.DoNotUseHTMLParagraphAutoSpacing = ((num & 4) != 0);
				f0009f.AdjustLineHeightInTable = ((num & 8) == 0);
				f0009f.ForgetLastTabAlignment = ((num & 16) != 0);
				f0009f.p0002d3 = ((num & 32) != 0);
				f0009f.AlignTablesRowByRow = ((num & 64) != 0);
				f0009f.LayoutRawTableWidth = ((num & 128) != 0);
				f0009f.LayoutTableRowsApart = ((num & 256) != 0);
				f0009f.p0002d4 = ((num & 512) != 0);
				if (p2 >= 594)
				{
					f0009f.DoNotBreakWrappedTables = ((num & 1024) != 0);
					f0009f.DoNotSnapToGridInCell = ((num & 2048) != 0);
					f0009f.SelectFldWithFirstOrLastChar = ((num & 4096) != 0);
					f0009f.ApplyBreakingRules = ((num & 8192) != 0);
					f0009f.DoNotWrapTextWithPunct = ((num & 16384) != 0);
					f0009f.DoNotUseEastAsianBreakRules = ((num & 32768) != 0);
				}
				if (p2 >= 616)
				{
					f0009f.p0002d5 = ((num & 65536) != 0);
					f0009f.GrowAutofit = ((num & 131072) != 0);
				}
				if (p2 >= 674)
				{
					f0009f.UseNormalStyleForList = ((num & 262144) != 0);
					f0009f.DoNotUseIndentAsNumberingTabStop = ((num & 524288) != 0);
					f0009f.UseAltKinsokuLineBreakRules = ((num & 1048576) != 0);
					f0009f.AllowSpaceOfSameStyleInTable = ((num & 2097152) != 0);
					f0009f.DoNotSuppressIndentation = ((num & 4194304) != 0);
					f0009f.DoNotAutofitConstrainedTables = ((num & 8388608) != 0);
					f0009f.AutofitToFirstFixedWidthCell = ((num & 16777216) != 0);
					f0009f.UnderlineTabInNumList = ((num & 33554432) != 0);
					f0009f.DisplayHangulFixedWidth = ((num & 67108864) != 0);
					f0009f.SplitPgBreakAndParaMark = ((num & 134217728) != 0);
					f0009f.DoNotVertAlignCellWithSp = ((num & 268435456) != 0);
					f0009f.DoNotBreakConstrainedForcedTable = ((num & 536870912) != 0);
					f0009f.DoNotVertAlignInTxbx = ((num & 1073741824) != 0);
					f0009f.UseAnsiKerningPairs = (((long)num & (long)((ulong)int.MinValue)) != 0L);
				}
				num = p0.ReadInt32();
				if (p2 >= 674)
				{
					f0009f.CachedColBalance = ((num & 1) != 0);
				}
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				num = p0.ReadInt32();
				p3.ViewOptions.DoNotDisplayPageBoundaries = ((num & 131072) != 0);
				p4.f00099e = ((num & 8388608) != 0);
				bool flag2 = (num & 134217728) != 0;
				if (flag2)
				{
					p4.f0009e6 = ((num & 268435456) != 0);
					p4.f0009e7 = ((num & 536870912) != 0);
					p4.f0009ea = ((num & 1073741824) == 0);
					p4.f0009ed = (((long)num & (long)((ulong)int.MinValue)) != 0L);
				}
			}
			if (p2 >= 594)
			{
				p0.ReadInt32();
				num = (int)p0.ReadUInt16();
				p4.f0009a3 = ((num & 1) != 0);
				p4.f0009ee = ((num & 8) == 0);
				p4.f0009ef = ((num & 16) != 0);
				p4.f0009cc = ((num & 64) != 0);
				p4.f0009cb = ((num & 128) != 0);
				p4.f0009b4 = ((num & 2048) != 0);
				p4.f0009b9 = ((num & 4096) != 0);
				p4.f0009ba = ((num & 8192) != 0);
				p4.f0009bb = ((num & 16384) != 0);
				p4.f0009bc = ((num & 32768) != 0);
				p4.f0009c9 = (int)p0.ReadUInt16();
				p0.ReadUInt16();
				p4.f0009b2 = (int)p0.ReadUInt16();
				p4.f0009cd = (int)p0.ReadUInt16();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p0.ReadInt32();
				p4.f0009f0 = p0.ReadInt32();
			}
			if (p2 >= 616)
			{
				num = p0.ReadInt32();
				if ((num & 1) != 0)
				{
					p4.f0009be.p000152 = ProtectionType.ReadOnly;
				}
				bool flag3 = (num & 2) != 0;
				p4.f0009be.p000155 = ((num & 4) != 0);
				p4.f0009eb = ((num & 8) != 0);
				p4.f0009ec = ((num & 16) != 0);
				bool flag4 = (num & 32) != 0;
				p4.f0009be.p000153 = (flag3 && flag4);
				p4.f0009e8 = ((num & 128) != 0);
				p4.f0009e9 = ((num & 256) != 0);
				p4.f0009b1 = ((num & 2048) != 0);
				p4.f0009b0 = ((num & 4096) != 0);
				num = (int)p0.ReadUInt16();
				p4.f0009c6 = ((num & 1) != 0);
				p4.f0009bd = ((num & 2) != 0);
				p4.f0009c7 = ((num & 4) != 0);
				p4.f0009be.p000151 = ((num & 8) != 0);
				p3.ViewOptions.DisplayBackgroundShape = ((num & 128) != 0);
				p0.ReadUInt16();
				p0.ReadUInt16();
				p0.ReadInt32();
				p0.ReadUInt16();
				p0.ReadUInt16();
				p0.ReadInt32();
			}
			long position = p0.BaseStream.Position;
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0001D8F8 File Offset: 0x0001BAF8
		private static void m000736(int p0, CompatibilityOptions p1)
		{
			p1.NoTabHangInd = ((p0 & 1) != 0);
			p1.NoSpaceRaiseLower = ((p0 & 2) != 0);
			p1.SuppressSpBfAfterPgBrk = ((p0 & 4) != 0);
			p1.WrapTrailSpaces = ((p0 & 8) != 0);
			p1.PrintColBlack = ((p0 & 16) != 0);
			p1.NoColumnBalance = ((p0 & 32) != 0);
			p1.ConvMailMergeEsc = ((p0 & 64) != 0);
			p1.SuppressTopSpacing = ((p0 & 128) != 0);
			p1.UseSingleBorderforContiguousCells = ((p0 & 256) != 0);
			p1.TransparentMetafiles = ((p0 & 512) != 0);
			p1.ShowBreaksInFrames = ((p0 & 1024) != 0);
			p1.SwapBordersFacingPgs = ((p0 & 2048) != 0);
			p1.DoNotLeaveBackslashAlone = ((p0 & 4096) == 0);
			p1.DoNotExpandShiftReturn = ((p0 & 8192) == 0);
			p1.UlTrailSpace = ((p0 & 16384) == 0);
			p1.BalanceSingleByteDoubleByteWidth = ((p0 & 32768) == 0);
			p1.SuppressSpacingAtTopOfPage = ((p0 & 65536) != 0);
			p1.SpacingInWholePoints = ((p0 & 131072) != 0);
			p1.BrintBodyTextBeforeHeader = ((p0 & 262144) != 0);
			p1.NoLeading = ((p0 & 524288) != 0);
			p1.SpaceForUL = ((p0 & 1048576) == 0);
			p1.MWSmallCaps = ((p0 & 2097152) != 0);
			p1.SuppressTopSpacingWP = ((p0 & 4194304) != 0);
			p1.p0002cf = ((p0 & 8388608) != 0);
			p1.SubFontBySize = ((p0 & 16777216) != 0);
			p1.p0002d0 = ((p0 & 33554432) != 0);
			p1.DoNotSuppressParagraphBorders = ((p0 & 67108864) != 0);
			p1.NoExtraLineSpacing = ((p0 & 134217728) != 0);
			p1.SuppressBottomSpacing = ((p0 & 268435456) != 0);
			p1.WPSpaceWidth = ((p0 & 536870912) != 0);
			p1.WPJustification = ((p0 & 1073741824) != 0);
			p1.UsePrinterMetrics = (((long)p0 & (long)((ulong)int.MinValue)) != 0L);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0001DB40 File Offset: 0x0001BD40
		internal static int m000006(Document p0, BinaryWriter p1)
		{
			c0001d1 p2 = p0.p000619;
			int num = (int)p1.BaseStream.Position;
			int num2 = 0;
			num2 |= (p2.f0009ca ? 1 : 0);
			num2 |= (p2.f0009fa ? 2 : 0);
			num2 |= (p2.f0009fb ? 4 : 0);
			num2 |= (int)((int)p0.FootnoteOptions.Location << 5);
			p1.Write((ushort)num2);
			num2 = 0;
			num2 |= (int)p0.FootnoteOptions.RestartRule;
			num2 |= p0.FootnoteOptions.StartNumber << 2;
			p1.Write((ushort)num2);
			num2 = 0;
			num2 |= 241;
			num2 |= (p2.f0009f9 ? 1024 : 0);
			num2 |= ((!p2.f0009c4) ? 2048 : 0);
			num2 |= (p2.f0009c1 ? 4096 : 0);
			num2 |= (p2.f0009af ? 16384 : 0);
			num2 |= (p2.f0009b8 ? 32768 : 0);
			p1.Write((ushort)num2);
			num2 = 0;
			num2 |= 128;
			num2 |= (p2.f0009f5 ? 4 : 0);
			num2 |= (p2.f0009f6 ? 8 : 0);
			bool flag = p2.f0009be.p000152 == ProtectionType.AllowOnlyComments || p2.f0009be.p000152 == ProtectionType.ReadOnly;
			num2 |= (flag ? 16 : 0);
			num2 |= (p2.f0009a6 ? 32 : 0);
			num2 |= ((p2.f0009be.p000152 == ProtectionType.AllowOnlyFormFields) ? 512 : 0);
			num2 |= (p2.f0009be.p000154 ? 1024 : 0);
			num2 |= (p2.p00013b ? 2048 : 0);
			num2 |= (p2.f0009f7 ? 4096 : 0);
			num2 |= ((p2.f0009be.p000152 == ProtectionType.AllowOnlyRevisions) ? 16384 : 0);
			num2 |= (p2.f0009a2 ? 32768 : 0);
			p1.Write((ushort)num2);
			p1.Write(61440);
			p1.Write((ushort)p2.f0009c0);
			p1.Write(0);
			p1.Write((ushort)p2.f0009c3);
			p1.Write((ushort)p2.f0009c2);
			p1.Write(0);
			c000007.m00001b(p0.BuiltInDocumentProperties.CreatedTime, p1);
			c000007.m00001b(p0.BuiltInDocumentProperties.LastSavedTime, p1);
			c000007.m00001b(p0.BuiltInDocumentProperties.LastPrinted, p1);
			p1.Write((short)p0.BuiltInDocumentProperties.RevisionNumber);
			long num3 = (long)p0.BuiltInDocumentProperties.TotalEditingTime;
			p1.Write((int)num3);
			p1.Write(p0.BuiltInDocumentProperties.Words);
			p1.Write(p0.BuiltInDocumentProperties.Characters);
			p1.Write(1);
			p1.Write(p0.BuiltInDocumentProperties.Paragraphs);
			num2 = 0;
			num2 |= (int)p0.EndnoteOptions.RestartRule;
			num2 |= p0.EndnoteOptions.StartNumber << 2;
			p1.Write((ushort)num2);
			num2 = 0;
			num2 |= (int)p0.EndnoteOptions.Location;
			num2 |= (p2.f0009a1 ? 1024 : 0);
			num2 |= (p2.f0009a5 ? 2048 : 0);
			num2 |= ((!p2.f0009d5) ? 4096 : 0);
			p1.Write((ushort)num2);
			p1.Write(1);
			p1.Write(0);
			p1.Write(0);
			p1.Write(1);
			p1.Write(1);
			p1.Write(1);
			p1.Write(p2.f0009be.p000156);
			num2 = 0;
			num2 |= (int)p0.ViewOptions.ViewType;
			num2 |= p0.ViewOptions.ZoomPercent << 3;
			num2 |= (int)((int)p0.ViewOptions.ZoomType << 12);
			num2 |= (p2.f0009aa ? 32768 : 0);
			p1.Write((ushort)num2);
			CompatibilityOptions f0009f = p2.f0009f2;
			num2 = c000227.m000737(f0009f);
			p1.Write((uint)num2);
			p1.Write((ushort)p2.f0009b6);
			num2 = 0;
			num2 |= (p2.f0009d6 ? 1 : 0);
			num2 |= (int)((int)p2.f0009d7 << 1);
			num2 |= (p2.f0009d9 ? 8 : 0);
			num2 |= (p2.f0009d8 ? 32 : 0);
			p1.Write((ushort)num2);
			char[] array = new char[101];
			int num4 = 0;
			if (p2.f0009da != null)
			{
				num4 = p2.f0009da.Length;
				p2.f0009da.CopyTo(0, array, 0, num4);
			}
			char[] array2 = new char[51];
			int num5 = 0;
			if (p2.f0009db != null)
			{
				num5 = p2.f0009db.Length;
				p2.f0009db.CopyTo(0, array2, 0, num5);
			}
			p1.Write((short)num4);
			p1.Write((short)num5);
			p1.Write(array);
			p1.Write(array2);
			p1.Write((short)p2.f0009d3);
			p1.Write((short)p2.f0009d4);
			p1.Write((short)p2.f0009ce);
			p1.Write((short)p2.f0009cf);
			num2 = 0;
			num2 |= p2.f0009d1;
			num2 |= (p2.f0009fc ? 128 : 0);
			num2 |= p2.f0009d0 << 8;
			num2 |= (p2.f0009d2 ? 32768 : 0);
			p1.Write((ushort)num2);
			num2 = 0;
			num2 |= p2.f0009f4 << 1;
			num2 |= ((p2.f0009ad != enum0001d3.f0000e3) ? 32 : 0);
			num2 |= ((p2.f0009ad == enum0001d3.f000a08) ? 64 : 0);
			num2 |= (p2.f0009a4 ? 128 : 0);
			num2 |= (p2.f0009fd ? 256 : 0);
			num2 |= (p2.f0009f8 ? 512 : 0);
			num2 |= 1024;
			num2 |= (p2.f0009a7 ? 2048 : 0);
			num2 |= ((!p2.f0009a8) ? 4096 : 0);
			num2 |= ((!p2.f0009a9) ? 8192 : 0);
			p1.Write((ushort)num2);
			num2 = 0;
			num2 |= (p2.f0009ff ? 2 : 0);
			p1.Write((ushort)num2);
			p1.Write(16);
			p1.Write(25);
			p1.Write(100);
			p1.Write(25);
			p1.Write(0);
			p1.Write(0);
			p1.Write(0);
			p1.Write(0);
			p1.Write(new byte[30]);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0);
			p1.Write(0);
			p1.Write(0);
			p1.Write((short)p0.FootnoteOptions.NumberStyle);
			p1.Write((short)p0.EndnoteOptions.NumberStyle);
			p1.Write(0);
			p1.Write(0);
			p1.Write(0);
			p1.Write((ushort)p2.f0009c8);
			num2 = 0;
			num2 |= (p2.f0009c5 ? 2 : 0);
			num2 |= ((!p2.f0009e0) ? 512 : 0);
			num2 |= (p2.f0009de ? 1024 : 0);
			num2 |= (p2.f0009df ? 2048 : 0);
			num2 |= (int)((int)p2.f0009e5 << 12);
			num2 |= ((!p2.f0009e2) ? 65536 : 0);
			num2 |= ((!p2.f0009e3) ? 131072 : 0);
			num2 |= p2.f0009e4 << 18;
			num2 |= 268435456;
			p1.Write(num2);
			num2 = c000227.m000737(f0009f);
			p1.Write((uint)num2);
			num2 = 0;
			num2 |= (f0009f.p0002d1 ? 1 : 0);
			num2 |= (f0009f.p0002d2 ? 2 : 0);
			num2 |= (f0009f.DoNotUseHTMLParagraphAutoSpacing ? 4 : 0);
			num2 |= ((!f0009f.AdjustLineHeightInTable) ? 8 : 0);
			num2 |= (f0009f.ForgetLastTabAlignment ? 16 : 0);
			num2 |= (f0009f.p0002d3 ? 32 : 0);
			num2 |= (f0009f.AlignTablesRowByRow ? 64 : 0);
			num2 |= (f0009f.LayoutRawTableWidth ? 128 : 0);
			num2 |= (f0009f.LayoutTableRowsApart ? 256 : 0);
			num2 |= (f0009f.p0002d4 ? 512 : 0);
			num2 |= (f0009f.DoNotBreakWrappedTables ? 1024 : 0);
			num2 |= (f0009f.DoNotSnapToGridInCell ? 2048 : 0);
			num2 |= (f0009f.SelectFldWithFirstOrLastChar ? 4096 : 0);
			num2 |= (f0009f.ApplyBreakingRules ? 8192 : 0);
			num2 |= (f0009f.DoNotWrapTextWithPunct ? 16384 : 0);
			num2 |= (f0009f.DoNotUseEastAsianBreakRules ? 32768 : 0);
			num2 |= (f0009f.p0002d5 ? 65536 : 0);
			num2 |= (f0009f.GrowAutofit ? 131072 : 0);
			num2 |= (f0009f.UseNormalStyleForList ? 262144 : 0);
			num2 |= (f0009f.DoNotUseIndentAsNumberingTabStop ? 524288 : 0);
			num2 |= (f0009f.UseAltKinsokuLineBreakRules ? 1048576 : 0);
			num2 |= (f0009f.AllowSpaceOfSameStyleInTable ? 2097152 : 0);
			num2 |= (f0009f.DoNotSuppressIndentation ? 4194304 : 0);
			num2 |= (f0009f.DoNotAutofitConstrainedTables ? 8388608 : 0);
			num2 |= (f0009f.AutofitToFirstFixedWidthCell ? 16777216 : 0);
			num2 |= (f0009f.UnderlineTabInNumList ? 33554432 : 0);
			num2 |= (f0009f.DisplayHangulFixedWidth ? 67108864 : 0);
			num2 |= (f0009f.SplitPgBreakAndParaMark ? 134217728 : 0);
			num2 |= (f0009f.DoNotVertAlignCellWithSp ? 268435456 : 0);
			num2 |= (f0009f.DoNotBreakConstrainedForcedTable ? 536870912 : 0);
			num2 |= (f0009f.DoNotVertAlignInTxbx ? 1073741824 : 0);
			num2 |= (f0009f.UseAnsiKerningPairs ? int.MinValue : 0);
			p1.Write((uint)num2);
			num2 = 0;
			num2 |= (f0009f.CachedColBalance ? 1 : 0);
			p1.Write((uint)num2);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			num2 = 0;
			num2 |= (p0.ViewOptions.DoNotDisplayPageBoundaries ? 131072 : 0);
			num2 |= (p2.f00099e ? 8388608 : 0);
			num2 |= 134217728;
			num2 |= (p2.f0009e6 ? 268435456 : 0);
			num2 |= (p2.f0009e7 ? 536870912 : 0);
			num2 |= ((!p2.f0009ea) ? 1073741824 : 0);
			num2 |= (p2.f0009ed ? int.MinValue : 0);
			p1.Write((uint)num2);
			p1.Write(0U);
			num2 = 0;
			num2 |= (p2.f0009a3 ? 1 : 0);
			num2 |= ((!p2.f0009ee) ? 8 : 0);
			num2 |= (p2.f0009ef ? 16 : 0);
			num2 |= (p2.f0009cc ? 64 : 0);
			num2 |= (p2.f0009cb ? 128 : 0);
			num2 |= (p2.f0009b4 ? 2048 : 0);
			num2 |= (p2.f0009b9 ? 4096 : 0);
			num2 |= (p2.f0009ba ? 8192 : 0);
			num2 |= (p2.f0009bb ? 16384 : 0);
			num2 |= (p2.f0009bc ? 32768 : 0);
			p1.Write((ushort)num2);
			p1.Write((ushort)p2.f0009c9);
			p1.Write(0);
			p1.Write((ushort)p2.f0009b2);
			p1.Write((ushort)p2.f0009cd);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write(0U);
			p1.Write((uint)p2.f0009f0);
			num2 = 0;
			num2 |= ((p2.f0009be.p000152 == ProtectionType.ReadOnly) ? 1 : 0);
			num2 |= (p2.f0009be.p000153 ? 2 : 0);
			num2 |= (p2.f0009be.p000155 ? 4 : 0);
			num2 |= (p2.f0009eb ? 8 : 0);
			num2 |= (p2.f0009ec ? 16 : 0);
			num2 |= (p2.f0009be.p000151 ? 32 : 0);
			num2 |= (p2.f0009e8 ? 128 : 0);
			num2 |= (p2.f0009e9 ? 256 : 0);
			num2 |= (p2.f0009b1 ? 2048 : 0);
			num2 |= (p2.f0009b0 ? 4096 : 0);
			p1.Write((uint)num2);
			num2 = 0;
			num2 |= (p2.f0009c6 ? 1 : 0);
			num2 |= (p2.f0009bd ? 2 : 0);
			num2 |= (p2.f0009c7 ? 4 : 0);
			num2 |= (p2.f0009be.p000151 ? 8 : 0);
			if (p2.f0009be.p000150 != ProtectionType.NoProtection)
			{
				num2 |= (int)((int)p2.f0009be.p000150 << 4);
			}
			num2 |= (p0.ViewOptions.DisplayBackgroundShape ? 128 : 0);
			p1.Write((ushort)num2);
			p1.Write(0);
			p1.Write(0);
			p1.Write(0U);
			p1.Write(0);
			p1.Write(0);
			p1.Write(0U);
			return (int)p1.BaseStream.Position - num;
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0001E874 File Offset: 0x0001CA74
		private static int m000737(CompatibilityOptions p0)
		{
			int num = 0;
			num |= (p0.NoTabHangInd ? 1 : 0);
			num |= (p0.NoSpaceRaiseLower ? 2 : 0);
			num |= (p0.SuppressSpBfAfterPgBrk ? 4 : 0);
			num |= (p0.WrapTrailSpaces ? 8 : 0);
			num |= (p0.PrintColBlack ? 16 : 0);
			num |= (p0.NoColumnBalance ? 32 : 0);
			num |= (p0.ConvMailMergeEsc ? 64 : 0);
			num |= (p0.SuppressTopSpacing ? 128 : 0);
			num |= (p0.UseSingleBorderforContiguousCells ? 256 : 0);
			num |= (p0.TransparentMetafiles ? 512 : 0);
			num |= (p0.ShowBreaksInFrames ? 1024 : 0);
			num |= (p0.SwapBordersFacingPgs ? 2048 : 0);
			num |= ((!p0.DoNotLeaveBackslashAlone) ? 4096 : 0);
			num |= ((!p0.DoNotExpandShiftReturn) ? 8192 : 0);
			num |= ((!p0.UlTrailSpace) ? 16384 : 0);
			num |= ((!p0.BalanceSingleByteDoubleByteWidth) ? 32768 : 0);
			num |= (p0.SuppressSpacingAtTopOfPage ? 65536 : 0);
			num |= (p0.SpacingInWholePoints ? 131072 : 0);
			num |= (p0.BrintBodyTextBeforeHeader ? 262144 : 0);
			num |= (p0.NoLeading ? 524288 : 0);
			num |= ((!p0.SpaceForUL) ? 1048576 : 0);
			num |= (p0.MWSmallCaps ? 2097152 : 0);
			num |= (p0.SuppressTopSpacingWP ? 4194304 : 0);
			num |= (p0.p0002cf ? 8388608 : 0);
			num |= (p0.SubFontBySize ? 16777216 : 0);
			num |= (p0.p0002d0 ? 33554432 : 0);
			num |= (p0.DoNotSuppressParagraphBorders ? 67108864 : 0);
			num |= (p0.NoExtraLineSpacing ? 134217728 : 0);
			num |= (p0.SuppressBottomSpacing ? 268435456 : 0);
			num |= (p0.WPSpaceWidth ? 536870912 : 0);
			num |= (p0.WPJustification ? 1073741824 : 0);
			return num | (p0.UsePrinterMetrics ? int.MinValue : 0);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0001EACC File Offset: 0x0001CCCC
		private static void m000738(c0001d1 p0, int p1)
		{
			if (p1 >= 674)
			{
				p0.f0009f2 = CompatibilityOptions.m000bdc();
				return;
			}
			if (p1 >= 616)
			{
				p0.f0009f2 = CompatibilityOptions.m000bdb();
				return;
			}
			if (p1 >= 594)
			{
				p0.f0009f2 = CompatibilityOptions.m000bda();
				return;
			}
			if (p1 >= 544)
			{
				p0.f0009f2 = CompatibilityOptions.m000bd9();
				return;
			}
			p0.f0009f2 = CompatibilityOptions.m000bd8();
		}

		// Token: 0x0400060A RID: 1546
		private const int f000b05 = 500;

		// Token: 0x0400060B RID: 1547
		private const int f000b06 = 544;

		// Token: 0x0400060C RID: 1548
		private const int f000b07 = 594;

		// Token: 0x0400060D RID: 1549
		private const int f000b08 = 616;

		// Token: 0x0400060E RID: 1550
		private const int f000b09 = 674;
	}
}
