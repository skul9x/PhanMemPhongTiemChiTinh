using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Stack trace renderer.
	/// </summary>
	// Token: 0x020000BC RID: 188
	[ThreadAgnostic]
	[LayoutRenderer("stacktrace")]
	public class StackTraceLayoutRenderer : LayoutRenderer, IUsesStackTrace
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.StackTraceLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x06000458 RID: 1112 RVA: 0x0000C9BD File Offset: 0x0000ABBD
		public StackTraceLayoutRenderer()
		{
			this.Separator = " => ";
			this.TopFrames = 3;
			this.Format = StackTraceFormat.Flat;
		}

		/// <summary>
		/// Gets or sets the output format of the stack trace.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000C9DE File Offset: 0x0000ABDE
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0000C9E6 File Offset: 0x0000ABE6
		[DefaultValue("Flat")]
		public StackTraceFormat Format { get; set; }

		/// <summary>
		/// Gets or sets the number of top stack frames to be rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0000C9EF File Offset: 0x0000ABEF
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0000C9F7 File Offset: 0x0000ABF7
		[DefaultValue(3)]
		public int TopFrames { get; set; }

		/// <summary>
		/// Gets or sets the stack frame separator string.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000CA00 File Offset: 0x0000AC00
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0000CA08 File Offset: 0x0000AC08
		[DefaultValue(" => ")]
		public string Separator { get; set; }

		/// <summary>
		/// Gets the level of stack trace information required by the implementing class.
		/// </summary>
		/// <value></value>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000CA11 File Offset: 0x0000AC11
		StackTraceUsage IUsesStackTrace.StackTraceUsage
		{
			get
			{
				return StackTraceUsage.WithoutSource;
			}
		}

		/// <summary>
		/// Renders the call site and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000460 RID: 1120 RVA: 0x0000CA14 File Offset: 0x0000AC14
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			bool flag = true;
			int num = logEvent.UserStackFrameNumber + this.TopFrames - 1;
			if (num >= logEvent.StackTrace.FrameCount)
			{
				num = logEvent.StackTrace.FrameCount - 1;
			}
			switch (this.Format)
			{
			case StackTraceFormat.Raw:
				for (int i = num; i >= logEvent.UserStackFrameNumber; i--)
				{
					StackFrame frame = logEvent.StackTrace.GetFrame(i);
					builder.Append(frame.ToString());
				}
				return;
			case StackTraceFormat.Flat:
				for (int j = num; j >= logEvent.UserStackFrameNumber; j--)
				{
					StackFrame frame2 = logEvent.StackTrace.GetFrame(j);
					if (!flag)
					{
						builder.Append(this.Separator);
					}
					Type declaringType = frame2.GetMethod().DeclaringType;
					if (declaringType != null)
					{
						builder.Append(declaringType.Name);
					}
					else
					{
						builder.Append("<no type>");
					}
					builder.Append(".");
					builder.Append(frame2.GetMethod().Name);
					flag = false;
				}
				return;
			case StackTraceFormat.DetailedFlat:
				for (int k = num; k >= logEvent.UserStackFrameNumber; k--)
				{
					StackFrame frame3 = logEvent.StackTrace.GetFrame(k);
					if (!flag)
					{
						builder.Append(this.Separator);
					}
					builder.Append("[");
					builder.Append(frame3.GetMethod());
					builder.Append("]");
					flag = false;
				}
				return;
			default:
				return;
			}
		}
	}
}
