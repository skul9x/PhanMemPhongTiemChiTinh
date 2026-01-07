using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using CommonLibrary;
using DbLinq.Factory;
using DbLinq.Linq;
using DbLinq.Linq.Mapping;
using DbLinq.Logging;
using DbLinq.Schema.Dbml;
using DbLinq.Util;
using DbLinq.Vendor;
using DbMetal.Generator.EntityInterface;

namespace DbMetal.Generator.Implementation.CodeTextGenerator
{
	// Token: 0x02000007 RID: 7
	public abstract class CodeGenerator : ICodeGenerator
	{
		// Token: 0x06000013 RID: 19 RVA: 0x000022B0 File Offset: 0x000004B0
		protected virtual bool WriteDataContextCtor(CodeWriter writer, Database schema, Type contextBaseType, ParameterDefinition[] parameters, string[] baseCallParameterNames, Type[] baseCallParameterTypes, GenerationContext context)
		{
			if (contextBaseType != null)
			{
				ConstructorInfo constructor = contextBaseType.GetConstructor(baseCallParameterTypes);
				if (constructor == null)
				{
					return false;
				}
			}
			using (writer.WriteCtor(SpecificationDefinition.Public, "CMIS", parameters, baseCallParameterNames))
			{
			}
			writer.WriteLine();
			return true;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002324 File Offset: 0x00000524
		protected virtual void WriteDataContextCtors(CodeWriter writer, Database schema, Type contextBaseType, GenerationContext context)
		{
			if (!this.WriteDataContextCtor(writer, schema, contextBaseType, new ParameterDefinition[]
			{
				new ParameterDefinition
				{
					Name = "connection",
					Type = typeof(IDbConnection)
				}
			}, new string[]
			{
				"connection"
			}, new Type[]
			{
				typeof(IDbConnection)
			}, context))
			{
				this.WriteDataContextCtor(writer, schema, contextBaseType, new ParameterDefinition[]
				{
					new ParameterDefinition
					{
						Name = "connection",
						Type = typeof(IDbConnection)
					}
				}, new string[]
				{
					"connection",
					writer.GetNewExpression(writer.GetMethodCallExpression(context.SchemaLoader.Vendor.GetType().FullName, new string[0]))
				}, new Type[]
				{
					typeof(IDbConnection),
					typeof(IVendor)
				}, context);
			}
			this.WriteDataContextCtor(writer, schema, contextBaseType, new ParameterDefinition[]
			{
				new ParameterDefinition
				{
					Name = "connection",
					Type = typeof(IDbConnection)
				},
				new ParameterDefinition
				{
					Name = "vendor",
					Type = typeof(IVendor)
				}
			}, new string[]
			{
				"connection",
				"vendor"
			}, new Type[]
			{
				typeof(IDbConnection),
				typeof(IVendor)
			}, context);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21
		public abstract string LanguageCode { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22
		public abstract string Extension { get; }

		// Token: 0x06000017 RID: 23
		protected abstract CodeWriter CreateCodeWriter(TextWriter textWriter);

		// Token: 0x06000018 RID: 24 RVA: 0x000024F0 File Offset: 0x000006F0
		public void Write(Database dbSchema, GenerationContext context)
		{
			if (dbSchema == null || dbSchema.Tables == null)
			{
				this.Logger.Write(3, "CodeGenAll ERROR: incomplete dbSchema, cannot start generating code");
			}
			else
			{
				context["namespace"] = (string.IsNullOrEmpty(context.Parameters.Namespace) ? dbSchema.ContextNamespace : context.Parameters.Namespace);
				context["database"] = dbSchema.Name;
				context["generationTime"] = DateTime.Now.ToString("u");
				context["class"] = dbSchema.Class;
				this.WriteClasses(dbSchema, context);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000025A8 File Offset: 0x000007A8
		public void Write(TextWriter textWriter, Database dbSchema, GenerationContext context)
		{
			if (dbSchema == null || dbSchema.Tables == null)
			{
				this.Logger.Write(3, "CodeGenAll ERROR: incomplete dbSchema, cannot start generating code");
			}
			else
			{
				context["namespace"] = (string.IsNullOrEmpty(context.Parameters.Namespace) ? dbSchema.ContextNamespace : context.Parameters.Namespace);
				context["database"] = dbSchema.Name;
				context["generationTime"] = DateTime.Now.ToString("u");
				context["class"] = dbSchema.Class;
				using (CodeWriter codeWriter = this.CreateCodeWriter(textWriter))
				{
					this.WriteBannerInfor(codeWriter, context);
					this.WriteUsingsInfor(codeWriter, context);
					string text = context.Parameters.Namespace;
					if (string.IsNullOrEmpty(text))
					{
						text = dbSchema.ContextNamespace;
					}
					string text2 = context.Parameters.Namespace;
					if (string.IsNullOrEmpty(text2))
					{
						text2 = dbSchema.EntityNamespace;
					}
					if (text == text2)
					{
						using (this.WriteNamespace(codeWriter, "VietBaIT.List.Objects.ObjectController"))
						{
							this.WriteDataContext(codeWriter, dbSchema, context);
							this.WriteClasses(codeWriter, dbSchema, context);
						}
					}
					else
					{
						using (this.WriteNamespace(codeWriter, "VietBaIT.List.Objects.ObjectInfor"))
						{
							this.WriteDataContext(codeWriter, dbSchema, context);
						}
						using (this.WriteNamespace(codeWriter, text2))
						{
							this.WriteClasses(codeWriter, dbSchema, context);
						}
					}
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000027A0 File Offset: 0x000009A0
		private void WriteBannerController(CodeWriter writer, GenerationContext context)
		{
			using (writer.WriteRegion(context.Evaluate("HIS object controller classes for HIS database on ${generationTime}")))
			{
				writer.WriteCommentLines("**********************************************************************");
				writer.WriteCommentLines("Autogenerated Code by CuongDV                                        ");
				writer.WriteCommentLines("yourfriend20030@yahoo,gmail.com");
				writer.WriteCommentLines("Please contact with author to know more information!      |");
				writer.WriteCommentLines("**********************************************************************");
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002824 File Offset: 0x00000A24
		private void WriteBannerInfor(CodeWriter writer, GenerationContext context)
		{
			using (writer.WriteRegion(context.Evaluate("HIS object Infor classes for HIS database on ${generationTime}")))
			{
				writer.WriteCommentLines("**********************************************************************");
				writer.WriteCommentLines("Autogenerated Code by CuongDV                                        ");
				writer.WriteCommentLines("yourfriend20030@yahoo,gmail.com");
				writer.WriteCommentLines("Please contact with author to know more information!      |");
				writer.WriteCommentLines("**********************************************************************");
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000028A8 File Offset: 0x00000AA8
		private void WriteUsingsController(CodeWriter writer, GenerationContext context)
		{
			writer.WriteUsingNamespace("System");
			writer.WriteUsingNamespace("System.Collections.Generic");
			writer.WriteUsingNamespace("using VietBaIT.CommonLibrary");
			writer.WriteUsingNamespace("DataAccessLayer.DAL");
			writer.WriteUsingNamespace("System.Data");
			writer.WriteUsingNamespace("VietBaIT.List.Objects.ObjectInfor");
			writer.WriteLine();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002905 File Offset: 0x00000B05
		private void WriteUsingsInfor(CodeWriter writer, GenerationContext context)
		{
			writer.WriteUsingNamespace("System");
			writer.WriteLine();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000291C File Offset: 0x00000B1C
		private IDisposable WriteNamespace(CodeWriter writer, string nameSpace)
		{
			IDisposable result;
			if (!string.IsNullOrEmpty(nameSpace))
			{
				result = writer.WriteNamespace(nameSpace);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002944 File Offset: 0x00000B44
		private void WriteDataContext(CodeWriter writer, Database schema, GenerationContext context)
		{
			if (schema.Tables.Count == 0)
			{
				writer.WriteCommentLine("L69 no tables found");
			}
			else
			{
				string text = schema.BaseType;
				Type type = TypeLoader.Load(text);
				if (string.IsNullOrEmpty(text))
				{
					type = typeof(DataContext);
					text = type.FullName;
				}
				SpecificationDefinition specificationDefinition = SpecificationDefinition.Partial;
				if (schema.AccessModifierSpecified)
				{
					specificationDefinition |= this.GetSpecificationDefinition(schema.AccessModifier);
				}
				else
				{
					specificationDefinition = specificationDefinition;
				}
				if (schema.ModifierSpecified)
				{
					specificationDefinition |= this.GetSpecificationDefinition(schema.Modifier);
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000029E8 File Offset: 0x00000BE8
		private void WriteDataContextTables(CodeWriter writer, Database schema, GenerationContext context)
		{
			foreach (Table table in schema.Tables)
			{
				this.WriteDataContextTable(writer, table);
			}
			writer.WriteLine();
		}

		// Token: 0x06000021 RID: 33
		protected abstract void WriteDataContextTable(CodeWriter writer, Table table);

		// Token: 0x06000022 RID: 34 RVA: 0x00002A4C File Offset: 0x00000C4C
		protected virtual Type GetType(string literalType, bool canBeNull)
		{
			bool flag = literalType.EndsWith("?");
			if (flag)
			{
				literalType = literalType.Substring(0, literalType.Length - 1);
			}
			bool flag2 = literalType.EndsWith("[]");
			if (flag2)
			{
				literalType = literalType.Substring(0, literalType.Length - 2);
			}
			Type type = this.GetSimpleType(literalType);
			Type result;
			if (type == null)
			{
				result = type;
			}
			else
			{
				if (flag2)
				{
					type = type.MakeArrayType();
				}
				if (flag)
				{
					type = typeof(Nullable<>).MakeGenericType(new Type[]
					{
						type
					});
				}
				else if (canBeNull)
				{
					if (type.IsValueType)
					{
						type = typeof(Nullable<>).MakeGenericType(new Type[]
						{
							type
						});
					}
				}
				result = type;
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B3C File Offset: 0x00000D3C
		private Type GetSimpleType(string literalType)
		{
			switch (literalType)
			{
			case "string":
				return typeof(string);
			case "long":
				return typeof(long);
			case "short":
				return typeof(short);
			case "int":
				return typeof(int);
			case "char":
				return typeof(char);
			case "byte":
				return typeof(byte);
			case "float":
				return typeof(float);
			case "double":
				return typeof(double);
			case "decimal":
				return typeof(decimal);
			case "bool":
				return typeof(bool);
			case "DateTime":
				return typeof(DateTime);
			case "object":
				return typeof(object);
			case "System.Data.DataSet":
				return typeof(DataSet);
			}
			return Type.GetType(literalType);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002D1C File Offset: 0x00000F1C
		protected string GetAttributeShortName<T>() where T : Attribute
		{
			string text = typeof(T).Name;
			string text2 = "Attribute";
			if (text.EndsWith(text2))
			{
				text = text.Substring(0, text.Length - text2.Length);
			}
			return text;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002D68 File Offset: 0x00000F68
		protected AttributeDefinition NewAttributeDefinition<T>() where T : Attribute
		{
			return new AttributeDefinition(this.GetAttributeShortName<T>());
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002D88 File Offset: 0x00000F88
		protected IDisposable WriteAttributes(CodeWriter writer, params AttributeDefinition[] definitions)
		{
			CodeGenerator.MassDisposer massDisposer = new CodeGenerator.MassDisposer();
			foreach (AttributeDefinition attributeDefinition in definitions)
			{
				massDisposer.Disposables.Add(writer.WriteAttribute(attributeDefinition));
			}
			return massDisposer;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002DD4 File Offset: 0x00000FD4
		protected IDisposable WriteAttributes(CodeWriter writer, params string[] definitions)
		{
			List<AttributeDefinition> list = new List<AttributeDefinition>();
			foreach (string name in definitions)
			{
				list.Add(new AttributeDefinition(name));
			}
			return this.WriteAttributes(writer, list.ToArray());
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002E28 File Offset: 0x00001028
		protected virtual SpecificationDefinition GetSpecificationDefinition(AccessModifier accessModifier)
		{
			SpecificationDefinition result;
			switch (accessModifier)
			{
			case 0:
				result = SpecificationDefinition.Public;
				break;
			case 1:
				result = SpecificationDefinition.Internal;
				break;
			case 2:
				result = SpecificationDefinition.Protected;
				break;
			case 3:
				result = (SpecificationDefinition.Protected | SpecificationDefinition.Internal);
				break;
			case 4:
				result = SpecificationDefinition.Private;
				break;
			default:
				throw new ArgumentOutOfRangeException("accessModifier");
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002E74 File Offset: 0x00001074
		protected virtual SpecificationDefinition GetSpecificationDefinition(ClassModifier classModifier)
		{
			SpecificationDefinition result;
			switch (classModifier)
			{
			case 0:
				result = SpecificationDefinition.Sealed;
				break;
			case 1:
				result = SpecificationDefinition.Abstract;
				break;
			default:
				throw new ArgumentOutOfRangeException("classModifier");
			}
			return result;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002EB0 File Offset: 0x000010B0
		protected virtual SpecificationDefinition GetSpecificationDefinition(MemberModifier memberModifier)
		{
			SpecificationDefinition result;
			switch (memberModifier)
			{
			case 0:
				result = SpecificationDefinition.Virtual;
				break;
			case 1:
				result = SpecificationDefinition.Override;
				break;
			case 2:
				result = SpecificationDefinition.New;
				break;
			case 3:
				result = (SpecificationDefinition.Virtual | SpecificationDefinition.New);
				break;
			default:
				throw new ArgumentOutOfRangeException("memberModifier");
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002F34 File Offset: 0x00001134
		protected virtual void WriteCustomTypes(CodeWriter writer, Table table, Database schema, GenerationContext context)
		{
			foreach (Column column in table.Type.Columns)
			{
				INamedType namedType = column.ExtendedType;
				EnumType enumType = namedType as EnumType;
				if (enumType != null)
				{
					context.ExtendedTypes[column] = new GenerationContext.ExtendedTypeAndName
					{
						Type = column.ExtendedType,
						Table = table
					};
				}
			}
			List<string> list = new List<string>();
			foreach (KeyValuePair<Column, GenerationContext.ExtendedTypeAndName> keyValuePair in context.ExtendedTypes)
			{
				if (keyValuePair.Value.Table == table)
				{
					if (string.IsNullOrEmpty(keyValuePair.Value.Type.Name))
					{
						string name = keyValuePair.Key.Member + "Type";
						for (;;)
						{
							if ((from t in context.ExtendedTypes.Values
							where t.Type.Name == name
							select t).FirstOrDefault<GenerationContext.ExtendedTypeAndName>() == null)
							{
								break;
							}
							name = keyValuePair.Value.Table.Type.Name + name;
						}
						keyValuePair.Value.Type.Name = name;
					}
					list.Add(keyValuePair.Value.Type.Name);
				}
			}
			if (list.Count > 0)
			{
				using (writer.WriteRegion(string.Format("Custom type definition for {0}", string.Join(", ", list.ToArray()))))
				{
					foreach (KeyValuePair<Column, GenerationContext.ExtendedTypeAndName> keyValuePair in context.ExtendedTypes)
					{
						if (keyValuePair.Value.Table == table)
						{
							INamedType namedType = keyValuePair.Value.Type;
							EnumType enumType2 = namedType as EnumType;
							if (enumType2 != null)
							{
								writer.WriteEnum(this.GetSpecificationDefinition(keyValuePair.Key.AccessModifier), enumType2.Name, enumType2);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003274 File Offset: 0x00001474
		protected virtual void WriteDataContextProcedures(CodeWriter writer, Database schema, GenerationContext context)
		{
			foreach (Function procedure in schema.Functions)
			{
				this.WriteDataContextProcedure(writer, procedure, context);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000032D4 File Offset: 0x000014D4
		private void WriteDataContextProcedure(CodeWriter writer, Function procedure, GenerationContext context)
		{
			if (procedure == null || procedure.Name == null)
			{
				this.Logger.Write(3, "CodeGenStoredProc: Error L33 Invalid storedProcedure object");
				writer.WriteCommentLine("error L33 Invalid storedProcedure object");
			}
			else
			{
				AttributeDefinition attributeDefinition = this.NewAttributeDefinition<FunctionAttribute>();
				attributeDefinition["Name"] = procedure.Name;
				attributeDefinition["IsComposable"] = procedure.IsComposable;
				SpecificationDefinition specificationDefinition;
				if (procedure.AccessModifierSpecified)
				{
					specificationDefinition = this.GetSpecificationDefinition(procedure.AccessModifier);
				}
				else
				{
					specificationDefinition = SpecificationDefinition.Public;
				}
				if (procedure.ModifierSpecified)
				{
					specificationDefinition |= this.GetSpecificationDefinition(procedure.Modifier);
				}
				using (writer.WriteAttribute(attributeDefinition))
				{
					using (writer.WriteMethod(specificationDefinition, this.GetProcedureName(procedure), this.GetProcedureType(procedure), this.GetProcedureParameters(procedure)))
					{
						string result = this.WriteProcedureBodyMethodCall(writer, procedure, context);
						this.WriteProcedureBodyOutParameters(writer, procedure, result, context);
						this.WriteProcedureBodyReturnValue(writer, procedure, result, context);
					}
				}
				writer.WriteLine();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000341C File Offset: 0x0000161C
		protected virtual void WriteProcedureBodyReturnValue(CodeWriter writer, Function procedure, string result, GenerationContext context)
		{
			Type procedureType = this.GetProcedureType(procedure);
			if (procedureType != null)
			{
				writer.WriteLine(writer.GetReturnStatement(writer.GetCastExpression(writer.GetMemberExpression(result, "ReturnValue"), writer.GetLiteralType(procedureType), true)));
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003464 File Offset: 0x00001664
		protected virtual void WriteProcedureBodyOutParameters(CodeWriter writer, Function procedure, string result, GenerationContext context)
		{
			int num = 0;
			foreach (Parameter parameter in procedure.Parameters)
			{
				if (parameter.DirectionOut)
				{
					this.WriteProcedureBodyOutParameter(writer, parameter, result, num, context);
				}
				num++;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000034D8 File Offset: 0x000016D8
		protected virtual void WriteProcedureBodyOutParameter(CodeWriter writer, Parameter parameter, string result, int parameterIndex, GenerationContext context)
		{
			string methodCallExpression = writer.GetMethodCallExpression(writer.GetMemberExpression(result, "GetParameterValue"), new string[]
			{
				parameterIndex.ToString()
			});
			string castExpression = writer.GetCastExpression(methodCallExpression, parameter.Type, true);
			writer.WriteLine(writer.GetStatement(writer.GetAssignmentExpression(parameter.Name, castExpression)));
		}

		// Token: 0x06000031 RID: 49
		protected abstract string WriteProcedureBodyMethodCall(CodeWriter writer, Function procedure, GenerationContext context);

		// Token: 0x06000032 RID: 50 RVA: 0x00003534 File Offset: 0x00001734
		protected virtual string GetProcedureName(Function procedure)
		{
			return procedure.Method ?? procedure.Name;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003558 File Offset: 0x00001758
		protected virtual Type GetProcedureType(Function procedure)
		{
			Type result = null;
			if (procedure.Return != null)
			{
				result = this.GetType(procedure.Return.Type, false);
			}
			bool flag = procedure.ElementType == null && procedure.BodyContainsSelectStatement && !procedure.IsComposable;
			if (flag)
			{
				result = typeof(DataSet);
			}
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000035C4 File Offset: 0x000017C4
		protected virtual ParameterDefinition[] GetProcedureParameters(Function procedure)
		{
			List<ParameterDefinition> list = new List<ParameterDefinition>();
			foreach (Parameter parameter in procedure.Parameters)
			{
				list.Add(this.GetProcedureParameter(parameter));
			}
			return list.ToArray();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003638 File Offset: 0x00001838
		protected virtual ParameterDefinition GetProcedureParameter(Parameter parameter)
		{
			ParameterDefinition parameterDefinition = new ParameterDefinition();
			parameterDefinition.Name = parameter.Name;
			parameterDefinition.Type = this.GetType(parameter.Type, false);
			switch (parameter.Direction)
			{
			case 0:
				parameterDefinition.SpecificationDefinition |= SpecificationDefinition.In;
				break;
			case 1:
				parameterDefinition.SpecificationDefinition |= SpecificationDefinition.Out;
				break;
			case 2:
				parameterDefinition.SpecificationDefinition |= SpecificationDefinition.Ref;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			parameterDefinition.Attribute = this.NewAttributeDefinition<ParameterAttribute>();
			parameterDefinition.Attribute["Name"] = parameter.Name;
			parameterDefinition.Attribute["DbType"] = parameter.DbType;
			return parameterDefinition;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00003700 File Offset: 0x00001900
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003717 File Offset: 0x00001917
		public ILogger Logger { get; set; }

		// Token: 0x06000038 RID: 56 RVA: 0x00003720 File Offset: 0x00001920
		public CodeGenerator()
		{
			this.Logger = ObjectFactory.Get<ILogger>();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003737 File Offset: 0x00001937
		protected virtual void WriteClasses(TextWriter txtwriter, Database schema, GenerationContext context)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000373C File Offset: 0x0000193C
		private string TrimTableName(string OriginalTableName)
		{
			string[] array = new string[]
			{
				"L_",
				"S_",
				"tbl_"
			};
			foreach (string oldValue in array)
			{
				OriginalTableName = OriginalTableName.Replace(oldValue, "");
			}
			return OriginalTableName;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000037A4 File Offset: 0x000019A4
		protected virtual void WriteClasses(Database schema, GenerationContext context)
		{
			foreach (Table table in schema.Tables)
			{
				string text = CodeGenerator.Dir + "\\" + this.TrimTableName(table.Member) + "Controller.cs";
				globalModule.CurrCoderGenStatus = "Writing: " + text;
				using (StreamWriter streamWriter = new StreamWriter(text))
				{
					using (CodeWriter codeWriter = this.CreateCodeWriter(streamWriter))
					{
						this.WriteBannerController(codeWriter, context);
						this.WriteUsingsController(codeWriter, context);
						using (this.WriteNamespace(codeWriter, "Objects"))
						{
							this.WriteClass(codeWriter, table, schema, context);
						}
					}
				}
				string text2 = CodeGenerator.Dir + "\\" + this.TrimTableName(table.Member) + "Infor.cs";
				globalModule.CurrCoderGenStatus = "Writing: " + text2;
				using (StreamWriter streamWriter = new StreamWriter(text2))
				{
					using (CodeWriter codeWriter = this.CreateCodeWriter(streamWriter))
					{
						this.WriteBannerInfor(codeWriter, context);
						this.WriteUsingsInfor(codeWriter, context);
						using (this.WriteNamespace(codeWriter, "Objects"))
						{
							this.WriteClassInfor(codeWriter, table, schema, context);
						}
					}
				}
			}
			globalModule.FinishProcess = true;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003A0C File Offset: 0x00001C0C
		private string CorrectFieldNameAlways(string fieldName)
		{
			return fieldName.Replace("[", "").Replace("]", "");
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003A40 File Offset: 0x00001C40
		private string CorrectFieldName(string fieldName)
		{
			string[] source = new string[]
			{
				"DESC",
				"NAME"
			};
			string result;
			if (source.Contains(fieldName.ToUpper()))
			{
				result = fieldName;
			}
			else
			{
				result = fieldName.Replace("[", "").Replace("]", "");
			}
			return result;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003AA4 File Offset: 0x00001CA4
		private void GetClause(Table table, ref string InsertStatement, ref string UpdateStatement, ref string UpdateCondition)
		{
			UpdateCondition = " ";
			UpdateStatement = "UPDATE " + table.Name + " SET ";
			string text = "INSERT INTO " + table.Name;
			string text2 = " (";
			string text3 = " (\"+";
			string value = "";
			string value2 = "";
			string value3 = "";
			int num = 0;
			foreach (Column column in table.Type.Columns)
			{
				num++;
				if (!this.isIdentity(column.DbType))
				{
					text2 = text2 + this.CorrectFieldName(column.Name) + ",";
					string text4 = text3;
					text3 = string.Concat(new string[]
					{
						text4,
						this.getPrefix(column.DbType),
						"+ Infor.",
						this.CorrectFieldName(column.Name),
						"+",
						(num == table.Type.Columns.Count) ? this.getLastSuffix(column.DbType) : this.getSuffix(column.DbType),
						"+"
					});
					value = "+";
					if (column.IsPrimaryKey)
					{
						text4 = UpdateCondition;
						UpdateCondition = string.Concat(new string[]
						{
							text4,
							this.CorrectFieldName(column.Name),
							"=\"+",
							this.getPrefix(column.DbType),
							"+Infor.",
							this.CorrectFieldName(column.Name),
							"+",
							this.getLastSuffix(column.DbType),
							"+\" AND "
						});
						value3 = "+\" AND ";
					}
					else
					{
						text4 = UpdateStatement;
						UpdateStatement = string.Concat(new string[]
						{
							text4,
							this.CorrectFieldName(column.Name),
							"=",
							this.getPrefixU(column.DbType),
							"+Infor.",
							this.CorrectFieldName(column.Name),
							"+",
							(num == table.Type.Columns.Count) ? this.getLastSuffix(column.DbType) : this.getSuffix(column.DbType),
							"+\""
						});
						value2 = "+\"";
					}
				}
			}
			text2 = text2.TrimEnd(new char[]
			{
				','
			}) + ") ";
			text3 = text3.Substring(0, text3.LastIndexOf(value));
			UpdateCondition = UpdateCondition.Substring(0, UpdateCondition.LastIndexOf(value3));
			UpdateStatement = UpdateStatement.Substring(0, UpdateStatement.LastIndexOf(value2));
			UpdateStatement = UpdateStatement + "+\" WHERE " + UpdateCondition;
			InsertStatement = string.Concat(new string[]
			{
				text,
				text2,
				" VALUES ",
				text3,
				"+\")"
			});
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003E24 File Offset: 0x00002024
		private bool isIdentity(string TypeName)
		{
			return TypeName.Contains("identity");
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003E44 File Offset: 0x00002044
		private string getPrefixU(string TypeName)
		{
			string text = TypeName.ToLower();
			switch (text)
			{
			case "bigint":
				return "\"";
			case "char":
				return "'\"";
			case "datetime":
				return "convert(datetime,\"'\"";
			case "decimal":
				return "\"";
			case "float":
				return "\"";
			case "int":
				return "\"";
			case "money":
				return "\"";
			case "nchar":
				return "'\"";
			case "numeric":
				return "\"";
			case "nvarchar":
				return "N'\"";
			case "smallint":
				return "\"";
			case "smallmoney":
				return "\"";
			case "tinyint":
				return "\"";
			case "varchar":
				return "'\"";
			}
			return "\"";
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003FF4 File Offset: 0x000021F4
		private string getPrefix(string TypeName)
		{
			string text = TypeName.Replace("identity", "").Trim().ToLower();
			switch (text)
			{
			case "bigint":
				return "\"\"";
			case "char":
				return "\"'\"";
			case "datetime":
				return "convert(datetime,\"'\"";
			case "decimal":
				return "\"\"";
			case "float":
				return "\"\"";
			case "int":
				return "\"\"";
			case "money":
				return "\"\"";
			case "nchar":
				return "\"'\"";
			case "numeric":
				return "\"\"";
			case "nvarchar":
				return "\"N'\"";
			case "smallint":
				return "\"\"";
			case "smallmoney":
				return "\"\"";
			case "tinyint":
				return "\"\"";
			case "varchar":
				return "\"'\"";
			}
			return "\"\"";
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000041B8 File Offset: 0x000023B8
		private string getSuffix(string TypeName)
		{
			string text = TypeName.ToLower();
			switch (text)
			{
			case "bigint":
				return "\",\"";
			case "char":
				return "\"',\"";
			case "datetime":
				return "',103)";
			case "decimal":
				return "\",\"";
			case "float":
				return "\",\"";
			case "int":
				return "\",\"";
			case "money":
				return "\",\"";
			case "nchar":
				return "\"',\"";
			case "numeric":
				return "\",\"";
			case "nvarchar":
				return "\"',\"";
			case "smallint":
				return "\",\"";
			case "smallmoney":
				return "\",\"";
			case "tinyint":
				return "\",\"";
			case "varchar":
				return "\"',\"";
			}
			return "\",\"";
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004368 File Offset: 0x00002568
		private string getLastSuffix(string TypeName)
		{
			string text = TypeName.ToLower();
			switch (text)
			{
			case "bigint":
				return "\"\"";
			case "char":
				return "\"'\"";
			case "datetime":
				return "',103)";
			case "decimal":
				return "\"\"";
			case "float":
				return "\"\"";
			case "int":
				return "\"\"";
			case "money":
				return "\"\"";
			case "nchar":
				return "\"'\"";
			case "numeric":
				return "\"\"";
			case "nvarchar":
				return "\"'\"";
			case "smallint":
				return "\"\"";
			case "smallmoney":
				return "\"\"";
			case "tinyint":
				return "\"\"";
			case "varchar":
				return "\"'\"";
			}
			return "\"\"";
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004518 File Offset: 0x00002718
		private string GetUtilFunctionForInfor(string TypeName, string PropertyName)
		{
			string text = TypeName.ToLower();
			switch (text)
			{
			case "bigint":
				return "Utility.sDbnull(" + PropertyName + ")";
			case "char":
				return "Utility.sDbnull(" + PropertyName + ")";
			case "datetime":
				return PropertyName;
			case "decimal":
				return "Utility.fDbnull(" + PropertyName + ")";
			case "float":
				return "Utility.fDbnull(" + PropertyName + ")";
			case "int":
				return "Utility.Int32Dbnull(" + PropertyName + ")";
			case "money":
				return "Utility.fDbnull(" + PropertyName + ")";
			case "nchar":
				return "Utility.sDbnull(" + PropertyName + ")";
			case "numeric":
				return "Utility.fDbnull(" + PropertyName + ")";
			case "nvarchar":
				return "Utility.sDbnull(" + PropertyName + ")";
			case "smallint":
				return "Utility.Int16Dbnull(" + PropertyName + ")";
			case "smallmoney":
				return "Utility.fDbnull(" + PropertyName + ")";
			case "tinyint":
				return "Utility.Int16Dbnull(" + PropertyName + ")";
			case "varchar":
				return "Utility.sDbnull(" + PropertyName + ")";
			}
			return "Utility.sDbnull(" + PropertyName + ")";
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004778 File Offset: 0x00002978
		private string GetUtilFunction(string TypeName, string fieldName, string fromDataRow)
		{
			string text = TypeName.ToLower();
			switch (text)
			{
			case "bigint":
				return string.Concat(new string[]
				{
					"Utility.sDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "char":
				return string.Concat(new string[]
				{
					"Utility.sDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "datetime":
				return fromDataRow + "[\"" + fieldName.Replace("[", "").Replace("]", "") + "\"];";
			case "decimal":
				return string.Concat(new string[]
				{
					"Utility.fDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "float":
				return string.Concat(new string[]
				{
					"Utility.fDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "int":
				return string.Concat(new string[]
				{
					"Utility.Int32Dbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "money":
				return string.Concat(new string[]
				{
					"Utility.fDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "nchar":
				return string.Concat(new string[]
				{
					"Utility.sDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "numeric":
				return string.Concat(new string[]
				{
					"Utility.fDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "nvarchar":
				return string.Concat(new string[]
				{
					"Utility.sDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "smallint":
				return string.Concat(new string[]
				{
					"Utility.Int16Dbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "smallmoney":
				return string.Concat(new string[]
				{
					"Utility.fDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "tinyint":
				return string.Concat(new string[]
				{
					"Utility.Int16Dbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			case "varchar":
				return string.Concat(new string[]
				{
					"Utility.sDbnull(",
					fromDataRow,
					"[\"",
					fieldName.Replace("[", "").Replace("]", ""),
					"\"]);"
				});
			}
			return string.Concat(new string[]
			{
				"Utility.sDbnull(",
				fromDataRow,
				"[\"",
				fieldName.Replace("[", "").Replace("]", ""),
				"\"]);"
			});
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004D50 File Offset: 0x00002F50
		private Type GetColumnType(string TypeName)
		{
			string text = TypeName.ToLower();
			switch (text)
			{
			case "bigint":
				return typeof(long);
			case "char":
				return typeof(string);
			case "datetime":
				return typeof(DateTime);
			case "decimal":
				return typeof(double);
			case "float":
				return typeof(float);
			case "int":
				return typeof(int);
			case "money":
				return typeof(double);
			case "nchar":
				return typeof(string);
			case "numeric":
				return typeof(double);
			case "nvarchar":
				return typeof(string);
			case "smallint":
				return typeof(short);
			case "smallmoney":
				return typeof(double);
			case "tinyint":
				return typeof(short);
			case "varchar":
				return typeof(string);
			}
			return typeof(string);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004F5C File Offset: 0x0000315C
		protected virtual void WriteClass(CodeWriter writer, Table table, Database schema, GenerationContext context)
		{
			writer.WriteLine();
			string entityBase = context.Parameters.EntityBase;
			if (string.IsNullOrEmpty(entityBase))
			{
				entityBase = schema.EntityBase;
			}
			SpecificationDefinition specificationDefinition = SpecificationDefinition.Partial;
			if (table.Type.AccessModifierSpecified)
			{
				specificationDefinition |= this.GetSpecificationDefinition(table.Type.AccessModifier);
			}
			else
			{
				specificationDefinition = specificationDefinition;
			}
			if (table.Type.ModifierSpecified)
			{
				specificationDefinition |= this.GetSpecificationDefinition(table.Type.Modifier);
			}
			AttributeDefinition attributeDefinition = this.NewAttributeDefinition<TableAttribute>();
			attributeDefinition["Name"] = table.Name;
			using (writer.WriteClass(specificationDefinition, table.Type.Name, entityBase, context.Parameters.EntityImplementedInterfaces))
			{
				using (writer.WriteRegion(string.Format("{0} {1}", " ", "\"Atributes\"")))
				{
					writer.WriteLine("public {0}Infor Infor;", this.TrimTableName(table.Member));
				}
				using (writer.WriteRegion(string.Format("{0} {1}", " ", "\"Constructor\"")))
				{
					writer.WriteLine("public {0}Controller()", this.TrimTableName(table.Member));
					writer.WriteLine("{");
					writer.WriteLine("Infor = new {0}Infor();", this.TrimTableName(table.Member));
					writer.WriteLine("}");
					writer.WriteLine("public {0}Controller({0}Infor Infor)", this.TrimTableName(table.Member));
					writer.WriteLine("{");
					writer.WriteLine("this.Infor = Infor;");
					writer.WriteLine("}");
				}
				using (writer.WriteRegion(string.Format("{0} {1}", " ", "\"Properties\"")))
				{
					writer.WriteLine("public {0}Infor pInfor", this.TrimTableName(table.Member));
					writer.WriteLine("{");
					writer.WriteLine("get{return Infor;}");
					writer.WriteLine("set{Infor=value;}");
					writer.WriteLine("}");
				}
				string str = "";
				string str2 = "";
				string str3 = "";
				string str4 = "";
				this.GetClause(table, ref str, ref str4, ref str3);
				using (writer.WriteRegion(string.Format("{0} {1}", " ", "\"Methods\"")))
				{
					writer.WriteCommentLine("/<summary>");
					writer.WriteCommentLine("/Thêm mới đối tượng  vào trong bảng");
					writer.WriteCommentLine("/Đầu vào là ObjectInfor");
					writer.WriteCommentLine("/</summary>");
					writer.WriteCommentLine("/ <param name=\"Trans\">Đối tượng Transaction đảm bảo toàn vẹn dữ liệu</param>");
					writer.WriteCommentLine("/<returns></returns>");
					writer.WriteLine(" public ResultType Insert(System.Data.SqlClient.SqlTransaction Trans)");
					writer.WriteLine("{");
					writer.WriteLine("string SQLstring = \"\";");
					writer.WriteLine("try");
					writer.WriteLine("{");
					writer.WriteLine("if (Exists(Trans))");
					writer.WriteLine("{");
					writer.WriteLine("return ResultType.ExistedRecord;");
					writer.WriteLine("}");
					writer.WriteLine("SQLstring = \"" + str + "\";");
					writer.WriteLine(" if (DataAccess.ExecuteNonQuery(Trans, CommandType.Text, SQLstring) > 0)");
					writer.WriteLine("{");
					writer.WriteLine(" return ResultType.InsertSuccess;");
					writer.WriteLine("}");
					writer.WriteLine("else");
					writer.WriteLine("{");
					writer.WriteLine("return ResultType.Error;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine("catch (Exception ex)");
					writer.WriteLine("{");
					writer.WriteLine("Utility.ShowMsg(ex.Message);");
					writer.WriteLine("return ResultType.Exception;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine(" public ResultType Update(System.Data.SqlClient.SqlTransaction Trans)");
					writer.WriteLine("{");
					writer.WriteLine("try");
					writer.WriteLine("{");
					writer.WriteLine("string SQLstring = null;");
					if (this.HasPosCol(table))
					{
						writer.WriteLine("{");
						writer.WriteLine("SQLstring = \"UPDATE  " + table.Member + " SET pos= \"+Infor.OldPos  + \"WHERE pos= \"+Infor.Pos;");
						writer.WriteLine("}");
					}
					writer.WriteLine("SQLstring =\"" + str4 + ";");
					writer.WriteLine("if (DataAccess.ExecuteNonQuery(Trans, CommandType.Text, SQLstring) > 0)");
					writer.WriteLine("{");
					writer.WriteLine("return ResultType.UpdateSuccess;");
					writer.WriteLine("}");
					writer.WriteLine("else");
					writer.WriteLine("{");
					writer.WriteLine("return ResultType.Error;");
					writer.WriteLine(" }");
					writer.WriteLine("}");
					writer.WriteLine("catch (Exception ex)");
					writer.WriteLine("{");
					writer.WriteLine("Utility.ShowMsg(ex.Message);");
					writer.WriteLine("return ResultType.Exception;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine(" public ResultType Delete(System.Data.SqlClient.SqlTransaction Trans)");
					writer.WriteLine("{");
					writer.WriteLine("try");
					writer.WriteLine("{");
					writer.WriteLine(" string SQLstring = \"" + str2 + "\";");
					writer.WriteLine("if (!CanDelete())");
					writer.WriteLine("{");
					writer.WriteLine("return ResultType.CannotDelete;");
					writer.WriteLine("}");
					writer.WriteLine(" if (DataAccess.ExecuteNonQuery(Trans, CommandType.Text, SQLstring) > 0)");
					writer.WriteLine("{");
					writer.WriteLine("return ResultType.DeleteSuccess;");
					writer.WriteLine("}");
					writer.WriteLine("else");
					writer.WriteLine("{");
					writer.WriteLine(" return ResultType.Error;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine("catch (Exception ex)");
					writer.WriteLine("{");
					writer.WriteLine("Utility.ShowMsg(ex.Message);");
					writer.WriteLine("return ResultType.Exception;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine(" public static {0}Infor GetInfor(DataRow dr)", this.TrimTableName(table.Member));
					writer.WriteLine("{");
					writer.WriteLine("{0}Infor Infor=new {0}Infor();", this.TrimTableName(table.Member));
					writer.WriteLine("if (dr != null)");
					writer.WriteLine("{");
					foreach (Column column in table.Type.Columns)
					{
						writer.WriteLine("Infor.{0}= " + this.GetUtilFunction(column.DbType, column.Name, "dr"), this.CorrectFieldNameAlways(column.Name));
					}
					writer.WriteLine(" return Infor;");
					writer.WriteLine("}");
					writer.WriteLine("else");
					writer.WriteLine("{");
					writer.WriteLine("return null;");
					writer.WriteLine(" }");
					writer.WriteLine("}");
					writer.WriteLine("  public {0}Infor GetInforbyID()", this.TrimTableName(table.Member));
					writer.WriteLine("{");
					writer.WriteLine("DataSet ds = new {0}Controller().GetData(\"" + str3 + ");", this.TrimTableName(table.Member));
					writer.WriteLine("{0}Infor _Infor = new {0}Infor();", this.TrimTableName(table.Member));
					writer.WriteLine("if (ds != null)");
					writer.WriteLine("{");
					writer.WriteLine(" if (ds.Tables.Count>0 && ds.Tables[0].Rows.Count > 0)");
					writer.WriteLine("{");
					foreach (Column column in table.Type.Columns)
					{
						writer.WriteLine("_Infor.{0}= " + this.GetUtilFunction(column.DbType, column.Name, "ds.Tables[0].Rows[0]"), this.CorrectFieldNameAlways(column.Name));
					}
					writer.WriteLine(" return _Infor;");
					writer.WriteLine("}");
					writer.WriteLine("else");
					writer.WriteLine("{");
					writer.WriteLine("return null;");
					writer.WriteLine(" }");
					writer.WriteLine("return null;");
					writer.WriteLine("}");
					writer.WriteLine("return null;");
					writer.WriteLine("}");
					writer.WriteLine(" public static void CreateDatarowFromObjectInfor(ref DataRow dr, {0}Infor Infor)", this.TrimTableName(table.Member));
					writer.WriteLine("{");
					writer.WriteLine("if (Infor != null)");
					writer.WriteLine("{");
					foreach (Column column in table.Type.Columns)
					{
						writer.WriteLine("dr[\"{0}\"]= " + this.GetUtilFunctionForInfor(column.DbType, "Infor.{0}") + ";", this.CorrectFieldNameAlways(column.Name));
					}
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine(" public DataSet GetData(string Condition)");
					writer.WriteLine("{");
					writer.WriteLine("try");
					writer.WriteLine("{");
					writer.WriteLine(" return DataAccess.ExecuteDataset(globalModule.SqlConn, CommandType.Text, \"SELECT *, 0 as OldPos FROM L_CountryList WHERE \" + Condition);");
					writer.WriteLine("}");
					writer.WriteLine("catch (Exception ex)");
					writer.WriteLine("{");
					writer.WriteLine("return null;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine(" public DataSet GetAllData()");
					writer.WriteLine("{");
					writer.WriteLine("try");
					writer.WriteLine("{");
					writer.WriteLine("return DataAccess.ExecuteDataset(globalModule.SqlConn, CommandType.Text, \"SELECT *,0 as OldPos FROM L_CountryList ORDER BY Pos,Country_Name\");");
					writer.WriteLine("}");
					writer.WriteLine("catch (Exception ex)");
					writer.WriteLine("{");
					writer.WriteLine("return null;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine(" private bool CanDelete()");
					writer.WriteLine("{");
					writer.WriteLine("return true;");
					writer.WriteLine("}");
					writer.WriteLine("private bool Exists(System.Data.SqlClient.SqlTransaction Trans)");
					writer.WriteLine("{");
					writer.WriteLine("DataSet ds = null;");
					writer.WriteLine("try");
					writer.WriteLine("{");
					writer.WriteLine(" ds = DataAccess.ExecuteDataset(Trans, CommandType.Text, \"SELECT * FROM {0} WHERE " + str3 + ");", table.Member);
					writer.WriteLine("if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)");
					writer.WriteLine("{");
					writer.WriteLine("return true;");
					writer.WriteLine("}");
					writer.WriteLine("else");
					writer.WriteLine("{");
					writer.WriteLine("return false;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine("catch (Exception ex)");
					writer.WriteLine("{");
					writer.WriteLine("return false;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine("private bool Exists()");
					writer.WriteLine("{");
					writer.WriteLine("DataSet ds = null;");
					writer.WriteLine("try");
					writer.WriteLine("{");
					writer.WriteLine("ds = DataAccess.ExecuteDataset(globalModule.SqlConn, CommandType.Text, \"SELECT * FROM {0} WHERE " + str3 + ");", table.Member);
					writer.WriteLine("if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)");
					writer.WriteLine("{");
					writer.WriteLine("return true;");
					writer.WriteLine("}");
					writer.WriteLine("else");
					writer.WriteLine("{");
					writer.WriteLine("return false;");
					writer.WriteLine("}");
					writer.WriteLine("}");
					writer.WriteLine("catch (Exception ex)");
					writer.WriteLine("{");
					writer.WriteLine("return false;");
					writer.WriteLine("}");
					writer.WriteLine("}");
				}
				if (context.Parameters.GenerateEqualsAndHash)
				{
					this.WriteClassEqualsAndHash(writer, table, context);
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005DCC File Offset: 0x00003FCC
		protected virtual void WriteClassInfor(CodeWriter writer, Table table, Database schema, GenerationContext context)
		{
			writer.WriteLine();
			string entityBase = context.Parameters.EntityBase;
			if (string.IsNullOrEmpty(entityBase))
			{
				entityBase = schema.EntityBase;
			}
			SpecificationDefinition specificationDefinition = SpecificationDefinition.Partial;
			if (table.Type.AccessModifierSpecified)
			{
				specificationDefinition |= this.GetSpecificationDefinition(table.Type.AccessModifier);
			}
			else
			{
				specificationDefinition = specificationDefinition;
			}
			if (table.Type.ModifierSpecified)
			{
				specificationDefinition |= this.GetSpecificationDefinition(table.Type.Modifier);
			}
			AttributeDefinition attributeDefinition = this.NewAttributeDefinition<TableAttribute>();
			attributeDefinition["Name"] = table.Name;
			using (writer.WriteClassInfor(specificationDefinition, table.Type.Name, entityBase, context.Parameters.EntityImplementedInterfaces))
			{
				using (writer.WriteRegion(string.Format("{0} {1}", " ", "\"Atributes\"")))
				{
					foreach (Column column in table.Type.Columns)
					{
						writer.WriteLine("public " + this.GetColumnType(column.DbType) + " {0};", this.CorrectFieldNameAlways(column.Name));
					}
					if (this.HasPosCol(table))
					{
						writer.WriteLine("public Int16 OldPos;");
					}
					writer.WriteLine();
				}
				using (writer.WriteRegion(string.Format("{0}", "\"Constructors\"")))
				{
					writer.WriteLine("public {0}Infor()", this.TrimTableName(table.Member));
					writer.WriteLine("{");
					writer.WriteLine("}");
					writer.WriteLine();
					writer.Write("public {0}Infor(", this.TrimTableName(table.Member));
					string text = "";
					string text2 = "";
					foreach (Column column in table.Type.Columns)
					{
						object obj = text2;
						text2 = string.Concat(new object[]
						{
							obj,
							this.GetColumnType(column.DbType),
							" ",
							this.CorrectFieldNameAlways(column.Name),
							","
						});
						string text3 = text;
						text = string.Concat(new string[]
						{
							text3,
							"this.",
							this.CorrectFieldNameAlways(column.Name),
							"=",
							this.CorrectFieldNameAlways(column.Name),
							";\n"
						});
					}
					text2 = text2.Substring(0, text2.LastIndexOf(","));
					text = text.Substring(0, text.LastIndexOf("\n"));
					writer.Write(text2);
					writer.WriteLine(")");
					writer.WriteLine("{");
					writer.WriteLine(text);
					writer.WriteLine("}");
					writer.WriteLine();
				}
			}
			if (context.Parameters.GenerateEqualsAndHash)
			{
				this.WriteClassEqualsAndHash(writer, table, context);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006290 File Offset: 0x00004490
		private bool HasPosCol(Table table)
		{
			List<Column> list = (from c in table.Type.Columns
			where c.Member.ToLower() == "pos" && (c.DbType.ToLower() == "int" || c.DbType.ToLower() == "smallint" || c.DbType.ToLower() == "bigint")
			select c).ToList<Column>();
			return list.Count > 0;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00006314 File Offset: 0x00004514
		protected virtual void WriteClassEqualsAndHash(CodeWriter writer, Table table, GenerationContext context)
		{
			List<Column> list = (from c in table.Type.Columns
			where c.IsPrimaryKey
			select c).ToList<Column>();
			if (list.Count == 0)
			{
				writer.WriteLine("#warning L189 table {0} has no primary key. Multiple C# objects will refer to the same row.", table.Name);
			}
			else
			{
				using (writer.WriteRegion(string.Format("GetHashCode(), Equals() - uses column {0} to look up objects in liveObjectMap", string.Join(", ", (from pk in list
				select pk.Member).ToList<string>().ToArray()))))
				{
					using (writer.WriteMethod(SpecificationDefinition.Override, "GetHashCode", typeof(int), new ParameterDefinition[0]))
					{
						string text = null;
						foreach (Column column in list)
						{
							string variableExpression = writer.GetVariableExpression(column.Storage);
							string text2 = writer.GetMethodCallExpression(writer.GetMemberExpression(variableExpression, "GetHashCode"), new string[0]);
							if (column.CanBeNull || column.ExtendedType == null || this.GetType(column.Type, false).IsClass)
							{
								string equalExpression = writer.GetEqualExpression(variableExpression, writer.GetNullExpression());
								string literalValue = writer.GetLiteralValue(0);
								text2 = writer.GetTernaryExpression(equalExpression, literalValue, text2);
							}
							if (string.IsNullOrEmpty(text))
							{
								text = text2;
							}
							else
							{
								text = writer.GetXOrExpression(text, text2);
							}
						}
						writer.WriteLine(writer.GetReturnStatement(text));
					}
					writer.WriteLine();
					string text3 = "o";
					using (writer.WriteMethod(SpecificationDefinition.Override, "Equals", typeof(bool), new ParameterDefinition[]
					{
						new ParameterDefinition
						{
							Type = typeof(object),
							Name = text3
						}
					}))
					{
						string text4 = "other";
						writer.WriteLine(writer.GetStatement(writer.GetAssignmentExpression(writer.GetDeclarationExpression(text4, table.Type.Name), writer.GetCastExpression(text3, table.Type.Name, false))));
						using (writer.WriteIf(writer.GetEqualExpression(text4, writer.GetNullExpression())))
						{
							writer.WriteLine(writer.GetReturnStatement(writer.GetLiteralValue(false)));
						}
						string text5 = null;
						foreach (Column column in list)
						{
							string variableExpression = writer.GetVariableExpression(column.Storage);
							string methodCallExpression = writer.GetMethodCallExpression(writer.GetMemberExpression(writer.GetLiteralType(typeof(object)), "Equals"), new string[]
							{
								variableExpression,
								writer.GetMemberExpression(text4, variableExpression)
							});
							if (string.IsNullOrEmpty(text5))
							{
								text5 = methodCallExpression;
							}
							else
							{
								text5 = writer.GetAndExpression(text5, methodCallExpression);
							}
						}
						writer.WriteLine(writer.GetReturnStatement(text5));
					}
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00006754 File Offset: 0x00004954
		private void WriteClassHeader(CodeWriter writer, Table table, GenerationContext context)
		{
			foreach (IImplementation implementation in context.Implementations())
			{
				implementation.WriteHeader(writer, table, context);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000067B0 File Offset: 0x000049B0
		protected virtual void WriteClassProperties(CodeWriter writer, Table table, GenerationContext context)
		{
			foreach (Column property in table.Type.Columns)
			{
				this.WriteClassProperty(writer, property, context);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00006810 File Offset: 0x00004A10
		protected virtual string GetTypeOrExtendedType(CodeWriter writer, Column property)
		{
			object extendedType = property.ExtendedType;
			EnumType enumType = extendedType as EnumType;
			string result;
			if (enumType != null)
			{
				result = writer.GetEnumType(enumType.Name);
			}
			else
			{
				result = writer.GetLiteralType(this.GetType(property.Type, property.CanBeNull));
			}
			return result;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006860 File Offset: 0x00004A60
		protected virtual void WriteClassProperty(CodeWriter writer, Column property, GenerationContext context)
		{
			using (writer.WriteRegion(string.Format("{0} {1}", this.GetTypeOrExtendedType(writer, property), property.Member)))
			{
				this.WriteClassPropertyBackingField(writer, property, context);
				this.WriteClassPropertyAccessors(writer, property, context);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000068C8 File Offset: 0x00004AC8
		protected virtual void WriteClassPropertyBackingField(CodeWriter writer, Column property, GenerationContext context)
		{
			AttributeDefinition attributeDefinition = null;
			if (property.IsDbGenerated)
			{
				attributeDefinition = this.NewAttributeDefinition<AutoGenIdAttribute>();
			}
			using (writer.WriteAttribute(attributeDefinition))
			{
				writer.WriteField(SpecificationDefinition.Private, property.Storage, this.GetTypeOrExtendedType(writer, property));
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006930 File Offset: 0x00004B30
		protected virtual void WriteClassPropertyAccessors(CodeWriter writer, Column property, GenerationContext context)
		{
			AttributeDefinition attributeDefinition = this.NewAttributeDefinition<ColumnAttribute>();
			attributeDefinition["Storage"] = property.Storage;
			attributeDefinition["Name"] = property.Name;
			attributeDefinition["DbType"] = property.DbType;
			ColumnAttribute columnAttribute = new ColumnAttribute();
			if (property.IsPrimaryKey != columnAttribute.IsPrimaryKey)
			{
				attributeDefinition["IsPrimaryKey"] = property.IsPrimaryKey;
			}
			if (property.IsDbGenerated != columnAttribute.IsDbGenerated)
			{
				attributeDefinition["IsDbGenerated"] = property.IsDbGenerated;
			}
			if (property.CanBeNull != columnAttribute.CanBeNull)
			{
				attributeDefinition["CanBeNull"] = property.CanBeNull;
			}
			attributeDefinition["Expression"] = property.Expression;
			SpecificationDefinition specificationDefinition = property.AccessModifierSpecified ? this.GetSpecificationDefinition(property.AccessModifier) : SpecificationDefinition.Public;
			if (property.ModifierSpecified)
			{
				specificationDefinition |= this.GetSpecificationDefinition(property.Modifier);
			}
			using (this.WriteAttributes(writer, context.Parameters.MemberExposedAttributes))
			{
				using (writer.WriteAttribute(attributeDefinition))
				{
					using (writer.WriteProperty(specificationDefinition, property.Member, this.GetTypeOrExtendedType(writer, property)))
					{
						using (writer.WritePropertyGet())
						{
							writer.WriteLine(writer.GetReturnStatement(writer.GetVariableExpression(property.Storage)));
						}
						using (writer.WritePropertySet())
						{
							using (writer.WriteIf(writer.GetDifferentExpression(writer.GetPropertySetValueExpression(), writer.GetVariableExpression(property.Storage))))
							{
								foreach (IImplementation implementation in context.Implementations())
								{
									implementation.WritePropertyBeforeSet(writer, property, context);
								}
								writer.WriteLine(writer.GetStatement(writer.GetAssignmentExpression(writer.GetVariableExpression(property.Storage), writer.GetPropertySetValueExpression())));
							}
						}
					}
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006C8C File Offset: 0x00004E8C
		protected virtual void WriteClassChildren(CodeWriter writer, Table table, Database schema, GenerationContext context)
		{
			List<Association> list = (from a in table.Type.Associations
			where !a.IsForeignKey
			select a).ToList<Association>();
			if (list.Count > 0)
			{
				int num = 0;
				using (writer.WriteRegion("Children"))
				{
					foreach (Association child in list)
					{
						this.WriteClassChild(writer, child, schema, context, num++);
					}
				}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00006D9C File Offset: 0x00004F9C
		private void WriteClassChild(CodeWriter writer, Association child, Database schema, GenerationContext context, int FieldNext)
		{
			Table table = schema.Tables.FirstOrDefault((Table t) => t.Type.Name == child.Type);
			if (table == null)
			{
				this.Logger.Write(3, "ERROR L143 target table class not found:" + child.Type);
			}
			else
			{
				AttributeDefinition attributeDefinition = this.NewAttributeDefinition<AssociationAttribute>();
				attributeDefinition["Storage"] = null;
				attributeDefinition["OtherKey"] = child.OtherKey;
				attributeDefinition["Name"] = child.Name;
				SpecificationDefinition specificationDefinition;
				if (child.AccessModifierSpecified)
				{
					specificationDefinition = this.GetSpecificationDefinition(child.AccessModifier);
				}
				else
				{
					specificationDefinition = SpecificationDefinition.Public;
				}
				if (child.ModifierSpecified)
				{
					specificationDefinition |= this.GetSpecificationDefinition(child.Modifier);
				}
				using (writer.WriteAttribute(attributeDefinition))
				{
					using (writer.WriteAttribute(this.NewAttributeDefinition<DebuggerNonUserCodeAttribute>()))
					{
						using (writer.WriteProperty(specificationDefinition, child.Member + FieldNext, writer.GetGenericName(typeof(EntityMSet).Name.Split(new char[]
						{
							'`'
						})[0], child.Type)))
						{
							using (writer.WritePropertyGet())
							{
								writer.WriteCommentLine("L212 - child data available only when part of query");
								writer.WriteLine(writer.GetReturnStatement(writer.GetNullExpression()));
							}
						}
					}
				}
				writer.WriteLine();
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006FE4 File Offset: 0x000051E4
		protected virtual void WriteClassParents(CodeWriter writer, Table table, Database schema, GenerationContext context)
		{
			List<Association> list = (from a in table.Type.Associations
			where a.IsForeignKey
			select a).ToList<Association>();
			if (list.Count > 0)
			{
				int num = 0;
				using (writer.WriteRegion("Parents"))
				{
					foreach (Association parent in list)
					{
						this.WriteClassParent(writer, parent, schema, context, num++);
					}
				}
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000070F4 File Offset: 0x000052F4
		protected virtual void WriteClassParent(CodeWriter writer, Association parent, Database schema, GenerationContext context, int FieldNext)
		{
			Table table = schema.Tables.FirstOrDefault((Table t) => t.Type.Name == parent.Type);
			if (table == null)
			{
				this.Logger.Write(3, string.Concat(new string[]
				{
					"ERROR L191 target table type not found: ",
					parent.Type,
					"  (processing ",
					parent.Name,
					")"
				}));
			}
			else
			{
				string text = parent.Member;
				string text2 = parent.Storage;
				if (text == parent.ThisKey)
				{
					text = parent.ThisKey + table.Type.Name;
					text2 = "_x_" + parent.Member;
				}
				writer.WriteField(SpecificationDefinition.Private, text2 + FieldNext, writer.GetGenericName(typeof(EntityRef<>).FullName.Split(new char[]
				{
					'`'
				})[0], table.Type.Name));
				AttributeDefinition attributeDefinition = this.NewAttributeDefinition<AssociationAttribute>();
				attributeDefinition["Storage"] = text2;
				attributeDefinition["ThisKey"] = parent.ThisKey;
				attributeDefinition["Name"] = parent.Name;
				SpecificationDefinition specificationDefinition;
				if (parent.AccessModifierSpecified)
				{
					specificationDefinition = this.GetSpecificationDefinition(parent.AccessModifier);
				}
				else
				{
					specificationDefinition = SpecificationDefinition.Public;
				}
				if (parent.ModifierSpecified)
				{
					specificationDefinition |= this.GetSpecificationDefinition(parent.Modifier);
				}
				using (writer.WriteAttribute(attributeDefinition))
				{
					using (writer.WriteAttribute(this.NewAttributeDefinition<DebuggerNonUserCodeAttribute>()))
					{
						using (writer.WriteProperty(specificationDefinition, text + FieldNext, table.Type.Name))
						{
							string memberExpression = writer.GetMemberExpression(text2 + FieldNext, "Entity");
							using (writer.WritePropertyGet())
							{
								writer.WriteLine(writer.GetReturnStatement(memberExpression));
							}
							using (writer.WritePropertySet())
							{
								writer.WriteLine(writer.GetStatement(writer.GetAssignmentExpression(memberExpression, writer.GetPropertySetValueExpression())));
							}
						}
					}
				}
				writer.WriteLine();
			}
		}

		// Token: 0x02000008 RID: 8
		protected class MassDisposer : IDisposable
		{
			// Token: 0x0600005A RID: 90 RVA: 0x00007438 File Offset: 0x00005638
			public void Dispose()
			{
				for (int i = this.Disposables.Count - 1; i > 0; i--)
				{
					this.Disposables[i].Dispose();
				}
			}

			// Token: 0x04000008 RID: 8
			public IList<IDisposable> Disposables = new List<IDisposable>();
		}
	}
}
