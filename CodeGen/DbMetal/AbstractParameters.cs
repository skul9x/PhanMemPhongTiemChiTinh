using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using DbLinq.Util;
using DbMetal.Utility;

namespace DbMetal
{
	// Token: 0x02000014 RID: 20
	public abstract class AbstractParameters
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00009C44 File Offset: 0x00007E44
		private bool IsParameter(string arg, string switchPrefix, out string parameterName, out string parameterValue)
		{
			bool result;
			if (arg.StartsWith(switchPrefix))
			{
				result = true;
				string text = arg.Substring(switchPrefix.Length);
				int num = text.IndexOfAny(new char[]
				{
					':',
					'='
				});
				if (num >= 0)
				{
					parameterName = text.Substring(0, num);
					parameterValue = text.Substring(num + 1).Trim(new char[]
					{
						'"'
					});
				}
				else if (text.EndsWith("+"))
				{
					parameterName = text.Substring(0, text.Length - 1);
					parameterValue = "+";
				}
				else if (text.EndsWith("-"))
				{
					parameterName = text.Substring(0, text.Length - 1);
					parameterValue = "-";
				}
				else if (text.StartsWith("no-"))
				{
					parameterName = text.Substring(3);
					parameterValue = "-";
				}
				else
				{
					parameterName = text;
					parameterValue = null;
				}
			}
			else
			{
				result = false;
				parameterName = null;
				parameterValue = null;
			}
			return result;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00009D78 File Offset: 0x00007F78
		protected bool IsParameter(string arg, out string parameterName, out string parameterValue)
		{
			return this.IsParameter(arg, "--", out parameterName, out parameterValue) || this.IsParameter(arg, "-", out parameterName, out parameterValue) || this.IsParameter(arg, "/", out parameterName, out parameterValue);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00009DBC File Offset: 0x00007FBC
		protected object GetValue(string value, Type targetType)
		{
			object result;
			if (typeof(bool).IsAssignableFrom(targetType))
			{
				if (value == null || value == "+")
				{
					result = true;
				}
				else if (value == "-")
				{
					result = false;
				}
				else
				{
					result = Convert.ToBoolean(value);
				}
			}
			else
			{
				result = Convert.ChangeType(value, targetType);
			}
			return result;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00009E6C File Offset: 0x0000806C
		protected virtual MemberInfo FindParameter(string name, Type type)
		{
			BindingFlags bindingAttr = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy;
			MemberInfo[] array = type.GetMember(name, bindingAttr);
			MemberInfo result;
			if (array.Length > 0)
			{
				result = array[0];
			}
			else
			{
				array = type.GetMembers();
				foreach (MemberInfo memberInfo in array)
				{
					AbstractParameters.AlternateAttribute[] array3 = (AbstractParameters.AlternateAttribute[])memberInfo.GetCustomAttributes(typeof(AbstractParameters.AlternateAttribute), true);
					if (Array.Exists<AbstractParameters.AlternateAttribute>(array3, (AbstractParameters.AlternateAttribute a) => string.Compare(a.Name, name) == 0))
					{
						return memberInfo;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00009F2C File Offset: 0x0000812C
		protected virtual MemberInfo FindParameter(string name)
		{
			return this.FindParameter(name, base.GetType());
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00009F4C File Offset: 0x0000814C
		protected void SetParameter(string name, string value)
		{
			name = name.Trim();
			value = value.EvaluateEnvironment();
			MemberInfo memberInfo = this.FindParameter(name);
			if (memberInfo == null)
			{
				throw new ArgumentException(string.Format("Parameter {0} does not exist", name));
			}
			MemberInfoExtensions.SetMemberValue(memberInfo, this, this.GetValue(value, MemberInfoExtensions.GetMemberType(memberInfo)));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00009FA4 File Offset: 0x000081A4
		public void Load(IList<string> args)
		{
			foreach (string text in args)
			{
				string name;
				string value;
				if (this.IsParameter(text, out name, out value))
				{
					this.SetParameter(name, value);
				}
				else
				{
					this.Extra.Add(text);
				}
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000A024 File Offset: 0x00008224
		public AbstractParameters()
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000A03A File Offset: 0x0000823A
		public AbstractParameters(IList<string> args)
		{
			this.Load(args);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000A058 File Offset: 0x00008258
		public IList<string> ExtractArguments(string commandLine, char[] quotes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<string> list = new List<string>();
			char c = '\0';
			foreach (char c2 in commandLine)
			{
				if (c == '\0')
				{
					if (quotes.Contains(c2))
					{
						c = c2;
					}
					else if (char.IsSeparator(c2) && c == '\0')
					{
						if (stringBuilder.Length > 0)
						{
							list.Add(stringBuilder.ToString());
							stringBuilder = new StringBuilder();
						}
					}
					else
					{
						stringBuilder.Append(c2);
					}
				}
				else if (c2 == c)
				{
					c = '\0';
				}
				else
				{
					stringBuilder.Append(c2);
				}
			}
			if (stringBuilder.Length > 0)
			{
				list.Add(stringBuilder.ToString());
			}
			return list;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000A158 File Offset: 0x00008358
		public IList<string> ExtractArguments(string commandLine)
		{
			return this.ExtractArguments(commandLine, AbstractParameters.Quotes);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000A190 File Offset: 0x00008390
		public string[] GetArray(string list)
		{
			string[] result;
			if (string.IsNullOrEmpty(list))
			{
				result = new string[0];
			}
			else
			{
				result = (from entityInterface in list.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries)
				select entityInterface.Trim()).ToArray<string>();
			}
			return result;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000A1F8 File Offset: 0x000083F8
		protected IList<P> GetParameterBatch<P>(IList<string> args) where P : AbstractParameters, new()
		{
			return this.GetParameterBatch<P>(args, ".");
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000A218 File Offset: 0x00008418
		public IList<P> GetParameterBatch<P>(IList<string> args, string argsFileDirectory) where P : AbstractParameters, new()
		{
			List<P> list = new List<P>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			foreach (string text in args)
			{
				if (text.StartsWith("@"))
				{
					list3.Add(text.Substring(1));
				}
				else
				{
					list2.Add(text);
				}
			}
			if (list3.Count > 0)
			{
				foreach (string path in list3)
				{
					list.AddRange(this.GetParameterBatchFile<P>(list2, Path.Combine(argsFileDirectory, path)));
				}
			}
			else if (list2.Count > 0)
			{
				P item = Activator.CreateInstance<P>();
				item.Load(list2);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000A354 File Offset: 0x00008554
		private IList<P> GetParameterBatchFile<P>(IList<string> baseArgs, string argsList) where P : AbstractParameters, new()
		{
			List<P> list = new List<P>();
			string directoryName = Path.GetDirectoryName(argsList);
			using (StreamReader streamReader = File.OpenText(argsList))
			{
				while (!streamReader.EndOfStream)
				{
					string text = streamReader.ReadLine();
					if (!text.StartsWith("#"))
					{
						IList<string> collection = this.ExtractArguments(text);
						List<string> list2 = new List<string>(baseArgs);
						list2.AddRange(collection);
						list.AddRange(this.GetParameterBatch<P>(list2, directoryName));
					}
				}
			}
			return list;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000A400 File Offset: 0x00008600
		protected int TextWidth
		{
			get
			{
				return Console.BufferWidth;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000A417 File Offset: 0x00008617
		public void Write(string format, params object[] args)
		{
			Console.WriteLine(format, args);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000A422 File Offset: 0x00008622
		public void WriteLine()
		{
			Console.WriteLine();
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000A42C File Offset: 0x0000862C
		protected string ApplicationName
		{
			get
			{
				return Assembly.GetEntryAssembly().GetName().Name;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000A450 File Offset: 0x00008650
		protected Version ApplicationVersion
		{
			get
			{
				return Assembly.GetEntryAssembly().GetName().Version;
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000A474 File Offset: 0x00008674
		public void WriteHeader()
		{
			if (!this.headerWritten)
			{
				this.WriteHeaderContents();
				this.WriteLine();
				this.headerWritten = true;
			}
		}

		// Token: 0x060000C9 RID: 201
		protected abstract void WriteHeaderContents();

		// Token: 0x060000CA RID: 202
		public abstract void WriteSummary();

		// Token: 0x060000CB RID: 203 RVA: 0x0000A4A3 File Offset: 0x000086A3
		public virtual void WriteExamples()
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000A4A8 File Offset: 0x000086A8
		public virtual void WriteSyntax()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0} [options]", this.ApplicationName);
			foreach (AbstractParameters.FileName fileName in this.GetFiles())
			{
				if (fileName.Description.Mandatory)
				{
					stringBuilder.AppendFormat(" {0}", this.GetFileText(fileName));
				}
				else
				{
					stringBuilder.AppendFormat(" [{0}]", this.GetFileText(fileName));
				}
			}
			this.Write(stringBuilder.ToString(), new object[0]);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000A900 File Offset: 0x00008B00
		protected IEnumerable<AbstractParameters.Pair<string, T>> EnumerateOptions<T>() where T : Attribute
		{
			Type t = base.GetType();
			foreach (PropertyInfo propertyInfo in t.GetProperties())
			{
				T[] descriptions = (T[])propertyInfo.GetCustomAttributes(typeof(T), true);
				if (descriptions.Length == 1)
				{
					yield return new AbstractParameters.Pair<string, T>
					{
						First = propertyInfo.Name,
						Second = descriptions[0]
					};
				}
			}
			foreach (FieldInfo fieldInfo in t.GetFields())
			{
				T[] descriptions2 = (T[])fieldInfo.GetCustomAttributes(typeof(T), true);
				if (descriptions2.Length == 1)
				{
					yield return new AbstractParameters.Pair<string, T>
					{
						First = fieldInfo.Name,
						Second = descriptions2[0]
					};
				}
			}
			yield break;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000AB60 File Offset: 0x00008D60
		protected IEnumerable<AbstractParameters.Option> EnumerateOptions()
		{
			foreach (AbstractParameters.Pair<string, AbstractParameters.OptionAttribute> pair in this.EnumerateOptions<AbstractParameters.OptionAttribute>())
			{
				yield return new AbstractParameters.Option
				{
					Name = pair.First,
					Description = pair.Second
				};
			}
			yield break;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000AE00 File Offset: 0x00009000
		protected IEnumerable<AbstractParameters.FileName> GetFiles()
		{
			foreach (AbstractParameters.Pair<string, AbstractParameters.FileAttribute> pair in from p in this.EnumerateOptions<AbstractParameters.FileAttribute>()
			orderby p.Second.Mandatory
			select p)
			{
				yield return new AbstractParameters.FileName
				{
					Name = pair.First,
					Description = pair.Second
				};
			}
			yield break;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000AE24 File Offset: 0x00009024
		protected IDictionary<int, IList<AbstractParameters.Option>> GetOptions()
		{
			Dictionary<int, IList<AbstractParameters.Option>> dictionary = new Dictionary<int, IList<AbstractParameters.Option>>();
			foreach (AbstractParameters.Option option in this.EnumerateOptions())
			{
				if (!dictionary.ContainsKey(option.Description.Group))
				{
					dictionary[option.Description.Group] = new List<AbstractParameters.Option>();
				}
				dictionary[option.Description.Group].Add(option);
			}
			return dictionary;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000AECC File Offset: 0x000090CC
		protected virtual string GetOptionText(AbstractParameters.Option option)
		{
			string text = option.Name[0].ToString().ToLower() + option.Name.Substring(1);
			string result;
			if (string.IsNullOrEmpty(option.Description.ValueName))
			{
				result = text;
			}
			else
			{
				result = string.Format("{0}:<{1}>", text, option.Description.ValueName);
			}
			return result;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000AF3C File Offset: 0x0000913C
		protected virtual string GetFileText(AbstractParameters.FileName fileName)
		{
			return string.Format("<{0}>", fileName.Description.Name);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000AF64 File Offset: 0x00009164
		private int GetMaximumLength(IDictionary<int, IList<AbstractParameters.Option>> options, IEnumerable<AbstractParameters.FileName> files)
		{
			int num = 0;
			foreach (IList<AbstractParameters.Option> list in options.Values)
			{
				foreach (AbstractParameters.Option option in list)
				{
					string optionText = this.GetOptionText(option);
					int length = optionText.Length;
					if (length > num)
					{
						num = length;
					}
				}
			}
			foreach (AbstractParameters.FileName fileName in files)
			{
				string fileText = this.GetFileText(fileName);
				int length = fileText.Length;
				if (length > num)
				{
					num = length;
				}
			}
			return num;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000B09C File Offset: 0x0000929C
		protected string[] SplitText(string text, int width)
		{
			List<string> list = new List<string>(new string[]
			{
				""
			});
			string[] array = text.Split(new char[]
			{
				' '
			});
			foreach (string text2 in array)
			{
				string text3 = list.Last<string>();
				if (text3.Length == 0)
				{
					list[list.Count - 1] = text2;
				}
				else if (text3.Length + text2.Length + 1 < width)
				{
					list[list.Count - 1] = text3 + " " + text2;
				}
				else
				{
					list.Add(text2);
				}
			}
			return list.ToArray();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000B17C File Offset: 0x0000937C
		protected void WriteOption(string firstLine, string text)
		{
			int width = this.TextWidth - firstLine.Length - 2;
			string[] array = this.SplitText(text, width);
			string text2 = string.Empty.PadRight(firstLine.Length);
			for (int i = 0; i < array.Length; i++)
			{
				this.Write("{0} {1}", new object[]
				{
					(i == 0) ? firstLine : text2,
					array[i]
				});
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000B220 File Offset: 0x00009420
		protected void WriteOptions()
		{
			IDictionary<int, IList<AbstractParameters.Option>> options = this.GetOptions();
			IEnumerable<AbstractParameters.FileName> files = this.GetFiles();
			int maximumLength = this.GetMaximumLength(options, files);
			this.Write("Options:", new object[0]);
			foreach (int key in from k in options.Keys
			orderby k
			select k)
			{
				IList<AbstractParameters.Option> source = options[key];
				foreach (AbstractParameters.Option option in source.OrderBy((AbstractParameters.Option o) => o.Name))
				{
					this.WriteOption(string.Format("  /{0}", this.GetOptionText(option).PadRight(maximumLength)), option.Description.Text);
				}
				this.WriteLine();
			}
			foreach (AbstractParameters.FileName fileName in files)
			{
				this.WriteOption(string.Format("  {0}", this.GetFileText(fileName).PadRight(maximumLength + 1)), fileName.Description.Text);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000B3E8 File Offset: 0x000095E8
		public void WriteHelp()
		{
			this.WriteHeader();
			this.WriteSyntax();
			this.WriteLine();
			this.WriteSummary();
			this.WriteLine();
			this.WriteOptions();
			this.WriteLine();
			this.WriteExamples();
		}

		// Token: 0x04000036 RID: 54
		public readonly IList<string> Extra = new List<string>();

		// Token: 0x04000037 RID: 55
		private static readonly char[] Quotes = new char[]
		{
			'\'',
			'"'
		};

		// Token: 0x04000038 RID: 56
		private bool headerWritten;

		// Token: 0x02000015 RID: 21
		public class OptionAttribute : Attribute
		{
			// Token: 0x17000013 RID: 19
			// (get) Token: 0x060000DD RID: 221 RVA: 0x0000B448 File Offset: 0x00009648
			// (set) Token: 0x060000DE RID: 222 RVA: 0x0000B45F File Offset: 0x0000965F
			public int Group { get; set; }

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x060000DF RID: 223 RVA: 0x0000B468 File Offset: 0x00009668
			// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000B47F File Offset: 0x0000967F
			public string Text { get; set; }

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000B488 File Offset: 0x00009688
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000B49F File Offset: 0x0000969F
			public string ValueName { get; set; }

			// Token: 0x060000E3 RID: 227 RVA: 0x0000B4A8 File Offset: 0x000096A8
			public OptionAttribute(string text)
			{
				this.Text = text;
			}
		}

		// Token: 0x02000016 RID: 22
		public class FileAttribute : Attribute
		{
			// Token: 0x17000016 RID: 22
			// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000B4BC File Offset: 0x000096BC
			// (set) Token: 0x060000E5 RID: 229 RVA: 0x0000B4D3 File Offset: 0x000096D3
			public bool Mandatory { get; set; }

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000B4DC File Offset: 0x000096DC
			// (set) Token: 0x060000E7 RID: 231 RVA: 0x0000B4F3 File Offset: 0x000096F3
			public string Name { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000B4FC File Offset: 0x000096FC
			// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000B513 File Offset: 0x00009713
			public string Text { get; set; }

			// Token: 0x060000EA RID: 234 RVA: 0x0000B51C File Offset: 0x0000971C
			public FileAttribute(string name, string text)
			{
				this.Name = name;
				this.Text = text;
			}
		}

		// Token: 0x02000017 RID: 23
		public class AlternateAttribute : Attribute
		{
			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060000EB RID: 235 RVA: 0x0000B538 File Offset: 0x00009738
			// (set) Token: 0x060000EC RID: 236 RVA: 0x0000B54F File Offset: 0x0000974F
			public string Name { get; set; }

			// Token: 0x060000ED RID: 237 RVA: 0x0000B558 File Offset: 0x00009758
			public AlternateAttribute(string name)
			{
				this.Name = name;
			}
		}

		// Token: 0x02000018 RID: 24
		protected class Option
		{
			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060000EE RID: 238 RVA: 0x0000B56C File Offset: 0x0000976C
			// (set) Token: 0x060000EF RID: 239 RVA: 0x0000B583 File Offset: 0x00009783
			public string Name { get; set; }

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000B58C File Offset: 0x0000978C
			// (set) Token: 0x060000F1 RID: 241 RVA: 0x0000B5A3 File Offset: 0x000097A3
			public AbstractParameters.OptionAttribute Description { get; set; }
		}

		// Token: 0x02000019 RID: 25
		protected class FileName
		{
			// Token: 0x1700001C RID: 28
			// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000B5B4 File Offset: 0x000097B4
			// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000B5CB File Offset: 0x000097CB
			public string Name { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000B5D4 File Offset: 0x000097D4
			// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000B5EB File Offset: 0x000097EB
			public AbstractParameters.FileAttribute Description { get; set; }
		}

		// Token: 0x0200001A RID: 26
		protected class Pair<A, B>
		{
			// Token: 0x1700001E RID: 30
			// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000B5FC File Offset: 0x000097FC
			// (set) Token: 0x060000F9 RID: 249 RVA: 0x0000B613 File Offset: 0x00009813
			public A First { get; set; }

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060000FA RID: 250 RVA: 0x0000B61C File Offset: 0x0000981C
			// (set) Token: 0x060000FB RID: 251 RVA: 0x0000B633 File Offset: 0x00009833
			public B Second { get; set; }
		}
	}
}
