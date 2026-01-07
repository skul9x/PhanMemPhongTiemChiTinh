using System;
using System.CodeDom;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.VSDesigner.CodeGen
{
	// Token: 0x0200000E RID: 14
	public class CachedReportClassWriter
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00004EA8 File Offset: 0x00003EA8
		public CachedReportClassWriter(string filePath)
		{
			this.m_filePath = filePath;
			this.m_sRptClassName = ReportCodeGenerator.MakeClassName(this.m_filePath);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Cached");
			stringBuilder.Append(this.m_sRptClassName);
			this.m_sCachedRptClassName = stringBuilder.ToString();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004F04 File Offset: 0x00003F04
		public CodeTypeDeclaration WriteClass()
		{
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration();
			codeTypeDeclaration.IsClass = true;
			codeTypeDeclaration.Name = this.m_sCachedRptClassName;
			codeTypeDeclaration.BaseTypes.Add("Component");
			codeTypeDeclaration.BaseTypes.Add("ICachedReport");
			CodeTypeOfExpression value = new CodeTypeOfExpression(new CodeTypeReference(typeof(ExportOptions)));
			CodePrimitiveExpression value2 = new CodePrimitiveExpression("report.bmp");
			CodeAttributeDeclaration codeAttributeDeclaration = new CodeAttributeDeclaration("System.Drawing.ToolboxBitmapAttribute", new CodeAttributeArgument[]
			{
				new CodeAttributeArgument(value),
				new CodeAttributeArgument(value2)
			});
			codeTypeDeclaration.CustomAttributes = new CodeAttributeDeclarationCollection(new CodeAttributeDeclaration[]
			{
				codeAttributeDeclaration
			});
			this.WriteMembersDecl(codeTypeDeclaration);
			this.WriteConstructor(codeTypeDeclaration);
			this.WriteProperties(codeTypeDeclaration);
			this.WriteMethods(codeTypeDeclaration);
			return codeTypeDeclaration;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004FDC File Offset: 0x00003FDC
		protected void WriteMembersDecl(CodeTypeDeclaration cls)
		{
			if (cls == null)
			{
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004FF8 File Offset: 0x00003FF8
		protected void WriteConstructor(CodeTypeDeclaration cls)
		{
			CodeConstructor codeConstructor = new CodeConstructor();
			codeConstructor.Attributes = MemberAttributes.Public;
			cls.Members.Add(codeConstructor);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00005025 File Offset: 0x00004025
		protected void WriteProperties(CodeTypeDeclaration cls)
		{
			this.Write_Prop_IsCacheable(cls);
			this.Write_Prop_ShareDBLogonInfo(cls);
			this.Write_Prop_CacheTimeOut(cls);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00005040 File Offset: 0x00004040
		protected void WriteMethods(CodeTypeDeclaration cls)
		{
			this.Write_Method_CreateReport(cls);
			this.Write_Method_GetCustomizedCacheKey(cls);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00005054 File Offset: 0x00004054
		protected void Write_Prop_IsCacheable(CodeTypeDeclaration cls)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = "IsCacheable";
			codeMemberProperty.Type = new CodeTypeReference(typeof(bool));
			codeMemberProperty.Attributes = MemberAttributes.Public;
			codeMemberProperty.ImplementationTypes.Add(typeof(ICachedReport));
			CodePrimitiveExpression expression = new CodePrimitiveExpression(true);
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			codeMemberProperty.SetStatements.Add(new CodeCommentStatement(string.Empty));
			ReportClassWriter.AddAttributesToProp(codeMemberProperty);
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000050F8 File Offset: 0x000040F8
		protected void Write_Prop_ShareDBLogonInfo(CodeTypeDeclaration cls)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = "ShareDBLogonInfo";
			codeMemberProperty.Type = new CodeTypeReference(typeof(bool));
			codeMemberProperty.Attributes = MemberAttributes.Public;
			codeMemberProperty.ImplementationTypes.Add(typeof(ICachedReport));
			CodePrimitiveExpression expression = new CodePrimitiveExpression(false);
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			codeMemberProperty.SetStatements.Add(new CodeCommentStatement(string.Empty));
			ReportClassWriter.AddAttributesToProp(codeMemberProperty);
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000519C File Offset: 0x0000419C
		protected void Write_Prop_CacheTimeOut(CodeTypeDeclaration cls)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = "CacheTimeOut";
			codeMemberProperty.Type = new CodeTypeReference(typeof(TimeSpan));
			codeMemberProperty.Attributes = MemberAttributes.Public;
			codeMemberProperty.ImplementationTypes.Add(typeof(ICachedReport));
			CodeFieldReferenceExpression expression = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("CachedReportConstants"), "DEFAULT_TIMEOUT");
			CodeMethodReturnStatement value = new CodeMethodReturnStatement(expression);
			codeMemberProperty.GetStatements.Add(value);
			codeMemberProperty.SetStatements.Add(new CodeCommentStatement(string.Empty));
			ReportClassWriter.AddAttributesToProp(codeMemberProperty);
			cls.Members.Add(codeMemberProperty);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00005248 File Offset: 0x00004248
		protected void Write_Method_CreateReport(CodeTypeDeclaration cls)
		{
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			codeMemberMethod.Name = "CreateReport";
			codeMemberMethod.Attributes = MemberAttributes.Public;
			codeMemberMethod.ReturnType = new CodeTypeReference(typeof(ReportDocument));
			codeMemberMethod.ImplementationTypes.Add(typeof(ICachedReport));
			CodeObjectCreateExpression initExpression = new CodeObjectCreateExpression(this.m_sRptClassName, new CodeExpression[0]);
			CodeVariableDeclarationStatement value = new CodeVariableDeclarationStatement(this.m_sRptClassName, "rpt", initExpression);
			codeMemberMethod.Statements.Add(value);
			CodeVariableReferenceExpression codeVariableReferenceExpression = new CodeVariableReferenceExpression("rpt");
			CodePropertyReferenceExpression left = new CodePropertyReferenceExpression(codeVariableReferenceExpression, "Site");
			CodePropertyReferenceExpression right = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "Site");
			CodeAssignStatement value2 = new CodeAssignStatement(left, right);
			codeMemberMethod.Statements.Add(value2);
			CodeMethodReturnStatement value3 = new CodeMethodReturnStatement(codeVariableReferenceExpression);
			codeMemberMethod.Statements.Add(value3);
			cls.Members.Add(codeMemberMethod);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005338 File Offset: 0x00004338
		protected void Write_Method_GetCustomizedCacheKey(CodeTypeDeclaration cls)
		{
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			codeMemberMethod.Name = "GetCustomizedCacheKey";
			codeMemberMethod.Attributes = MemberAttributes.Public;
			codeMemberMethod.ReturnType = new CodeTypeReference(typeof(string));
			codeMemberMethod.ImplementationTypes.Add(typeof(ICachedReport));
			codeMemberMethod.Parameters.AddRange(new CodeParameterDeclarationExpression[]
			{
				new CodeParameterDeclarationExpression("RequestContext", "request")
			});
			CodeVariableDeclarationStatement value = new CodeVariableDeclarationStatement("String", "key", new CodePrimitiveExpression(null));
			codeMemberMethod.Statements.Add(value);
			string[] array = new string[]
			{
				"// The following is the code used to generate the default",
				"// cache key for caching report jobs in the ASP.NET Cache.",
				"// Feel free to modify this code to suit your needs.",
				"// Returning key == null causes the default cache key to",
				"// be generated.",
				"",
				"key = RequestContext.BuildCompleteCacheKey(",
				"    request,",
				"    null,       // sReportFilename",
				"    this.GetType(),",
				"    this.ShareDBLogonInfo );"
			};
			for (int i = 0; i < array.Length; i++)
			{
				codeMemberMethod.Statements.Add(new CodeCommentStatement(array[i]));
			}
			CodeVariableReferenceExpression expression = new CodeVariableReferenceExpression("key");
			CodeMethodReturnStatement value2 = new CodeMethodReturnStatement(expression);
			codeMemberMethod.Statements.Add(value2);
			cls.Members.Add(codeMemberMethod);
		}

		// Token: 0x040000F7 RID: 247
		protected string m_filePath;

		// Token: 0x040000F8 RID: 248
		protected string m_sRptClassName;

		// Token: 0x040000F9 RID: 249
		protected string m_sCachedRptClassName;
	}
}
