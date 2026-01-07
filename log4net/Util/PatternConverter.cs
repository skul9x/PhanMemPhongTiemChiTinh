using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using log4net.Repository;

namespace log4net.Util
{
	// Token: 0x02000008 RID: 8
	public abstract class PatternConverter
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000023A8 File Offset: 0x000013A8
		public virtual PatternConverter Next
		{
			get
			{
				return this.m_next;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000023B0 File Offset: 0x000013B0
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000023C9 File Offset: 0x000013C9
		public virtual FormattingInfo FormattingInfo
		{
			get
			{
				return new FormattingInfo(this.m_min, this.m_max, this.m_leftAlign);
			}
			set
			{
				this.m_min = value.Min;
				this.m_max = value.Max;
				this.m_leftAlign = value.LeftAlign;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000023EF File Offset: 0x000013EF
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000023F7 File Offset: 0x000013F7
		public virtual string Option
		{
			get
			{
				return this.m_option;
			}
			set
			{
				this.m_option = value;
			}
		}

		// Token: 0x0600001E RID: 30
		protected abstract void Convert(TextWriter writer, object state);

		// Token: 0x0600001F RID: 31 RVA: 0x00002400 File Offset: 0x00001400
		public virtual PatternConverter SetNext(PatternConverter patternConverter)
		{
			this.m_next = patternConverter;
			return this.m_next;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002410 File Offset: 0x00001410
		public virtual void Format(TextWriter writer, object state)
		{
			if (this.m_min < 0 && this.m_max == 2147483647)
			{
				this.Convert(writer, state);
				return;
			}
			this.m_formatWriter.Reset(1024, 256);
			this.Convert(this.m_formatWriter, state);
			StringBuilder stringBuilder = this.m_formatWriter.GetStringBuilder();
			int length = stringBuilder.Length;
			if (length > this.m_max)
			{
				writer.Write(stringBuilder.ToString(length - this.m_max, this.m_max));
				return;
			}
			if (length >= this.m_min)
			{
				writer.Write(stringBuilder.ToString());
				return;
			}
			if (this.m_leftAlign)
			{
				writer.Write(stringBuilder.ToString());
				PatternConverter.SpacePad(writer, this.m_min - length);
				return;
			}
			PatternConverter.SpacePad(writer, this.m_min - length);
			writer.Write(stringBuilder.ToString());
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000024E8 File Offset: 0x000014E8
		protected static void SpacePad(TextWriter writer, int length)
		{
			while (length >= 32)
			{
				writer.Write(PatternConverter.SPACES[5]);
				length -= 32;
			}
			for (int i = 4; i >= 0; i--)
			{
				if ((length & 1 << i) != 0)
				{
					writer.Write(PatternConverter.SPACES[i]);
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002534 File Offset: 0x00001534
		protected static void WriteDictionary(TextWriter writer, ILoggerRepository repository, IDictionary value)
		{
			writer.Write("{");
			bool flag = true;
			foreach (object obj in value)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (flag)
				{
					flag = false;
				}
				else
				{
					writer.Write(", ");
				}
				PatternConverter.WriteObject(writer, repository, dictionaryEntry.Key);
				writer.Write("=");
				PatternConverter.WriteObject(writer, repository, dictionaryEntry.Value);
			}
			writer.Write("}");
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000025D4 File Offset: 0x000015D4
		protected static void WriteObject(TextWriter writer, ILoggerRepository repository, object value)
		{
			if (repository != null)
			{
				repository.RendererMap.FindAndRender(value, writer);
				return;
			}
			if (value == null)
			{
				writer.Write(SystemInfo.NullText);
				return;
			}
			writer.Write(value.ToString());
		}

		// Token: 0x04000009 RID: 9
		private const int c_renderBufferSize = 256;

		// Token: 0x0400000A RID: 10
		private const int c_renderBufferMaxCapacity = 1024;

		// Token: 0x0400000B RID: 11
		private static readonly string[] SPACES = new string[]
		{
			" ",
			"  ",
			"    ",
			"        ",
			"                ",
			"                                "
		};

		// Token: 0x0400000C RID: 12
		private PatternConverter m_next;

		// Token: 0x0400000D RID: 13
		private int m_min = -1;

		// Token: 0x0400000E RID: 14
		private int m_max = int.MaxValue;

		// Token: 0x0400000F RID: 15
		private bool m_leftAlign;

		// Token: 0x04000010 RID: 16
		private string m_option;

		// Token: 0x04000011 RID: 17
		private ReusableStringWriter m_formatWriter = new ReusableStringWriter(CultureInfo.InvariantCulture);
	}
}
