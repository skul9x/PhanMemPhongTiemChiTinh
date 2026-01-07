using System;
using System.CodeDom;
using System.ComponentModel;
using System.IO;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.VSDesigner.CodeGen
{
	// Token: 0x0200000D RID: 13
	public class ReportClassWriter
	{
		// Token: 0x06000060 RID: 96 RVA: 0x000047C0 File Offset: 0x000037C0
		public ReportClassWriter(string filePath)
		{
			this.m_filePath = filePath;
			this.m_scrReport = new ReportDocument();
			this.m_scrReport.Load(this.m_filePath);
			this.m_sections = this.m_scrReport.ReportDefinition.Sections;
			this.m_parameters = this.m_scrReport.DataDefinition.ParameterFields;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004826 File Offset: 0x00003826
		public ReportClassWriter(string filePath, string resourceNamespace) : this(filePath)
		{
			this.m_resourceNamespace = resourceNamespace;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000483C File Offset: 0x0000383C
		public void Dispose()
		{
			if (this.m_scrReport != null)
			{
				this.m_scrReport.Dispose();
				this.m_scrReport = null;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000486C File Offset: 0x0000386C
		public CodeTypeDeclaration WriteClass()
		{
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration();
			codeTypeDeclaration.IsClass = true;
			codeTypeDeclaration.Name = ReportCodeGenerator.MakeClassName(this.m_filePath);
			codeTypeDeclaration.BaseTypes.Add("ReportClass");
			this.WriteMembersDecl(codeTypeDeclaration);
			this.WriteConstructor(codeTypeDeclaration);
			this.WriteMethods(codeTypeDeclaration);
			this.WriteProperties(codeTypeDeclaration);
			return codeTypeDeclaration;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000048D0 File Offset: 0x000038D0
		private CodeMemberField WriteOneMembersField(string type, string name, MemberAttributes attributes, CodeExpression initExpression)
		{
			return new CodeMemberField(type, name)
			{
				Attributes = attributes,
				InitExpression = initExpression
			};
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000048FC File Offset: 0x000038FC
		private void WriteMembersDecl(CodeTypeDeclaration cls)
		{
			if (cls == null)
			{
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004918 File Offset: 0x00003918
		protected virtual void WriteConstructor(CodeTypeDeclaration cls)
		{
			CodeConstructor codeConstructor = new CodeConstructor();
			codeConstructor.Attributes = MemberAttributes.Public;
			cls.Members.Add(codeConstructor);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004945 File Offset: 0x00003945
		private void WriteProperties(CodeTypeDeclaration cls)
		{
			this.Write_Prop_ResourceName(cls);
			this.Write_Prop_NewGenerator(cls);
			this.Write_Prop_FullResourceName(cls);
			this.Write_Prop_Sections(cls);
			this.Write_Prop_Parameters(cls);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004970 File Offset: 0x00003970
		private void WriteMethods(CodeTypeDeclaration cls)
		{
			if (cls == null)
			{
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000498C File Offset: 0x0000398C
		private void Write_Prop_Parameters(CodeTypeDeclaration cls)
		{
			int i = 0;
			int count = this.m_parameters.Count;
			while (i < count)
			{
				ParameterFieldDefinition parameterFieldDefinition = this.m_parameters[i];
				if (!parameterFieldDefinition.IsLinked())
				{
					this.Write_Prop_Parameter(cls, parameterFieldDefinition, i);
				}
				i++;
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000049DC File Offset: 0x000039DC
		private void Write_Prop_Parameter(CodeTypeDeclaration cls, ParameterFieldDefinition parameter, int paramNum)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = parameter.ParameterFieldName;
			if (parameter.ReportName != string.Empty)
			{
				codeMemberProperty.Name = parameter.ReportName + "_" + codeMemberProperty.Name;
			}
			codeMemberProperty.Name = ReportClassWriter.PARAMETER_PREFIX + ReportClassWriter.MakeLegalIdentifier(codeMemberProperty.Name);
			codeMemberProperty.Type = new CodeTypeReference(typeof(IParameterField));
			codeMemberProperty.Attributes = (MemberAttributes)24578;
			ReportClassWriter.AddAttributesToProp(codeMemberProperty);
			CodePropertyReferenceExpression targetObject = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "DataDefinition");
			CodePropertyReferenceExpression targetObject2 = new CodePropertyReferenceExpression(targetObject, "ParameterFields");
			CodeExpression[] indices = new CodeExpression[]
			{
				new CodePrimitiveExpression(paramNum)
			};
			CodeExpression expression = new CodeIndexerExpression(targetObject2, indices);
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004AE0 File Offset: 0x00003AE0
		public static void AddAttributesToProp(CodeMemberProperty prop)
		{
			CodePrimitiveExpression value = new CodePrimitiveExpression(false);
			CodeAttributeDeclaration codeAttributeDeclaration = new CodeAttributeDeclaration("Browsable", new CodeAttributeArgument[]
			{
				new CodeAttributeArgument(value)
			});
			CodeFieldReferenceExpression value2 = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeof(DesignerSerializationVisibility)), "Hidden");
			CodeAttributeDeclaration codeAttributeDeclaration2 = new CodeAttributeDeclaration("DesignerSerializationVisibilityAttribute", new CodeAttributeArgument[]
			{
				new CodeAttributeArgument(value2)
			});
			prop.CustomAttributes = new CodeAttributeDeclarationCollection(new CodeAttributeDeclaration[]
			{
				codeAttributeDeclaration,
				codeAttributeDeclaration2
			});
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004B74 File Offset: 0x00003B74
		internal static string MakeLegalIdentifier(string name)
		{
			StringBuilder stringBuilder = new StringBuilder(name);
			stringBuilder = stringBuilder.Replace(' ', '_');
			stringBuilder = stringBuilder.Replace('-', '_');
			int length = stringBuilder.Length;
			for (int i = length - 1; i >= 0; i--)
			{
				char c = stringBuilder[i];
				if (!char.IsLetterOrDigit(c) && !c.Equals('_'))
				{
					stringBuilder = stringBuilder.Remove(i, 1);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004BFC File Offset: 0x00003BFC
		private void Write_Prop_Section(CodeTypeDeclaration cls, Section sect, int iSectNum)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = sect.Name;
			codeMemberProperty.Type = new CodeTypeReference(typeof(Section));
			codeMemberProperty.Attributes = (MemberAttributes)24578;
			ReportClassWriter.AddAttributesToProp(codeMemberProperty);
			CodePropertyReferenceExpression targetObject = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "ReportDefinition");
			CodePropertyReferenceExpression targetObject2 = new CodePropertyReferenceExpression(targetObject, "Sections");
			CodeExpression[] indices = new CodeExpression[]
			{
				new CodePrimitiveExpression(iSectNum)
			};
			CodeExpression expression = new CodeIndexerExpression(targetObject2, indices);
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004CAC File Offset: 0x00003CAC
		private void Write_Prop_Sections(CodeTypeDeclaration cls)
		{
			int i = 0;
			int count = this.m_sections.Count;
			while (i < count)
			{
				Section sect = this.m_sections[i];
				this.Write_Prop_Section(cls, sect, i);
				i++;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004CF0 File Offset: 0x00003CF0
		private void Write_Prop_ResourceName(CodeTypeDeclaration cls)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = "ResourceName";
			codeMemberProperty.Type = new CodeTypeReference(typeof(string));
			codeMemberProperty.Attributes = (MemberAttributes)24580;
			string fileName = Path.GetFileName(this.m_filePath);
			CodePrimitiveExpression expression = new CodePrimitiveExpression(fileName);
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			codeMemberProperty.SetStatements.Add(new CodeCommentStatement("Do nothing"));
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004D7C File Offset: 0x00003D7C
		private void Write_Prop_NewGenerator(CodeTypeDeclaration cls)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = "NewGenerator";
			codeMemberProperty.Type = new CodeTypeReference(typeof(bool));
			codeMemberProperty.Attributes = (MemberAttributes)24580;
			CodePrimitiveExpression expression = new CodePrimitiveExpression(true);
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			codeMemberProperty.SetStatements.Add(new CodeCommentStatement("Do nothing"));
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004E04 File Offset: 0x00003E04
		private void Write_Prop_FullResourceName(CodeTypeDeclaration cls)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = "FullResourceName";
			codeMemberProperty.Type = new CodeTypeReference(typeof(string));
			codeMemberProperty.Attributes = (MemberAttributes)24580;
			string fileName = Path.GetFileName(this.m_filePath);
			CodePrimitiveExpression expression = new CodePrimitiveExpression(this.m_resourceNamespace + fileName);
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			codeMemberProperty.SetStatements.Add(new CodeCommentStatement("Do nothing"));
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x040000F1 RID: 241
		protected string m_filePath;

		// Token: 0x040000F2 RID: 242
		protected ReportDocument m_scrReport;

		// Token: 0x040000F3 RID: 243
		protected Sections m_sections;

		// Token: 0x040000F4 RID: 244
		protected ParameterFieldDefinitions m_parameters;

		// Token: 0x040000F5 RID: 245
		private static readonly string PARAMETER_PREFIX = "Parameter_";

		// Token: 0x040000F6 RID: 246
		protected string m_resourceNamespace;
	}
}
