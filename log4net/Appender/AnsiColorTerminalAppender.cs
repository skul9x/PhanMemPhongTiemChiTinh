using System;
using System.Globalization;
using System.Text;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200008D RID: 141
	public class AnsiColorTerminalAppender : AppenderSkeleton
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000C472 File Offset: 0x0000B472
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0000C488 File Offset: 0x0000B488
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

		// Token: 0x060003B7 RID: 951 RVA: 0x0000C4BE File Offset: 0x0000B4BE
		public void AddMapping(AnsiColorTerminalAppender.LevelColors mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000C4CC File Offset: 0x0000B4CC
		protected override void Append(LoggingEvent loggingEvent)
		{
			string text = base.RenderLoggingEvent(loggingEvent);
			AnsiColorTerminalAppender.LevelColors levelColors = this.m_levelMapping.Lookup(loggingEvent.Level) as AnsiColorTerminalAppender.LevelColors;
			if (levelColors != null)
			{
				text = levelColors.CombinedColor + text;
			}
			if (text.Length > 1)
			{
				if (text.EndsWith("\r\n") || text.EndsWith("\n\r"))
				{
					text = text.Insert(text.Length - 2, "\u001b[0m");
				}
				else if (text.EndsWith("\n") || text.EndsWith("\r"))
				{
					text = text.Insert(text.Length - 1, "\u001b[0m");
				}
				else
				{
					text += "\u001b[0m";
				}
			}
			else if (text[0] == '\n' || text[0] == '\r')
			{
				text = "\u001b[0m" + text;
			}
			else
			{
				text += "\u001b[0m";
			}
			if (this.m_writeToErrorStream)
			{
				Console.Error.Write(text);
				return;
			}
			Console.Write(text);
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000C5C9 File Offset: 0x0000B5C9
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000C5CC File Offset: 0x0000B5CC
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
		}

		// Token: 0x04000156 RID: 342
		public const string ConsoleOut = "Console.Out";

		// Token: 0x04000157 RID: 343
		public const string ConsoleError = "Console.Error";

		// Token: 0x04000158 RID: 344
		private const string PostEventCodes = "\u001b[0m";

		// Token: 0x04000159 RID: 345
		private bool m_writeToErrorStream;

		// Token: 0x0400015A RID: 346
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x0200008E RID: 142
		[Flags]
		public enum AnsiAttributes
		{
			// Token: 0x0400015C RID: 348
			Bright = 1,
			// Token: 0x0400015D RID: 349
			Dim = 2,
			// Token: 0x0400015E RID: 350
			Underscore = 4,
			// Token: 0x0400015F RID: 351
			Blink = 8,
			// Token: 0x04000160 RID: 352
			Reverse = 16,
			// Token: 0x04000161 RID: 353
			Hidden = 32,
			// Token: 0x04000162 RID: 354
			Strikethrough = 64
		}

		// Token: 0x0200008F RID: 143
		public enum AnsiColor
		{
			// Token: 0x04000164 RID: 356
			Black,
			// Token: 0x04000165 RID: 357
			Red,
			// Token: 0x04000166 RID: 358
			Green,
			// Token: 0x04000167 RID: 359
			Yellow,
			// Token: 0x04000168 RID: 360
			Blue,
			// Token: 0x04000169 RID: 361
			Magenta,
			// Token: 0x0400016A RID: 362
			Cyan,
			// Token: 0x0400016B RID: 363
			White
		}

		// Token: 0x02000090 RID: 144
		public class LevelColors : LevelMappingEntry
		{
			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x060003BB RID: 955 RVA: 0x0000C5DF File Offset: 0x0000B5DF
			// (set) Token: 0x060003BC RID: 956 RVA: 0x0000C5E7 File Offset: 0x0000B5E7
			public AnsiColorTerminalAppender.AnsiColor ForeColor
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

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060003BD RID: 957 RVA: 0x0000C5F0 File Offset: 0x0000B5F0
			// (set) Token: 0x060003BE RID: 958 RVA: 0x0000C5F8 File Offset: 0x0000B5F8
			public AnsiColorTerminalAppender.AnsiColor BackColor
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

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060003BF RID: 959 RVA: 0x0000C601 File Offset: 0x0000B601
			// (set) Token: 0x060003C0 RID: 960 RVA: 0x0000C609 File Offset: 0x0000B609
			public AnsiColorTerminalAppender.AnsiAttributes Attributes
			{
				get
				{
					return this.m_attributes;
				}
				set
				{
					this.m_attributes = value;
				}
			}

			// Token: 0x060003C1 RID: 961 RVA: 0x0000C614 File Offset: 0x0000B614
			public override void ActivateOptions()
			{
				base.ActivateOptions();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\u001b[0;");
				stringBuilder.Append((int)(30 + this.m_foreColor));
				stringBuilder.Append(';');
				stringBuilder.Append((int)(40 + this.m_backColor));
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Bright) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";1");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Dim) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";2");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Underscore) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";4");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Blink) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";5");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Reverse) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";7");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Hidden) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";8");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Strikethrough) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";9");
				}
				stringBuilder.Append('m');
				this.m_combinedColor = stringBuilder.ToString();
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000C71B File Offset: 0x0000B71B
			internal string CombinedColor
			{
				get
				{
					return this.m_combinedColor;
				}
			}

			// Token: 0x0400016C RID: 364
			private AnsiColorTerminalAppender.AnsiColor m_foreColor;

			// Token: 0x0400016D RID: 365
			private AnsiColorTerminalAppender.AnsiColor m_backColor;

			// Token: 0x0400016E RID: 366
			private AnsiColorTerminalAppender.AnsiAttributes m_attributes;

			// Token: 0x0400016F RID: 367
			private string m_combinedColor = "";
		}
	}
}
