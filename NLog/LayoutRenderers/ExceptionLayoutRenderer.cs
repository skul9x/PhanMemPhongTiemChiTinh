using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using NLog.Common;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Exception information provided through 
	/// a call to one of the Logger.*Exception() methods.
	/// </summary>
	// Token: 0x0200009C RID: 156
	[ThreadAgnostic]
	[LayoutRenderer("exception")]
	public class ExceptionLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.ExceptionLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x0600039A RID: 922 RVA: 0x0000AF8C File Offset: 0x0000918C
		public ExceptionLayoutRenderer()
		{
			this.Format = "message";
			this.Separator = " ";
			this.InnerExceptionSeparator = EnvironmentHelper.NewLine;
			this.MaxInnerExceptionLevel = 0;
		}

		/// <summary>
		/// Gets or sets the format of the output. Must be a comma-separated list of exception
		/// properties: Message, Type, ShortType, ToString, Method, StackTrace.
		/// This parameter value is case-insensitive.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0000AFC7 File Offset: 0x000091C7
		// (set) Token: 0x0600039C RID: 924 RVA: 0x0000AFCF File Offset: 0x000091CF
		[DefaultParameter]
		public string Format
		{
			get
			{
				return this.format;
			}
			set
			{
				this.format = value;
				this.exceptionDataTargets = ExceptionLayoutRenderer.CompileFormat(value);
			}
		}

		/// <summary>
		/// Gets or sets the format of the output of inner exceptions. Must be a comma-separated list of exception
		/// properties: Message, Type, ShortType, ToString, Method, StackTrace.
		/// This parameter value is case-insensitive.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000AFE4 File Offset: 0x000091E4
		// (set) Token: 0x0600039E RID: 926 RVA: 0x0000AFEC File Offset: 0x000091EC
		public string InnerFormat
		{
			get
			{
				return this.innerFormat;
			}
			set
			{
				this.innerFormat = value;
				this.innerExceptionDataTargets = ExceptionLayoutRenderer.CompileFormat(value);
			}
		}

		/// <summary>
		/// Gets or sets the separator used to concatenate parts specified in the Format.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0000B001 File Offset: 0x00009201
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x0000B009 File Offset: 0x00009209
		[DefaultValue(" ")]
		public string Separator { get; set; }

		/// <summary>
		/// Gets or sets the maximum number of inner exceptions to include in the output.
		/// By default inner exceptions are not enabled for compatibility with NLog 1.0.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000B012 File Offset: 0x00009212
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x0000B01A File Offset: 0x0000921A
		[DefaultValue(0)]
		public int MaxInnerExceptionLevel { get; set; }

		/// <summary>
		/// Gets or sets the separator between inner exceptions.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000B023 File Offset: 0x00009223
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0000B02B File Offset: 0x0000922B
		public string InnerExceptionSeparator { get; set; }

		/// <summary>
		/// Renders the specified exception information and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003A5 RID: 933 RVA: 0x0000B034 File Offset: 0x00009234
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			if (logEvent.Exception != null)
			{
				StringBuilder stringBuilder = new StringBuilder(128);
				string value = string.Empty;
				foreach (ExceptionLayoutRenderer.ExceptionDataTarget exceptionDataTarget in this.exceptionDataTargets)
				{
					stringBuilder.Append(value);
					exceptionDataTarget(stringBuilder, logEvent.Exception);
					value = this.Separator;
				}
				Exception innerException = logEvent.Exception.InnerException;
				int num = 0;
				while (innerException != null && num < this.MaxInnerExceptionLevel)
				{
					stringBuilder.Append(this.InnerExceptionSeparator);
					value = string.Empty;
					foreach (ExceptionLayoutRenderer.ExceptionDataTarget exceptionDataTarget2 in this.innerExceptionDataTargets ?? this.exceptionDataTargets)
					{
						stringBuilder.Append(value);
						exceptionDataTarget2(stringBuilder, innerException);
						value = this.Separator;
					}
					innerException = innerException.InnerException;
					num++;
				}
				builder.Append(stringBuilder.ToString());
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000B129 File Offset: 0x00009329
		private static void AppendMessage(StringBuilder sb, Exception ex)
		{
			sb.Append(ex.Message);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000B138 File Offset: 0x00009338
		private static void AppendMethod(StringBuilder sb, Exception ex)
		{
			if (ex.TargetSite != null)
			{
				sb.Append(ex.TargetSite.ToString());
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000B154 File Offset: 0x00009354
		private static void AppendStackTrace(StringBuilder sb, Exception ex)
		{
			sb.Append(ex.StackTrace);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000B163 File Offset: 0x00009363
		private static void AppendToString(StringBuilder sb, Exception ex)
		{
			sb.Append(ex.ToString());
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000B172 File Offset: 0x00009372
		private static void AppendType(StringBuilder sb, Exception ex)
		{
			sb.Append(ex.GetType().FullName);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000B186 File Offset: 0x00009386
		private static void AppendShortType(StringBuilder sb, Exception ex)
		{
			sb.Append(ex.GetType().Name);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000B19C File Offset: 0x0000939C
		private static ExceptionLayoutRenderer.ExceptionDataTarget[] CompileFormat(string formatSpecifier)
		{
			string[] array = formatSpecifier.Replace(" ", string.Empty).Split(new char[]
			{
				','
			});
			List<ExceptionLayoutRenderer.ExceptionDataTarget> list = new List<ExceptionLayoutRenderer.ExceptionDataTarget>();
			string[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				string text = array2[i];
				string key;
				if ((key = text.ToUpper(CultureInfo.InvariantCulture)) == null)
				{
					goto IL_159;
				}
				if (<PrivateImplementationDetails>{495F31B1-54FD-48D8-B52D-D44ED300609D}.$$method0x6000397-1 == null)
				{
					<PrivateImplementationDetails>{495F31B1-54FD-48D8-B52D-D44ED300609D}.$$method0x6000397-1 = new Dictionary<string, int>(6)
					{
						{
							"MESSAGE",
							0
						},
						{
							"TYPE",
							1
						},
						{
							"SHORTTYPE",
							2
						},
						{
							"TOSTRING",
							3
						},
						{
							"METHOD",
							4
						},
						{
							"STACKTRACE",
							5
						}
					};
				}
				int num;
				if (!<PrivateImplementationDetails>{495F31B1-54FD-48D8-B52D-D44ED300609D}.$$method0x6000397-1.TryGetValue(key, out num))
				{
					goto IL_159;
				}
				switch (num)
				{
				case 0:
					list.Add(new ExceptionLayoutRenderer.ExceptionDataTarget(ExceptionLayoutRenderer.AppendMessage));
					break;
				case 1:
					list.Add(new ExceptionLayoutRenderer.ExceptionDataTarget(ExceptionLayoutRenderer.AppendType));
					break;
				case 2:
					list.Add(new ExceptionLayoutRenderer.ExceptionDataTarget(ExceptionLayoutRenderer.AppendShortType));
					break;
				case 3:
					list.Add(new ExceptionLayoutRenderer.ExceptionDataTarget(ExceptionLayoutRenderer.AppendToString));
					break;
				case 4:
					list.Add(new ExceptionLayoutRenderer.ExceptionDataTarget(ExceptionLayoutRenderer.AppendMethod));
					break;
				case 5:
					list.Add(new ExceptionLayoutRenderer.ExceptionDataTarget(ExceptionLayoutRenderer.AppendStackTrace));
					break;
				default:
					goto IL_159;
				}
				IL_172:
				i++;
				continue;
				IL_159:
				InternalLogger.Warn("Unknown exception data target: {0}", new object[]
				{
					text
				});
				goto IL_172;
			}
			return list.ToArray();
		}

		// Token: 0x04000116 RID: 278
		private string format;

		// Token: 0x04000117 RID: 279
		private string innerFormat = string.Empty;

		// Token: 0x04000118 RID: 280
		private ExceptionLayoutRenderer.ExceptionDataTarget[] exceptionDataTargets;

		// Token: 0x04000119 RID: 281
		private ExceptionLayoutRenderer.ExceptionDataTarget[] innerExceptionDataTargets;

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x060003AE RID: 942
		private delegate void ExceptionDataTarget(StringBuilder sb, Exception ex);
	}
}
