using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200001C RID: 28
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public class DataDefinition : EngineObjectBase
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00003ACC File Offset: 0x00002ACC
		internal DataDefinition()
		{
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003AEC File Offset: 0x00002AEC
		protected DataDefinition RasDataDef
		{
			get
			{
				return (DataDefinition)base.RasObject;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003B0C File Offset: 0x00002B0C
		public virtual FormulaFieldDefinitions FormulaFields
		{
			get
			{
				if (this.m_FormulaFields == null)
				{
					ISCRFields iscrfields = new FieldsClass();
					ISCRFields formulaFields = this.RasDataDef.FormulaFields;
					for (int i = 0; i < formulaFields.Count; i++)
					{
						ISCRFormulaField iscrformulaField = (ISCRFormulaField)formulaFields[i];
						if (iscrformulaField.Syntax != -1)
						{
							iscrfields.Add(iscrformulaField);
						}
					}
					this.m_FormulaFields = (FormulaFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(FormulaFieldDefinitions), iscrfields);
				}
				return this.m_FormulaFields;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003BAC File Offset: 0x00002BAC
		public virtual GroupNameFieldDefinitions GroupNameFields
		{
			get
			{
				return (GroupNameFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(GroupNameFieldDefinitions), this.RasDataDef.Groups);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003BE4 File Offset: 0x00002BE4
		public virtual Groups Groups
		{
			get
			{
				return (Groups)base.EngineObjectFactory.GetEngineObject(typeof(Groups), this.RasDataDef.Groups);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00003C1C File Offset: 0x00002C1C
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00003C4C File Offset: 0x00002C4C
		public virtual string GroupSelectionFormula
		{
			get
			{
				string text = this.RasDataDef.GroupFilter.ComputeText();
				return (text == null) ? string.Empty : text;
			}
			set
			{
				Filter filter = new FilterClass();
				filter.FreeEditingText = value;
				base.RasDocument.DataDefController.GroupFilterController.Modify(filter);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003C80 File Offset: 0x00002C80
		public virtual ParameterFieldDefinitions ParameterFields
		{
			get
			{
				if (this.m_rasParameters == null)
				{
					this.m_rasParameters = new FieldsClass();
					foreach (object obj in this.RasDataDef.ParameterFields)
					{
						Field field = (Field)obj;
						this.m_rasParameters.Add(field);
					}
					if (base.RasDocument is ReportClientDocumentWrapper)
					{
						Strings strings = base.RasDocument.QuerySubreportNames();
						foreach (object obj2 in strings)
						{
							string text = (string)obj2;
							Subreport subreport = base.RasDocument.get_Subreport(text);
							foreach (object obj3 in subreport.DataDefController.DataDefinition.ParameterFields)
							{
								Field field = (Field)obj3;
								this.m_rasParameters.Add(field);
							}
						}
					}
				}
				return (ParameterFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(ParameterFieldDefinitions), this.m_rasParameters);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00003E40 File Offset: 0x00002E40
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00003E70 File Offset: 0x00002E70
		public virtual string RecordSelectionFormula
		{
			get
			{
				string text = this.RasDataDef.RecordFilter.ComputeText();
				return (text == null) ? string.Empty : text;
			}
			set
			{
				Filter filter = new FilterClass();
				filter.FreeEditingText = value;
				base.RasDocument.DataDefController.RecordFilterController.Modify(filter);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00003EA4 File Offset: 0x00002EA4
		public virtual RunningTotalFieldDefinitions RunningTotalFields
		{
			get
			{
				return (RunningTotalFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(RunningTotalFieldDefinitions), this.RasDataDef.RunningTotalFields);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003EDC File Offset: 0x00002EDC
		public virtual SortFields SortFields
		{
			get
			{
				return (SortFields)base.EngineObjectFactory.GetEngineObject(typeof(SortFields), this.RasDataDef.Sorts);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00003F14 File Offset: 0x00002F14
		public virtual SQLExpressionFieldDefinitions SQLExpressionFields
		{
			get
			{
				if (this.m_SQLExpressionFields == null)
				{
					ISCRFields iscrfields = new FieldsClass();
					ISCRFields formulaFields = this.RasDataDef.FormulaFields;
					for (int i = 0; i < formulaFields.Count; i++)
					{
						ISCRFormulaField iscrformulaField = (ISCRFormulaField)formulaFields[i];
						if (iscrformulaField.Syntax == -1)
						{
							iscrfields.Add(iscrformulaField);
						}
					}
					this.m_SQLExpressionFields = (SQLExpressionFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(SQLExpressionFieldDefinitions), iscrfields);
				}
				return this.m_SQLExpressionFields;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003FB8 File Offset: 0x00002FB8
		public virtual SummaryFieldDefinitions SummaryFields
		{
			get
			{
				return (SummaryFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(SummaryFieldDefinitions), this.RasDataDef.SummaryFields);
			}
		}

		// Token: 0x0400001B RID: 27
		private Fields m_rasParameters = null;

		// Token: 0x0400001C RID: 28
		private FormulaFieldDefinitions m_FormulaFields = null;

		// Token: 0x0400001D RID: 29
		private SQLExpressionFieldDefinitions m_SQLExpressionFields = null;
	}
}
