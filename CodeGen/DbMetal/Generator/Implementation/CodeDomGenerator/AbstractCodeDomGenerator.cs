using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text;
using DbLinq.Schema.Dbml;
using Microsoft.CSharp;
using Microsoft.VisualBasic;

namespace DbMetal.Generator.Implementation.CodeDomGenerator
{
	// Token: 0x02000013 RID: 19
	public abstract class AbstractCodeDomGenerator : ICodeGenerator
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000A9 RID: 169
		public abstract string LanguageCode { get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000AA RID: 170
		public abstract string Extension { get; }

		// Token: 0x060000AB RID: 171
		public abstract void Write(TextWriter textWriter, Database dbSchema, GenerationContext context);

		// Token: 0x060000AC RID: 172
		public abstract void Write(Database dbSchema, GenerationContext context);

		// Token: 0x060000AD RID: 173 RVA: 0x00009260 File Offset: 0x00007460
		public void GenerateCSharp(Database database, string filename)
		{
			using (Stream stream = File.Open(filename, FileMode.Create))
			{
				using (StreamWriter streamWriter = new StreamWriter(stream))
				{
					new CSharpCodeProvider().CreateGenerator(streamWriter).GenerateCodeFromNamespace(this.GenerateCodeDomModel(database), streamWriter, new CodeGeneratorOptions
					{
						BracingStyle = "C"
					});
				}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000092F0 File Offset: 0x000074F0
		public void GenerateVisualBasic(Database database, string filename)
		{
			using (Stream stream = File.Open(filename, FileMode.Create))
			{
				using (StreamWriter streamWriter = new StreamWriter(stream))
				{
					new VBCodeProvider().CreateGenerator(streamWriter).GenerateCodeFromNamespace(this.GenerateCodeDomModel(database), streamWriter, new CodeGeneratorOptions
					{
						BracingStyle = "C"
					});
				}
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00009380 File Offset: 0x00007580
		protected virtual CodeNamespace GenerateCodeDomModel(Database database)
		{
			CodeNamespace codeNamespace = new CodeNamespace(database.ContextNamespace);
			codeNamespace.Imports.Add(new CodeNamespaceImport("System"));
			codeNamespace.Imports.Add(new CodeNamespaceImport("System.ComponentModel"));
			codeNamespace.Imports.Add(new CodeNamespaceImport("System.Data"));
			codeNamespace.Imports.Add(new CodeNamespaceImport("System.Data.Linq.Mapping"));
			codeNamespace.Imports.Add(new CodeNamespaceImport("System.Diagnostics"));
			codeNamespace.Imports.Add(new CodeNamespaceImport("DbLinq.Linq"));
			codeNamespace.Imports.Add(new CodeNamespaceImport("DbLinq.Linq.Mapping"));
			codeNamespace.Comments.Add(new CodeCommentStatement(this.GenerateCommentBanner(database)));
			codeNamespace.Types.Add(this.GenerateContextClass(database));
			foreach (Table table in database.Tables)
			{
				codeNamespace.Types.Add(this.GenerateTableClass(table));
			}
			return codeNamespace;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000094C0 File Offset: 0x000076C0
		protected virtual string GenerateCommentBanner(Database database)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n  ____  _     __  __      _        _ \r\n |  _ \\| |__ |  \\/  | ___| |_ __ _| |\r\n | | | | '_ \\| |\\/| |/ _ \\ __/ _` | |\r\n | |_| | |_) | |  | |  __/ || (_| | |\r\n |____/|_.__/|_|  |_|\\___|\\__\\__,_|_|\r\n\r\n");
			stringBuilder.AppendLine(string.Format(" Auto-generated from {0} on {1}.", database.Name, DateTime.Now));
			stringBuilder.AppendLine(" Please visit http://linq.to/db for more information.");
			return stringBuilder.ToString();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00009518 File Offset: 0x00007718
		protected virtual CodeTypeDeclaration GenerateContextClass(Database database)
		{
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration
			{
				IsClass = true,
				IsPartial = true,
				Name = database.Class,
				TypeAttributes = TypeAttributes.Public
			};
			if (database.BaseType != null)
			{
				codeTypeDeclaration.BaseTypes.Add(database.BaseType);
			}
			else
			{
				codeTypeDeclaration.BaseTypes.Add(string.Format("DbLinq.{0}.{0}DataContext", database.Provider));
			}
			codeTypeDeclaration.Members.Add(new CodeSnippetTypeMember("\tpartial void OnCreated();"));
			CodeConstructor codeConstructor = new CodeConstructor
			{
				Attributes = MemberAttributes.Public,
				Parameters = 
				{
					new CodeParameterDeclarationExpression("IDbConnection", "connection")
				}
			};
			codeConstructor.BaseConstructorArgs.Add(new CodeArgumentReferenceExpression("connection"));
			codeConstructor.Statements.Add(new CodeExpressionStatement(new CodeMethodInvokeExpression(this.thisReference, "OnCreated", new CodeExpression[0])));
			codeTypeDeclaration.Members.Add(codeConstructor);
			foreach (Table table in database.Tables)
			{
				CodeTypeReference codeTypeReference = new CodeTypeReference(table.Member);
				CodeMemberProperty codeMemberProperty = new CodeMemberProperty
				{
					Type = new CodeTypeReference("Table", new CodeTypeReference[]
					{
						codeTypeReference
					}),
					Name = table.Member,
					Attributes = (MemberAttributes)24578
				};
				codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(new CodeMethodInvokeExpression(new CodeMethodReferenceExpression(this.thisReference, "GetTable", new CodeTypeReference[]
				{
					codeTypeReference
				}), new CodeExpression[0])));
				codeTypeDeclaration.Members.Add(codeMemberProperty);
			}
			return codeTypeDeclaration;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00009724 File Offset: 0x00007924
		protected virtual CodeTypeDeclaration GenerateTableClass(Table table)
		{
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration
			{
				IsClass = true,
				IsPartial = true,
				Name = table.Member,
				TypeAttributes = TypeAttributes.Public
			};
			codeTypeDeclaration.CustomAttributes.Add(new CodeAttributeDeclaration("Table", new CodeAttributeArgument[]
			{
				new CodeAttributeArgument("Name", new CodePrimitiveExpression(table.Name))
			}));
			CodeConstructor codeConstructor = new CodeConstructor
			{
				Attributes = MemberAttributes.Public
			};
			codeConstructor.Statements.Add(new CodeExpressionStatement(new CodeMethodInvokeExpression(this.thisReference, "OnCreated", new CodeExpression[0])));
			codeTypeDeclaration.Members.Add(codeConstructor);
			codeTypeDeclaration.BaseTypes.Add(typeof(INotifyPropertyChanged));
			CodeMemberEvent codeMemberEvent = new CodeMemberEvent
			{
				Type = new CodeTypeReference(typeof(PropertyChangedEventHandler)),
				Name = "PropertyChanged",
				Attributes = MemberAttributes.Public
			};
			codeTypeDeclaration.Members.Add(codeMemberEvent);
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod
			{
				Attributes = MemberAttributes.Family,
				Name = "SendPropertyChanged",
				Parameters = 
				{
					new CodeParameterDeclarationExpression(typeof(string), "propertyName")
				}
			};
			codeMemberMethod.Statements.Add(new CodeConditionStatement(new CodeSnippetExpression(codeMemberEvent.Name + " != null"), new CodeStatement[]
			{
				new CodeExpressionStatement(new CodeMethodInvokeExpression(new CodeMethodReferenceExpression(this.thisReference, codeMemberEvent.Name), new CodeExpression[]
				{
					this.thisReference,
					new CodeObjectCreateExpression(typeof(PropertyChangedEventArgs), new CodeExpression[]
					{
						new CodeArgumentReferenceExpression("propertyName")
					})
				}))
			}));
			codeTypeDeclaration.Members.Add(codeMemberMethod);
			codeTypeDeclaration.Members.Add(new CodeSnippetTypeMember("\tpartial void OnCreated();"));
			foreach (Column column in table.Type.Columns)
			{
				CodeTypeReference type = new CodeTypeReference(column.Type);
				string text = column.Member ?? column.Name;
				CodeMemberField codeMemberField = new CodeMemberField(type, "_" + text);
				if (column.IsDbGenerated)
				{
					codeMemberField.CustomAttributes.Add(new CodeAttributeDeclaration("AutoGenId"));
				}
				codeTypeDeclaration.Members.Add(codeMemberField);
				CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), codeMemberField.Name);
				string text2 = string.Format("On{0}Changing", text);
				codeTypeDeclaration.Members.Add(new CodeSnippetTypeMember(string.Format("\tpartial void {0}({1} instance);", text2, column.Type)));
				string text3 = string.Format("On{0}Changed", text);
				codeTypeDeclaration.Members.Add(new CodeSnippetTypeMember(string.Format("\tpartial void {0}();", text3)));
				CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
				codeMemberProperty.Type = type;
				codeMemberProperty.Name = text;
				codeMemberProperty.Attributes = (MemberAttributes)24578;
				codeMemberProperty.CustomAttributes.Add(new CodeAttributeDeclaration("Column", new CodeAttributeArgument[]
				{
					new CodeAttributeArgument("Storage", new CodePrimitiveExpression(column.Storage)),
					new CodeAttributeArgument("Name", new CodePrimitiveExpression(column.Name)),
					new CodeAttributeArgument("DbType", new CodePrimitiveExpression(column.DbType)),
					new CodeAttributeArgument("CanBeNull", new CodePrimitiveExpression(column.CanBeNull))
				}));
				codeMemberProperty.CustomAttributes.Add(new CodeAttributeDeclaration("DebuggerNonUserCode"));
				codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(codeFieldReferenceExpression));
				codeMemberProperty.SetStatements.Add(new CodeConditionStatement(new CodeSnippetExpression(codeMemberField.Name + " != value"), new CodeStatement[]
				{
					new CodeExpressionStatement(new CodeMethodInvokeExpression(this.thisReference, text2, new CodeExpression[]
					{
						new CodePropertySetValueReferenceExpression()
					})),
					new CodeAssignStatement(codeFieldReferenceExpression, new CodePropertySetValueReferenceExpression()),
					new CodeExpressionStatement(new CodeMethodInvokeExpression(this.thisReference, codeMemberMethod.Name, new CodeExpression[]
					{
						new CodePrimitiveExpression(codeMemberProperty.Name)
					})),
					new CodeExpressionStatement(new CodeMethodInvokeExpression(this.thisReference, text3, new CodeExpression[0]))
				}));
				codeTypeDeclaration.Members.Add(codeMemberProperty);
			}
			return codeTypeDeclaration;
		}

		// Token: 0x04000035 RID: 53
		private CodeThisReferenceExpression thisReference = new CodeThisReferenceExpression();
	}
}
