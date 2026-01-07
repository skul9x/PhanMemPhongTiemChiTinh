using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DbMetal.Generator
{
	// Token: 0x0200002B RID: 43
	public abstract class CodeWriter : TextWriter
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000C9BC File Offset: 0x0000ABBC
		public override Encoding Encoding
		{
			get
			{
				return this.TextWriter.Encoding;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		// (set) Token: 0x06000187 RID: 391 RVA: 0x0000C9F3 File Offset: 0x0000ABF3
		public string IndentationPattern { get; set; }

		// Token: 0x06000188 RID: 392 RVA: 0x0000C9FC File Offset: 0x0000ABFC
		protected CodeWriter(TextWriter textWriter)
		{
			this.IndentationPattern = "\t";
			this.TextWriter = textWriter;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000CA34 File Offset: 0x0000AC34
		protected bool IsFullLine()
		{
			int num = this.buffer.Length - this.CoreNewLine.Length;
			bool result;
			if (num < 0)
			{
				result = false;
			}
			else
			{
				for (int i = 0; i < this.CoreNewLine.Length; i++)
				{
					if (this.buffer[num + i] != this.CoreNewLine[i])
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000CAA4 File Offset: 0x0000ACA4
		protected string GetLine()
		{
			string result = this.buffer.ToString();
			this.buffer.Remove(0, this.buffer.Length);
			return result;
		}

		// Token: 0x0600018B RID: 395
		protected abstract bool MustIndent(string line);

		// Token: 0x0600018C RID: 396
		protected abstract bool MustUnindent(string line);

		// Token: 0x0600018D RID: 397 RVA: 0x0000CADC File Offset: 0x0000ACDC
		public override void Write(char value)
		{
			this.buffer.Append(value);
			if (this.IsFullLine())
			{
				string line = this.GetLine();
				string text = this.Trim(line);
				if (this.MustUnindent(text))
				{
					this.currentindentation--;
				}
				this.WriteLine(text, this.currentindentation);
				if (this.MustIndent(text))
				{
					this.currentindentation++;
				}
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		protected virtual string Trim(string line)
		{
			return line.Trim();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000CB74 File Offset: 0x0000AD74
		protected virtual void WriteLine(string rawLine, int indentation)
		{
			if (!string.IsNullOrEmpty(rawLine))
			{
				for (int i = 0; i < indentation; i++)
				{
					this.TextWriter.Write(this.IndentationPattern);
				}
			}
			this.TextWriter.WriteLine(rawLine);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000CBC0 File Offset: 0x0000ADC0
		public virtual string GetEnumType(string name)
		{
			return name;
		}

		// Token: 0x06000191 RID: 401
		public abstract IDisposable WriteEnum(SpecificationDefinition specificationDefinition, string name);

		// Token: 0x06000192 RID: 402 RVA: 0x0000CBEC File Offset: 0x0000ADEC
		public virtual void WriteEnum(SpecificationDefinition specificationDefinition, string name, IDictionary<string, int> values)
		{
			using (this.WriteEnum(specificationDefinition, name))
			{
				IOrderedEnumerable<KeyValuePair<string, int>> orderedEnumerable = from nv in values
				orderby nv.Value
				select nv;
				int num = 1;
				foreach (KeyValuePair<string, int> keyValuePair in orderedEnumerable)
				{
					if (keyValuePair.Value == num)
					{
						this.WriteLine(string.Format("{0},", keyValuePair.Key));
					}
					else
					{
						num = keyValuePair.Value;
						this.WriteLine(string.Format("{0} = {1},", keyValuePair.Key, keyValuePair.Value));
					}
					num++;
				}
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000CCF8 File Offset: 0x0000AEF8
		protected IDisposable EndAction(Action end)
		{
			return new CodeWriter.NestedInstruction(end);
		}

		// Token: 0x06000194 RID: 404
		public abstract void WriteCommentLine(string line);

		// Token: 0x06000195 RID: 405 RVA: 0x0000CD10 File Offset: 0x0000AF10
		public virtual void WriteCommentLines(string comments)
		{
			string[] array = comments.Split(new char[]
			{
				'\n'
			});
			foreach (string text in array)
			{
				this.WriteCommentLine(text.TrimEnd(new char[0]));
			}
		}

		// Token: 0x06000196 RID: 406
		public abstract void WriteUsingNamespace(string name);

		// Token: 0x06000197 RID: 407
		public abstract IDisposable WriteNamespace(string name);

		// Token: 0x06000198 RID: 408
		public abstract IDisposable WriteClass(SpecificationDefinition specificationDefinition, string name, string baseClass, params string[] interfaces);

		// Token: 0x06000199 RID: 409
		public abstract IDisposable WriteClassInfor(SpecificationDefinition specificationDefinition, string name, string baseClass, params string[] interfaces);

		// Token: 0x0600019A RID: 410
		public abstract IDisposable WriteRegion(string name);

		// Token: 0x0600019B RID: 411
		public abstract IDisposable WriteAttribute(AttributeDefinition attributeDefinition);

		// Token: 0x0600019C RID: 412
		public abstract IDisposable WriteCtor(SpecificationDefinition specificationDefinition, string name, ParameterDefinition[] parameters, IList<string> baseCallParameters);

		// Token: 0x0600019D RID: 413
		public abstract IDisposable WriteMethod(SpecificationDefinition specificationDefinition, string name, Type returnType, params ParameterDefinition[] parameters);

		// Token: 0x0600019E RID: 414
		public abstract IDisposable WriteProperty(SpecificationDefinition specificationDefinition, string name, string propertyType);

		// Token: 0x0600019F RID: 415
		public abstract IDisposable WritePropertyGet();

		// Token: 0x060001A0 RID: 416
		public abstract IDisposable WritePropertySet();

		// Token: 0x060001A1 RID: 417
		public abstract void WritePropertyWithBackingField(SpecificationDefinition specificationDefinition, string name, string propertyType, bool privateSetter);

		// Token: 0x060001A2 RID: 418 RVA: 0x0000CD67 File Offset: 0x0000AF67
		public virtual void WritePropertyWithBackingField(SpecificationDefinition specificationDefinition, string name, string propertyType)
		{
			this.WritePropertyWithBackingField(specificationDefinition, name, propertyType, false);
		}

		// Token: 0x060001A3 RID: 419
		public abstract void WriteField(SpecificationDefinition specificationDefinition, string name, string fieldType);

		// Token: 0x060001A4 RID: 420
		public abstract void WriteEvent(SpecificationDefinition specificationDefinition, string name, string eventDelegate);

		// Token: 0x060001A5 RID: 421
		public abstract IDisposable WriteIf(string expression);

		// Token: 0x060001A6 RID: 422
		public abstract string GetCastExpression(string value, string castType, bool hardCast);

		// Token: 0x060001A7 RID: 423 RVA: 0x0000CD78 File Offset: 0x0000AF78
		public virtual string GetLiteralValue(object value)
		{
			string result;
			if (value == null)
			{
				result = this.GetNullExpression();
			}
			else if (value is string)
			{
				result = string.Format("\"{0}\"", value);
			}
			else
			{
				result = value.ToString();
			}
			return result;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		public virtual string GetLiteralType(Type type)
		{
			return type.FullName;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000CDDC File Offset: 0x0000AFDC
		public virtual string GetMemberExpression(string obj, string member)
		{
			return string.Format("{0}.{1}", obj, member);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000CDFC File Offset: 0x0000AFFC
		public virtual string GetReturnStatement(string expression)
		{
			string statement;
			if (expression == null)
			{
				statement = this.GetStatement("return");
			}
			else
			{
				statement = this.GetStatement(string.Format("return {0}", expression));
			}
			return statement;
		}

		// Token: 0x060001AB RID: 427
		public abstract string GetVariableExpression(string name);

		// Token: 0x060001AC RID: 428 RVA: 0x0000CE38 File Offset: 0x0000B038
		public virtual string GetNewExpression(string ctor)
		{
			return string.Format("new {0}", ctor);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000CE58 File Offset: 0x0000B058
		public virtual string GetThisExpression()
		{
			return "this";
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000CE70 File Offset: 0x0000B070
		public virtual string GetDeclarationExpression(string variable, string type)
		{
			return string.Format("{0} {1}", type, variable);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000CE90 File Offset: 0x0000B090
		public virtual string GetAssignmentExpression(string variable, string expression)
		{
			return string.Format("{0} = {1}", variable, expression);
		}

		// Token: 0x060001B0 RID: 432
		public abstract string GetArray(string array, string literalIndex);

		// Token: 0x060001B1 RID: 433 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
		public virtual string GetMethodCallExpression(string method, params string[] literalParameters)
		{
			return string.Format("{0}({1})", method, string.Join(", ", literalParameters));
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		public virtual string GetStatement(string expression)
		{
			return expression;
		}

		// Token: 0x060001B3 RID: 435
		public abstract string GetPropertySetValueExpression();

		// Token: 0x060001B4 RID: 436
		public abstract string GetNullExpression();

		// Token: 0x060001B5 RID: 437
		public abstract string GetGenericName(string baseName, string type);

		// Token: 0x060001B6 RID: 438
		public abstract string GetDifferentExpression(string a, string b);

		// Token: 0x060001B7 RID: 439
		public abstract string GetEqualExpression(string a, string b);

		// Token: 0x060001B8 RID: 440
		public abstract string GetXOrExpression(string a, string b);

		// Token: 0x060001B9 RID: 441
		public abstract string GetAndExpression(string a, string b);

		// Token: 0x060001BA RID: 442
		public abstract string GetTernaryExpression(string conditionExpression, string trueExpression, string falseExpression);

		// Token: 0x060001BB RID: 443
		public abstract string GetNullValueExpression(string literalType);

		// Token: 0x0400007B RID: 123
		private readonly StringBuilder buffer = new StringBuilder(10240);

		// Token: 0x0400007C RID: 124
		private int currentindentation = 0;

		// Token: 0x0400007D RID: 125
		protected TextWriter TextWriter;

		// Token: 0x0200002C RID: 44
		protected class NestedInstruction : IDisposable
		{
			// Token: 0x060001BD RID: 445 RVA: 0x0000CEEB File Offset: 0x0000B0EB
			public NestedInstruction(Action end)
			{
				this.endAction = end;
			}

			// Token: 0x060001BE RID: 446 RVA: 0x0000CEFD File Offset: 0x0000B0FD
			public void Dispose()
			{
				this.endAction();
			}

			// Token: 0x04000080 RID: 128
			private readonly Action endAction;
		}
	}
}
