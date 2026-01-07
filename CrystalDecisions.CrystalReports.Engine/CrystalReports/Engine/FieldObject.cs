using System;
using System.Collections;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200002C RID: 44
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class FieldObject : ReportObject
	{
		// Token: 0x06000139 RID: 313 RVA: 0x0000590C File Offset: 0x0000490C
		static FieldObject()
		{
			foreach (CrSpecialFieldTypeEnum specialType in FieldObject.sm_SpecialFields)
			{
				SpecialField specialField = new SpecialFieldClass();
				specialField.SpecialType = specialType;
				string formulaForm = specialField.FormulaForm;
				FieldObject.sm_RasSpecialFields.Add(formulaForm, specialField);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000059DF File Offset: 0x000049DF
		internal FieldObject()
		{
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000059F4 File Offset: 0x000049F4
		private ISCRFieldObject RasFieldObject
		{
			get
			{
				return (ISCRFieldObject)base.RasObject;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00005A14 File Offset: 0x00004A14
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00005A3C File Offset: 0x00004A3C
		public virtual Color Color
		{
			get
			{
				return ColorTranslator.FromOle((int)this.RasFieldObject.FontColor.Color);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)this.RasFieldObject.Clone(true);
				iscrfieldObject.FontColor.Color = (uint)ColorTranslator.ToOle(value);
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasFieldObject, iscrfieldObject);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00005A8C File Offset: 0x00004A8C
		public virtual FieldDefinition DataSource
		{
			get
			{
				string dataSource = this.RasFieldObject.DataSource;
				FieldDefinition result;
				if (dataSource.StartsWith("GroupName"))
				{
					foreach (object obj in base.RasDocument.DataDefinition.Groups)
					{
						ISCRGroup rasObject = (ISCRGroup)obj;
						GroupNameFieldDefinition groupNameFieldDefinition = (GroupNameFieldDefinition)base.EngineObjectFactory.GetEngineObject(typeof(GroupNameFieldDefinition), rasObject);
						if (string.Compare(groupNameFieldDefinition.FormulaName, dataSource, true) == 0)
						{
							return groupNameFieldDefinition;
						}
					}
					result = null;
				}
				else
				{
					ISCRField iscrfield = base.RasDocument.DataDefController.FindFieldByFormulaForm(dataSource);
					if (iscrfield == null)
					{
						iscrfield = (ISCRField)FieldObject.sm_RasSpecialFields[dataSource];
					}
					if (iscrfield == null)
					{
						result = null;
					}
					else
					{
						result = (FieldDefinition)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMFieldToDNETFieldDefinition(iscrfield), iscrfield);
					}
				}
				return result;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00005BCC File Offset: 0x00004BCC
		public virtual FieldFormat FieldFormat
		{
			get
			{
				FieldFormat fieldFormat = (FieldFormat)base.EngineObjectFactory.GetEngineObject(typeof(FieldFormat), this.RasFieldObject.FieldFormat);
				fieldFormat.RasReportObject = this.RasFieldObject;
				return fieldFormat;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00005C14 File Offset: 0x00004C14
		public virtual Font Font
		{
			get
			{
				if (this.m_Font == null)
				{
					this.m_Font = FormatConverter.EROMFontToDNETFont(this.RasFieldObject.FontColor.Font);
				}
				return this.m_Font;
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005C5C File Offset: 0x00004C5C
		public virtual void ApplyFont(Font font)
		{
			ISCRFieldObject iscrfieldObject = (ISCRFieldObject)this.RasFieldObject.Clone(true);
			iscrfieldObject.FontColor.Font = FormatConverter.DNETFontToEROMFont(font);
			base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasFieldObject, iscrfieldObject);
			this.m_Font = font;
		}

		// Token: 0x04000044 RID: 68
		private Font m_Font = null;

		// Token: 0x04000045 RID: 69
		private static CrSpecialFieldTypeEnum[] sm_SpecialFields = new CrSpecialFieldTypeEnum[]
		{
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11,
			12,
			13,
			14,
			15,
			16,
			17,
			18,
			19
		};

		// Token: 0x04000046 RID: 70
		private static Hashtable sm_RasSpecialFields = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
	}
}
