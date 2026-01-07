using System;
using System.Collections;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using EnvDTE;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x0200001D RID: 29
	internal class ReportComboBox : ComboBox
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x00007320 File Offset: 0x00006320
		public ReportComboBox(Project currentProject)
		{
			base.DropDownStyle = ComboBoxStyle.DropDown;
			this.reportNameList = this.GetClassesInheritReport(currentProject);
			base.MaxDropDownItems = Math.Max(1, Math.Min(this.reportNameList.Length, 4) + 1);
			base.Items.Clear();
			base.Items.Add(ReportComboBox.DefaultReport);
			base.Items.AddRange(this.reportNameList);
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000073A4 File Offset: 0x000063A4
		public int Count
		{
			get
			{
				return base.Items.Count;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000073C4 File Offset: 0x000063C4
		public string ReportName
		{
			get
			{
				string text = this.Text.Trim();
				string result;
				if (text.Equals(ReportComboBox.DefaultReport))
				{
					result = typeof(ReportDocument).ToString();
				}
				else
				{
					result = text;
				}
				return result;
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00007408 File Offset: 0x00006408
		private string[] GetClassesInheritReport(Project currentProject)
		{
			ArrayList arrayList = new ArrayList();
			if (currentProject != null && null != currentProject.CodeModel)
			{
				try
				{
					CodeElements codeElements = currentProject.CodeModel.CodeElements;
					for (int i = 1; i <= codeElements.Count; i++)
					{
						CodeElement codeElement = codeElements.Item(i);
						if (codeElement.IsCodeType)
						{
							CodeType codeType = codeElement as CodeType;
							if (codeType.get_IsDerivedFrom(ReportComboBox.ReportClassName))
							{
								arrayList.Add(codeType.FullName);
							}
							else
							{
								this.GetReportCodeElements(codeType.Members, arrayList);
							}
						}
						if (codeElement.Kind == 5 && !codeElement.FullName.StartsWith("System"))
						{
							CodeNamespace codeNamespace = codeElement as CodeNamespace;
							if (null != codeNamespace)
							{
								this.GetReportCodeElements(codeNamespace.Members, arrayList);
							}
						}
					}
				}
				catch (Exception ex)
				{
					if (ex == null)
					{
					}
				}
				catch
				{
				}
			}
			string[] array = new string[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00007568 File Offset: 0x00006568
		private void GetReportCodeElements(CodeElements codeElements, ArrayList reportList)
		{
			if (null != codeElements)
			{
				for (int i = 1; i <= codeElements.Count; i++)
				{
					CodeElement codeElement = codeElements.Item(i);
					CodeNamespace codeNamespace = codeElement as CodeNamespace;
					if (null != codeNamespace)
					{
						if (codeElement.InfoLocation == 2)
						{
							this.GetReportCodeElements(codeNamespace.Members, reportList);
						}
					}
					else
					{
						CodeType codeType = codeElement as CodeType;
						if (codeType != null)
						{
							if (codeType.get_IsDerivedFrom(ReportComboBox.ReportClassName) && codeElement.FullName != ReportComboBox.ReportClassName)
							{
								reportList.Add(codeType.FullName);
							}
							else
							{
								this.GetReportCodeElements(codeType.Members, reportList);
							}
						}
					}
				}
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000764C File Offset: 0x0000664C
		private string getNamespaceName(string projectName)
		{
			StringBuilder stringBuilder = new StringBuilder(projectName);
			for (int i = 0; i < stringBuilder.Length; i++)
			{
				char c = stringBuilder[i];
				if (!char.IsLetterOrDigit(c) && !c.Equals('_'))
				{
					stringBuilder[i] = '_';
				}
			}
			if (char.IsDigit(stringBuilder[0]))
			{
				stringBuilder.Insert(0, '_');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000143 RID: 323
		private static string DefaultReport = VSShellSys.GetString("IDS_DEFAULTREPORT");

		// Token: 0x04000144 RID: 324
		private static string ReportClassName = typeof(ReportClass).ToString();

		// Token: 0x04000145 RID: 325
		private string currentReportName = ReportComboBox.DefaultReport;

		// Token: 0x04000146 RID: 326
		private string[] reportNameList;
	}
}
