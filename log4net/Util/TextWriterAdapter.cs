using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace log4net.Util
{
	// Token: 0x0200006E RID: 110
	public abstract class TextWriterAdapter : TextWriter
	{
		// Token: 0x060002FB RID: 763 RVA: 0x00008DA5 File Offset: 0x00007DA5
		protected TextWriterAdapter(TextWriter writer) : base(CultureInfo.InvariantCulture)
		{
			this.m_writer = writer;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00008DB9 File Offset: 0x00007DB9
		// (set) Token: 0x060002FD RID: 765 RVA: 0x00008DC1 File Offset: 0x00007DC1
		protected TextWriter Writer
		{
			get
			{
				return this.m_writer;
			}
			set
			{
				this.m_writer = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00008DCA File Offset: 0x00007DCA
		public override Encoding Encoding
		{
			get
			{
				return this.m_writer.Encoding;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00008DD7 File Offset: 0x00007DD7
		public override IFormatProvider FormatProvider
		{
			get
			{
				return this.m_writer.FormatProvider;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00008DE4 File Offset: 0x00007DE4
		// (set) Token: 0x06000301 RID: 769 RVA: 0x00008DF1 File Offset: 0x00007DF1
		public override string NewLine
		{
			get
			{
				return this.m_writer.NewLine;
			}
			set
			{
				this.m_writer.NewLine = value;
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00008DFF File Offset: 0x00007DFF
		public override void Close()
		{
			this.m_writer.Close();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00008E0C File Offset: 0x00007E0C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				((IDisposable)this.m_writer).Dispose();
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00008E1C File Offset: 0x00007E1C
		public override void Flush()
		{
			this.m_writer.Flush();
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00008E29 File Offset: 0x00007E29
		public override void Write(char value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00008E37 File Offset: 0x00007E37
		public override void Write(char[] buffer, int index, int count)
		{
			this.m_writer.Write(buffer, index, count);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00008E47 File Offset: 0x00007E47
		public override void Write(string value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x040000EA RID: 234
		private TextWriter m_writer;
	}
}
