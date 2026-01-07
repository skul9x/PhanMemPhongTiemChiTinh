using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000020 RID: 32
	public class ColoredConsoleAppender : AppenderSkeleton
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00003A8F File Offset: 0x00002A8F
		public ColoredConsoleAppender()
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003AA2 File Offset: 0x00002AA2
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public ColoredConsoleAppender(ILayout layout) : this(layout, false)
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003AAC File Offset: 0x00002AAC
		[Obsolete("Instead use the default constructor and set the Layout & Target properties")]
		public ColoredConsoleAppender(ILayout layout, bool writeToErrorStream)
		{
			this.Layout = layout;
			this.m_writeToErrorStream = writeToErrorStream;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00003ACD File Offset: 0x00002ACD
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00003AE4 File Offset: 0x00002AE4
		public virtual string Target
		{
			get
			{
				if (!this.m_writeToErrorStream)
				{
					return "Console.Out";
				}
				return "Console.Error";
			}
			set
			{
				string strB = value.Trim();
				if (string.Compare("Console.Error", strB, true, CultureInfo.InvariantCulture) == 0)
				{
					this.m_writeToErrorStream = true;
					return;
				}
				this.m_writeToErrorStream = false;
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003B1A File Offset: 0x00002B1A
		public void AddMapping(ColoredConsoleAppender.LevelColors mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00003B28 File Offset: 0x00002B28
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_consoleOutputWriter != null)
			{
				IntPtr consoleHandle = IntPtr.Zero;
				if (this.m_writeToErrorStream)
				{
					consoleHandle = ColoredConsoleAppender.GetStdHandle(4294967284U);
				}
				else
				{
					consoleHandle = ColoredConsoleAppender.GetStdHandle(4294967285U);
				}
				ushort attributes = 7;
				ColoredConsoleAppender.LevelColors levelColors = this.m_levelMapping.Lookup(loggingEvent.Level) as ColoredConsoleAppender.LevelColors;
				if (levelColors != null)
				{
					attributes = levelColors.CombinedColor;
				}
				string text = base.RenderLoggingEvent(loggingEvent);
				ColoredConsoleAppender.CONSOLE_SCREEN_BUFFER_INFO console_SCREEN_BUFFER_INFO;
				ColoredConsoleAppender.GetConsoleScreenBufferInfo(consoleHandle, out console_SCREEN_BUFFER_INFO);
				ColoredConsoleAppender.SetConsoleTextAttribute(consoleHandle, attributes);
				char[] array = text.ToCharArray();
				int num = array.Length;
				bool flag = false;
				if (num > 1 && array[num - 2] == '\r' && array[num - 1] == '\n')
				{
					num -= 2;
					flag = true;
				}
				this.m_consoleOutputWriter.Write(array, 0, num);
				ColoredConsoleAppender.SetConsoleTextAttribute(consoleHandle, console_SCREEN_BUFFER_INFO.wAttributes);
				if (flag)
				{
					this.m_consoleOutputWriter.Write(ColoredConsoleAppender.s_windowsNewline, 0, 2);
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003C05 File Offset: 0x00002C05
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003C08 File Offset: 0x00002C08
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
			Stream stream;
			if (this.m_writeToErrorStream)
			{
				stream = Console.OpenStandardError();
			}
			else
			{
				stream = Console.OpenStandardOutput();
			}
			Encoding encoding = Encoding.GetEncoding(ColoredConsoleAppender.GetConsoleOutputCP());
			this.m_consoleOutputWriter = new StreamWriter(stream, encoding, 256);
			this.m_consoleOutputWriter.AutoFlush = true;
			GC.SuppressFinalize(this.m_consoleOutputWriter);
		}

		// Token: 0x060000DD RID: 221
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetConsoleOutputCP();

		// Token: 0x060000DE RID: 222
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool SetConsoleTextAttribute(IntPtr consoleHandle, ushort attributes);

		// Token: 0x060000DF RID: 223
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool GetConsoleScreenBufferInfo(IntPtr consoleHandle, out ColoredConsoleAppender.CONSOLE_SCREEN_BUFFER_INFO bufferInfo);

		// Token: 0x060000E0 RID: 224
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr GetStdHandle(uint type);

		// Token: 0x04000030 RID: 48
		public const string ConsoleOut = "Console.Out";

		// Token: 0x04000031 RID: 49
		public const string ConsoleError = "Console.Error";

		// Token: 0x04000032 RID: 50
		private const uint STD_OUTPUT_HANDLE = 4294967285U;

		// Token: 0x04000033 RID: 51
		private const uint STD_ERROR_HANDLE = 4294967284U;

		// Token: 0x04000034 RID: 52
		private static readonly char[] s_windowsNewline = new char[]
		{
			'\r',
			'\n'
		};

		// Token: 0x04000035 RID: 53
		private bool m_writeToErrorStream;

		// Token: 0x04000036 RID: 54
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x04000037 RID: 55
		private StreamWriter m_consoleOutputWriter;

		// Token: 0x02000021 RID: 33
		[Flags]
		public enum Colors
		{
			// Token: 0x04000039 RID: 57
			Blue = 1,
			// Token: 0x0400003A RID: 58
			Green = 2,
			// Token: 0x0400003B RID: 59
			Red = 4,
			// Token: 0x0400003C RID: 60
			White = 7,
			// Token: 0x0400003D RID: 61
			Yellow = 6,
			// Token: 0x0400003E RID: 62
			Purple = 5,
			// Token: 0x0400003F RID: 63
			Cyan = 3,
			// Token: 0x04000040 RID: 64
			HighIntensity = 8
		}

		// Token: 0x02000022 RID: 34
		private struct COORD
		{
			// Token: 0x04000041 RID: 65
			public ushort x;

			// Token: 0x04000042 RID: 66
			public ushort y;
		}

		// Token: 0x02000023 RID: 35
		private struct SMALL_RECT
		{
			// Token: 0x04000043 RID: 67
			public ushort Left;

			// Token: 0x04000044 RID: 68
			public ushort Top;

			// Token: 0x04000045 RID: 69
			public ushort Right;

			// Token: 0x04000046 RID: 70
			public ushort Bottom;
		}

		// Token: 0x02000024 RID: 36
		private struct CONSOLE_SCREEN_BUFFER_INFO
		{
			// Token: 0x04000047 RID: 71
			public ColoredConsoleAppender.COORD dwSize;

			// Token: 0x04000048 RID: 72
			public ColoredConsoleAppender.COORD dwCursorPosition;

			// Token: 0x04000049 RID: 73
			public ushort wAttributes;

			// Token: 0x0400004A RID: 74
			public ColoredConsoleAppender.SMALL_RECT srWindow;

			// Token: 0x0400004B RID: 75
			public ColoredConsoleAppender.COORD dwMaximumWindowSize;
		}

		// Token: 0x02000026 RID: 38
		public class LevelColors : LevelMappingEntry
		{
			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000E6 RID: 230 RVA: 0x00003CB3 File Offset: 0x00002CB3
			// (set) Token: 0x060000E7 RID: 231 RVA: 0x00003CBB File Offset: 0x00002CBB
			public ColoredConsoleAppender.Colors ForeColor
			{
				get
				{
					return this.m_foreColor;
				}
				set
				{
					this.m_foreColor = value;
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000E8 RID: 232 RVA: 0x00003CC4 File Offset: 0x00002CC4
			// (set) Token: 0x060000E9 RID: 233 RVA: 0x00003CCC File Offset: 0x00002CCC
			public ColoredConsoleAppender.Colors BackColor
			{
				get
				{
					return this.m_backColor;
				}
				set
				{
					this.m_backColor = value;
				}
			}

			// Token: 0x060000EA RID: 234 RVA: 0x00003CD5 File Offset: 0x00002CD5
			public override void ActivateOptions()
			{
				base.ActivateOptions();
				this.m_combinedColor = (ushort)(this.m_foreColor + (int)((int)this.m_backColor << 4));
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000EB RID: 235 RVA: 0x00003CF3 File Offset: 0x00002CF3
			internal ushort CombinedColor
			{
				get
				{
					return this.m_combinedColor;
				}
			}

			// Token: 0x0400004D RID: 77
			private ColoredConsoleAppender.Colors m_foreColor;

			// Token: 0x0400004E RID: 78
			private ColoredConsoleAppender.Colors m_backColor;

			// Token: 0x0400004F RID: 79
			private ushort m_combinedColor;
		}
	}
}
