using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;
using Aspose.Words.Properties;

namespace Aspose.Words.NS055
{
	// Token: 0x0200045F RID: 1119
	internal class c0004d8 : Field
	{
		// Token: 0x0600283F RID: 10303 RVA: 0x000DE8E4 File Offset: 0x000DCAE4
		internal override void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			base.m0001af(p0, p1, p2);
			this.m000171(base.GetFieldCode());
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x000DE8FC File Offset: 0x000DCAFC
		internal override void m000024()
		{
			Document document = base.Start.m000c30();
			DocumentProperty documentProperty = document.BuiltInDocumentProperties[this.p000383];
			if (documentProperty == null)
			{
				documentProperty = document.CustomDocumentProperties[this.p000383];
			}
			if (documentProperty != null)
			{
				base.Result = documentProperty.ToString();
				return;
			}
			base.Result = "";
			DocumentBuilder documentBuilder = new DocumentBuilder(document);
			documentBuilder.MoveTo(base.End);
			documentBuilder.Font.Bold = true;
			documentBuilder.Write(string.Intern("Error! Unknown document property name."));
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002841 RID: 10305 RVA: 0x000DE988 File Offset: 0x000DCB88
		internal string p000383
		{
			get
			{
				return this.f001392;
			}
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x000DE990 File Offset: 0x000DCB90
		private void m000171(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				'\\'
			});
			Match match = c0004d8.f00174f.Match(array[0].Trim());
			this.f001392 = match.Groups[1].Value;
		}

		// Token: 0x040020E1 RID: 8417
		private string f001392;

		// Token: 0x040020E2 RID: 8418
		private static readonly Regex f00174f = new Regex("\\S+\\s+\"?([^\"]*)\"?");
	}
}
