using System;
using Leadtools.Forms.Internal;

namespace Leadtools.Forms
{
	// Token: 0x02000014 RID: 20
	public static class LogicalUnitConverter
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00006EE4 File Offset: 0x000050E4
		internal static string GetUnitAbbreviation(LogicalUnit unit)
		{
			return LogicalUnitConverter.a[(int)unit];
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006EF8 File Offset: 0x000050F8
		internal static double GetDpiValue(double dpi)
		{
			if (dpi <= 0.9)
			{
				return 96.0;
			}
			return dpi;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006F20 File Offset: 0x00005120
		public static double Convert(double sourceValue, LogicalUnit sourceUnit, double sourceDpi, LogicalUnit destinationUnit, double destinationDpi)
		{
			int a_ = 9;
			int num = 6;
			double num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_81;
				case 1:
					if (sourceUnit == LogicalUnit.Pixel)
					{
						num = 9;
						continue;
					}
					num2 = sourceValue;
					num = 7;
					continue;
				case 2:
					goto IL_F0;
				case 3:
					if (sourceUnit == destinationUnit)
					{
						num = 4;
						continue;
					}
					num2 = LogicalUnitConverter.ConvertToPixels(sourceValue, sourceUnit, sourceDpi);
					num2 = LogicalUnitConverter.ConvertFromPixels(num2, destinationDpi, destinationUnit);
					num = 12;
					continue;
				case 4:
					num = 1;
					continue;
				case 5:
					return sourceValue;
				case 7:
					goto IL_105;
				case 8:
					goto IL_6A;
				case 9:
					num2 = sourceValue * sourceDpi / destinationDpi;
					num = 0;
					continue;
				case 10:
					if (sourceValue == 0.0)
					{
						num = 5;
						continue;
					}
					if (true)
					{
					}
					sourceDpi = LogicalUnitConverter.GetDpiValue(sourceDpi);
					destinationDpi = LogicalUnitConverter.GetDpiValue(destinationDpi);
					num = 3;
					continue;
				case 11:
					if (destinationDpi < 0.0)
					{
						num = 2;
						continue;
					}
					num = 10;
					continue;
				case 12:
					goto IL_16F;
				}
				if (sourceDpi < 0.0)
				{
					num = 8;
				}
				else
				{
					num = 11;
				}
			}
			IL_6A:
			throw new ArgumentOutOfRangeException(<Module>.a("苰鳲胴藶髸黺맼迾栀", a_), sourceDpi, FormsResources.GetString(FormsResources.StringName.MustBeGreaterOrEqualToZero));
			IL_81:
			return num2;
			IL_F0:
			throw new ArgumentOutOfRangeException(<Module>.a("闰雲蛴菶郸闺鳼课栀氂欄䌆礈戊", a_), destinationDpi, FormsResources.GetString(FormsResources.StringName.MustBeGreaterOrEqualToZero));
			IL_105:
			IL_16F:
			return num2;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000070F0 File Offset: 0x000052F0
		public static double ConvertToPixels(double sourceValue, LogicalUnit sourceUnit, double destinationDpi)
		{
			if (sourceUnit == LogicalUnit.Pixel)
			{
				if (true)
				{
				}
				return sourceValue;
			}
			destinationDpi = LogicalUnitConverter.GetDpiValue(destinationDpi);
			return sourceValue / LogicalUnitConverter.a[(int)sourceUnit] * destinationDpi;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007124 File Offset: 0x00005324
		public static double ConvertFromPixels(double sourceValue, double sourceDpi, LogicalUnit destinationUnit)
		{
			if (destinationUnit == LogicalUnit.Pixel)
			{
				return sourceValue;
			}
			if (true)
			{
			}
			sourceDpi = LogicalUnitConverter.GetDpiValue(sourceDpi);
			return sourceValue * LogicalUnitConverter.a[(int)destinationUnit] / sourceDpi;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007158 File Offset: 0x00005358
		// Note: this type is marked as 'beforefieldinit'.
		static LogicalUnitConverter()
		{
			int a_ = 14;
			if (true)
			{
			}
			LogicalUnitConverter.a = new double[]
			{
				0.0,
				100.0,
				300.0,
				1.0,
				25.400000025908,
				72.0,
				0.08333333333333333,
				0.027777777777777776,
				25400.0,
				2.5400000025908,
				0.025400000025908,
				1440.0
			};
			LogicalUnitConverter.a = new string[]
			{
				<Module>.a("蛵釷苹駻鋽珿", a_),
				<Module>.a("鋵釷觹賻鋽懿笁", a_),
				<Module>.a("鋵韷駹觻鏽旿氁瀃", a_),
				<Module>.a("鿵雷", a_),
				<Module>.a("鯵闷", a_),
				<Module>.a("蛵賷", a_),
				<Module>.a("郵賷", a_),
				<Module>.a("迵鳷", a_),
				<Module>.a("䏵闷", a_),
				<Module>.a("闵闷", a_),
				<Module>.a("鯵", a_),
				<Module>.a("苵迷鏹賻跽", a_)
			};
		}

		// Token: 0x0400004C RID: 76
		private static readonly double[] a;

		// Token: 0x0400004D RID: 77
		private static readonly string[] a;
	}
}
