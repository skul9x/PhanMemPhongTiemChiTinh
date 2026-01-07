using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DbMetal.Generator.Implementation.CodeTextGenerator
{
	// Token: 0x0200002E RID: 46
	internal class CSCodeWriter : CodeWriter
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000CFBC File Offset: 0x0000B1BC
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000CFD3 File Offset: 0x0000B1D3
		public string Indent { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000CFDC File Offset: 0x0000B1DC
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000CFF3 File Offset: 0x0000B1F3
		public string Unindent { get; set; }

		// Token: 0x060001C8 RID: 456 RVA: 0x0000CFFC File Offset: 0x0000B1FC
		public CSCodeWriter(TextWriter textWriter, bool trimSpaces) : base(textWriter)
		{
			this.trimSpaces = trimSpaces;
			this.Indent = "{";
			this.Unindent = "}";
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000D027 File Offset: 0x0000B227
		public CSCodeWriter(TextWriter textWriter) : this(textWriter, true)
		{
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000D034 File Offset: 0x0000B234
		protected override bool MustIndent(string line)
		{
			return line.StartsWith(this.Indent);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000D054 File Offset: 0x0000B254
		protected override bool MustUnindent(string line)
		{
			return line.StartsWith(this.Unindent);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000D074 File Offset: 0x0000B274
		protected override string Trim(string line)
		{
			string result;
			if (this.trimSpaces)
			{
				result = line.Trim();
			}
			else
			{
				result = line.TrimEnd(new char[0]);
			}
			return result;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
		public override void WriteCommentLine(string line)
		{
			this.WriteLine("// {0}", line);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
		protected virtual IDisposable WriteBrackets()
		{
			this.WriteLine("{");
			return base.EndAction(delegate
			{
				this.WriteLine("}");
			});
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000D0F8 File Offset: 0x0000B2F8
		public override void WriteUsingNamespace(string name)
		{
			this.WriteLine("using {0};", name);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000D108 File Offset: 0x0000B308
		public override IDisposable WriteNamespace(string name)
		{
			this.WriteLine("namespace {0}", name);
			return this.WriteBrackets();
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000D130 File Offset: 0x0000B330
		private string TrimTableName(string OriginalTableName)
		{
			string[] array = new string[]
			{
				"L_",
				"S_"
			};
			foreach (string oldValue in array)
			{
				OriginalTableName = OriginalTableName.Replace(oldValue, "");
			}
			return OriginalTableName;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000D190 File Offset: 0x0000B390
		public override IDisposable WriteClass(SpecificationDefinition specificationDefinition, string name, string baseClass, params string[] interfaces)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append(this.GetProtectionSpecifications(specificationDefinition));
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(baseClass))
			{
				list.Add(baseClass);
			}
			list.AddRange(interfaces);
			stringBuilder.AppendFormat("class {0}", this.TrimTableName(name) + "Controller");
			this.WriteLine(stringBuilder.ToString());
			return this.WriteBrackets();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000D20C File Offset: 0x0000B40C
		public override IDisposable WriteClassInfor(SpecificationDefinition specificationDefinition, string name, string baseClass, params string[] interfaces)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append(this.GetProtectionSpecifications(specificationDefinition));
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(baseClass))
			{
				list.Add(baseClass);
			}
			list.AddRange(interfaces);
			stringBuilder.AppendFormat("class {0}", this.TrimTableName(name) + "Infor");
			this.WriteLine(stringBuilder.ToString());
			return this.WriteBrackets();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000D2A8 File Offset: 0x0000B4A8
		public override IDisposable WriteRegion(string name)
		{
			this.WriteLine("#region {0}", name);
			this.WriteLine();
			return base.EndAction(delegate
			{
				this.WriteLine();
				this.WriteLine("#endregion");
				this.WriteLine();
			});
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
		public override IDisposable WriteAttribute(AttributeDefinition attributeDefinition)
		{
			if (attributeDefinition != null)
			{
				this.WriteLine(this.GetAttribute(attributeDefinition));
			}
			return null;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000D30C File Offset: 0x0000B50C
		protected virtual IDisposable WriteGeneralMethod(SpecificationDefinition specificationDefinition, string name, bool hasReturnType, Type returnType, IList<ParameterDefinition> parameters, IList<string> baseCallParameters)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append(this.GetProtectionSpecifications(specificationDefinition));
			stringBuilder.Append(this.GetDomainSpecifications(specificationDefinition));
			stringBuilder.Append(this.GetInheritanceSpecifications(specificationDefinition));
			if (hasReturnType)
			{
				stringBuilder.AppendFormat("{0} {1}(", this.GetLiteralType(returnType) ?? "void", name);
			}
			else
			{
				stringBuilder.AppendFormat("{0}(", name);
			}
			List<string> list = new List<string>();
			foreach (ParameterDefinition parameterDefinition in parameters)
			{
				string item = string.Format("{0}{3}{1} {2}", new object[]
				{
					(parameterDefinition.Attribute != null) ? (this.GetAttribute(parameterDefinition.Attribute) + " ") : string.Empty,
					this.GetLiteralType(parameterDefinition.Type),
					parameterDefinition.Name,
					this.GetDirectionSpecifications(parameterDefinition.SpecificationDefinition)
				});
				list.Add(item);
			}
			stringBuilder.AppendFormat("{0})", string.Join(", ", list.ToArray()));
			if (baseCallParameters != null && baseCallParameters.Count > 0)
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat(": base({0})", string.Join(", ", baseCallParameters.ToArray<string>()));
			}
			this.WriteLine(stringBuilder.ToString());
			return this.WriteBrackets();
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
		public override IDisposable WriteCtor(SpecificationDefinition specificationDefinition, string name, ParameterDefinition[] parameters, IList<string> baseCallParameters)
		{
			return this.WriteGeneralMethod(specificationDefinition, name, false, null, parameters, baseCallParameters);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
		public override IDisposable WriteMethod(SpecificationDefinition specificationDefinition, string name, Type returnType, params ParameterDefinition[] parameters)
		{
			return this.WriteGeneralMethod(specificationDefinition, name, true, returnType, parameters, null);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000D500 File Offset: 0x0000B700
		protected void WriteFieldOrProperty(SpecificationDefinition specificationDefinition, string name, string memberType)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append(this.GetProtectionSpecifications(specificationDefinition));
			stringBuilder.Append(this.GetDomainSpecifications(specificationDefinition));
			stringBuilder.Append(this.GetInheritanceSpecifications(specificationDefinition));
			stringBuilder.Append(this.GetSpecifications(specificationDefinition & SpecificationDefinition.Event));
			stringBuilder.AppendFormat("{0} {1}", memberType, this.GetVariableExpression(name));
			this.Write(stringBuilder.ToString());
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000D578 File Offset: 0x0000B778
		public override IDisposable WriteProperty(SpecificationDefinition specificationDefinition, string name, string propertyType)
		{
			this.WriteFieldOrProperty(specificationDefinition, name, propertyType);
			this.WriteLine();
			return this.WriteBrackets();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000D5A4 File Offset: 0x0000B7A4
		public override IDisposable WritePropertyGet()
		{
			this.WriteLine("get");
			return this.WriteBrackets();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000D5C8 File Offset: 0x0000B7C8
		public override IDisposable WritePropertySet()
		{
			this.WriteLine("set");
			return this.WriteBrackets();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000D5EC File Offset: 0x0000B7EC
		public override void WriteField(SpecificationDefinition specificationDefinition, string name, string fieldType)
		{
			this.WriteFieldOrProperty(specificationDefinition, name, fieldType);
			this.WriteLine(";");
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000D605 File Offset: 0x0000B805
		public override void WritePropertyWithBackingField(SpecificationDefinition specificationDefinition, string name, string propertyType, bool privateSetter)
		{
			this.WriteFieldOrProperty(specificationDefinition, name, propertyType);
			this.WriteLine("{{ get; {0}set; }}", privateSetter ? "private " : string.Empty);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000D62E File Offset: 0x0000B82E
		public override void WriteEvent(SpecificationDefinition specificationDefinition, string name, string eventDelegate)
		{
			this.WriteFieldOrProperty(specificationDefinition | SpecificationDefinition.Event, name, eventDelegate);
			this.WriteLine(";");
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000D650 File Offset: 0x0000B850
		public override IDisposable WriteIf(string expression)
		{
			this.WriteLine("if ({0})", expression);
			return this.WriteBrackets();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000D678 File Offset: 0x0000B878
		public override IDisposable WriteEnum(SpecificationDefinition specificationDefinition, string name)
		{
			this.WriteLine("{0}enum {1}", this.GetProtectionSpecifications(specificationDefinition), name);
			return this.WriteBrackets();
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000D6A4 File Offset: 0x0000B8A4
		protected bool HasSpecification(SpecificationDefinition specificationDefinition, SpecificationDefinition test)
		{
			return (specificationDefinition & test) != SpecificationDefinition.Public;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
		protected virtual string GetSpecifications(SpecificationDefinition specificationDefinition)
		{
			List<string> list = new List<string>();
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Internal))
			{
				list.Add("internal");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Private))
			{
				list.Add("private");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Protected))
			{
				list.Add("protected");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Abstract))
			{
				list.Add("abstract");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Virtual))
			{
				list.Add("virtual");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Override))
			{
				list.Add("override");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.New))
			{
				list.Add("new");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Static))
			{
				list.Add("static");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Partial))
			{
				list.Add("partial");
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Out))
			{
				if (this.HasSpecification(specificationDefinition, SpecificationDefinition.In))
				{
					list.Add("ref");
				}
				else
				{
					list.Add("out");
				}
			}
			if (this.HasSpecification(specificationDefinition, SpecificationDefinition.Event))
			{
				list.Add("event");
			}
			string text = string.Join(" ", list.ToArray());
			if (!string.IsNullOrEmpty(text))
			{
				text += " ";
			}
			return text;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000D868 File Offset: 0x0000BA68
		protected virtual string GetProtectionSpecifications(SpecificationDefinition specificationDefinition)
		{
			string text = this.GetSpecifications(specificationDefinition & SpecificationDefinition.ProtectionClass);
			if (string.IsNullOrEmpty(text))
			{
				text = "public ";
			}
			return text;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000D89C File Offset: 0x0000BA9C
		protected virtual string GetInheritanceSpecifications(SpecificationDefinition specificationDefinition)
		{
			return this.GetSpecifications(specificationDefinition & SpecificationDefinition.InheritanceClass);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000D8BC File Offset: 0x0000BABC
		protected virtual string GetDomainSpecifications(SpecificationDefinition specificationDefinition)
		{
			return this.GetSpecifications(specificationDefinition & SpecificationDefinition.DomainClass);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000D8DC File Offset: 0x0000BADC
		protected virtual string GetDirectionSpecifications(SpecificationDefinition specificationDefinition)
		{
			return this.GetSpecifications(specificationDefinition & SpecificationDefinition.DirectionClass);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000D8FC File Offset: 0x0000BAFC
		protected virtual string GetAttribute(AttributeDefinition attributeDefinition)
		{
			string result;
			if (attributeDefinition.Members.Count == 0)
			{
				result = string.Format("[{0}]", attributeDefinition.Name);
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				stringBuilder.AppendFormat("[{0}(", attributeDefinition.Name);
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, object> keyValuePair in attributeDefinition.Members)
				{
					list.Add(string.Format("{0} = {1}", keyValuePair.Key, this.GetLiteralValue(keyValuePair.Value)));
				}
				stringBuilder.Append(string.Join(", ", list.ToArray()));
				stringBuilder.Append(")]");
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		public override string GetGenericName(string baseName, string type)
		{
			return string.Format("{0}<{1}>", baseName, type);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000DA18 File Offset: 0x0000BC18
		public override string GetCastExpression(string value, string castType, bool hardCast)
		{
			string format = hardCast ? "({1}){0}" : "{0} as {1}";
			return string.Format(format, value, castType);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000DA44 File Offset: 0x0000BC44
		public override string GetLiteralValue(object value)
		{
			string result;
			if (value is bool)
			{
				result = (((bool)value) ? "true" : "false");
			}
			else if (value is string)
			{
				result = string.Format("\"{0}\"", ((string)value).Replace("\"", "\\\""));
			}
			else
			{
				result = base.GetLiteralValue(value);
			}
			return result;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000DAB8 File Offset: 0x0000BCB8
		public virtual string GetTypeNickName(Type type)
		{
			string result;
			if (type == typeof(char))
			{
				result = "char";
			}
			else if (type == typeof(string))
			{
				result = "string";
			}
			else if (type == typeof(byte))
			{
				result = "byte";
			}
			else if (type == typeof(sbyte))
			{
				result = "sbyte";
			}
			else if (type == typeof(short))
			{
				result = "short";
			}
			else if (type == typeof(ushort))
			{
				result = "ushort";
			}
			else if (type == typeof(int))
			{
				result = "int";
			}
			else if (type == typeof(uint))
			{
				result = "uint";
			}
			else if (type == typeof(long))
			{
				result = "long";
			}
			else if (type == typeof(ulong))
			{
				result = "ulong";
			}
			else if (type == typeof(float))
			{
				result = "float";
			}
			else if (type == typeof(double))
			{
				result = "double";
			}
			else if (type == typeof(decimal))
			{
				result = "decimal";
			}
			else if (type == typeof(bool))
			{
				result = "bool";
			}
			else if (type == typeof(object))
			{
				result = "object";
			}
			else
			{
				result = type.FullName;
			}
			return result;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000DC94 File Offset: 0x0000BE94
		protected virtual bool IsKeyword(string name)
		{
			return CSCodeWriter.Keywords.Contains(name);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000DCB4 File Offset: 0x0000BEB4
		public override string GetVariableExpression(string name)
		{
			string result;
			if (this.IsKeyword(name))
			{
				result = "@" + name;
			}
			else
			{
				result = name;
			}
			return result;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000DCE4 File Offset: 0x0000BEE4
		public override string GetLiteralType(Type type)
		{
			string result;
			if (type == null)
			{
				result = null;
			}
			else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				result = string.Format("{0}?", this.GetTypeNickName(type.GetGenericArguments()[0]));
			}
			else
			{
				result = this.GetTypeNickName(type);
			}
			return result;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		public override string GetArray(string array, string literalIndex)
		{
			return string.Format("{0}[{1}]", array, literalIndex);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000DD6C File Offset: 0x0000BF6C
		public override string GetStatement(string expression)
		{
			return expression + ";";
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000DD8C File Offset: 0x0000BF8C
		public override string GetXOrExpression(string a, string b)
		{
			return string.Format("{0} ^ {1}", a, b);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000DDAC File Offset: 0x0000BFAC
		public override string GetAndExpression(string a, string b)
		{
			return string.Format("{0} && {1}", a, b);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		public override string GetPropertySetValueExpression()
		{
			return "value";
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000DDE4 File Offset: 0x0000BFE4
		public override string GetNullExpression()
		{
			return "null";
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000DDFC File Offset: 0x0000BFFC
		public override string GetDifferentExpression(string a, string b)
		{
			return string.Format("{0} != {1}", a, b);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000DE1C File Offset: 0x0000C01C
		public override string GetEqualExpression(string a, string b)
		{
			return string.Format("{0} == {1}", a, b);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000DE3C File Offset: 0x0000C03C
		public override string GetTernaryExpression(string conditionExpression, string trueExpression, string falseExpression)
		{
			return string.Format("{0} ? {1} : {2}", conditionExpression, trueExpression, falseExpression);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000DE5C File Offset: 0x0000C05C
		public override string GetNullValueExpression(string literalType)
		{
			return string.Format("default({0})", literalType);
		}

		// Token: 0x04000081 RID: 129
		private readonly bool trimSpaces;

		// Token: 0x04000082 RID: 130
		protected static readonly string[] Keywords = new string[]
		{
			"int",
			"uint",
			"ubyte",
			"byte",
			"short",
			"ushort",
			"char",
			"decimal",
			"float",
			"double",
			"string",
			"DateTime",
			"void",
			"object",
			"private",
			"protected",
			"public",
			"internal",
			"override",
			"virtual",
			"abstract",
			"partial",
			"static",
			"sealed",
			"readonly",
			"class",
			"struct",
			"namespace",
			"enum",
			"interface",
			"using",
			"const",
			"enum",
			"return",
			"if",
			"while",
			"for",
			"foreach",
			"yield",
			"break",
			"goto",
			"switch",
			"case",
			"default",
			"as",
			"catch",
			"continue",
			"default",
			"delegate",
			"do",
			"else",
			"false",
			"true",
			"fixed",
			"finally",
			"in",
			"is",
			"lock",
			"new",
			"null",
			"out",
			"ref",
			"sizeof",
			"stackalloc",
			"throw",
			"typeof"
		};
	}
}
