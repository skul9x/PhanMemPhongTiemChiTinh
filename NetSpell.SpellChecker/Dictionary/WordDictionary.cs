using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms.Design;
using NetSpell.SpellChecker.Dictionary.Affix;
using NetSpell.SpellChecker.Dictionary.Phonetic;

namespace NetSpell.SpellChecker.Dictionary
{
	// Token: 0x02000002 RID: 2
	[ToolboxBitmap(typeof(WordDictionary), "Dictionary.bmp")]
	public class WordDictionary : Component
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public WordDictionary()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002198 File Offset: 0x00001198
		public WordDictionary(IContainer container)
		{
			container.Add(this);
			this.InitializeComponent();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002268 File Offset: 0x00001268
		private void LoadUserFile()
		{
			this._userWords.Clear();
			if (!this.EnableUserFile)
			{
				return;
			}
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NetSpell");
			string text = Path.Combine(path, this._userFile);
			if (File.Exists(text))
			{
				TraceWriter.TraceInfo("Loading User Dictionary:{0}", new object[]
				{
					text
				});
				FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.ReadWrite);
				StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
				while (streamReader.Peek() >= 0)
				{
					string text2 = streamReader.ReadLine().Trim();
					if (text2.Length > 0)
					{
						this._userWords.Add(text2, text2);
					}
				}
				fileStream.Close();
				streamReader.Close();
				TraceWriter.TraceInfo("Loaded User Dictionary; Words:{0}", new object[]
				{
					this._userWords.Count
				});
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002348 File Offset: 0x00001348
		private void SaveUserFile()
		{
			if (!this.EnableUserFile)
			{
				return;
			}
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NetSpell");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = Path.Combine(text, this._userFile);
			TraceWriter.TraceInfo("Saving User Dictionary:{0}", new object[]
			{
				text2
			});
			FileStream fileStream = new FileStream(text2, FileMode.Create, FileAccess.Write);
			StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8);
			streamWriter.NewLine = "\n";
			foreach (object obj in this._userWords.Keys)
			{
				string value = (string)obj;
				streamWriter.WriteLine(value);
			}
			streamWriter.Close();
			fileStream.Close();
			TraceWriter.TraceInfo("Saved User Dictionary; Words:{0}", new object[]
			{
				this._userWords.Count
			});
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002460 File Offset: 0x00001460
		private bool VerifyAffixKey(string word, char affixKey)
		{
			Word word2 = (Word)this.BaseWords[word];
			ArrayList arrayList = new ArrayList(word2.AffixKeys.ToCharArray());
			return arrayList.Contains(affixKey);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000249C File Offset: 0x0000149C
		public void Add(string word)
		{
			this._userWords.Add(word, word);
			this.SaveUserFile();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000024BC File Offset: 0x000014BC
		public void Clear()
		{
			this._userWords.Clear();
			this.SaveUserFile();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000024DC File Offset: 0x000014DC
		public bool Contains(string word)
		{
			this._possibleBaseWords.Clear();
			if (this._userWords.Contains(word))
			{
				TraceWriter.TraceVerbose("Word Found in User Dictionary: {0}", new object[]
				{
					word
				});
				return true;
			}
			if (this._baseWords.Contains(word))
			{
				TraceWriter.TraceVerbose("Word Found in Base Words: {0}", new object[]
				{
					word
				});
				return true;
			}
			ArrayList arrayList = new ArrayList();
			arrayList.Add(word);
			foreach (object obj in this.SuffixRules.Values)
			{
				AffixRule affixRule = (AffixRule)obj;
				foreach (AffixEntry entry in affixRule.AffixEntries)
				{
					string text = AffixUtility.RemoveSuffix(word, entry);
					if (text != word)
					{
						if (this._baseWords.Contains(text) && this.VerifyAffixKey(text, affixRule.Name[0]))
						{
							TraceWriter.TraceVerbose("Word Found With Base Words: {0}; Suffix Key: {1}", new object[]
							{
								text,
								affixRule.Name[0]
							});
							return true;
						}
						if (affixRule.AllowCombine)
						{
							arrayList.Add(text);
						}
						else
						{
							this._possibleBaseWords.Add(text);
						}
					}
				}
			}
			this._possibleBaseWords.AddRange(arrayList);
			foreach (object obj2 in this.PrefixRules.Values)
			{
				AffixRule affixRule2 = (AffixRule)obj2;
				foreach (AffixEntry entry2 in affixRule2.AffixEntries)
				{
					foreach (object obj3 in arrayList)
					{
						string text2 = (string)obj3;
						string text3 = AffixUtility.RemovePrefix(text2, entry2);
						if (text3 != text2)
						{
							if (this._baseWords.Contains(text3) && this.VerifyAffixKey(text3, affixRule2.Name[0]))
							{
								TraceWriter.TraceVerbose("Word Found With Base Words: {0}; Prefix Key: {1}", new object[]
								{
									text3,
									affixRule2.Name[0]
								});
								return true;
							}
							this._possibleBaseWords.Add(text3);
						}
					}
				}
			}
			TraceWriter.TraceVerbose("Possible Base Words: {0}", new object[]
			{
				this._possibleBaseWords.Count
			});
			return false;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000285C File Offset: 0x0000185C
		public ArrayList ExpandWord(Word word)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			arrayList.Add(word.Text);
			string text = "";
			foreach (char c in word.AffixKeys)
			{
				if (this._suffixRules.ContainsKey(c.ToString(CultureInfo.CurrentUICulture)))
				{
					AffixRule affixRule = this._suffixRules[c.ToString(CultureInfo.CurrentUICulture)];
					string text3 = AffixUtility.AddSuffix(word.Text, affixRule);
					if (text3 != word.Text)
					{
						if (affixRule.AllowCombine)
						{
							arrayList.Add(text3);
						}
						else
						{
							arrayList2.Add(text3);
						}
					}
				}
				else if (this._prefixRules.ContainsKey(c.ToString(CultureInfo.CurrentUICulture)))
				{
					text += c.ToString(CultureInfo.CurrentUICulture);
				}
			}
			foreach (char c2 in text)
			{
				AffixRule rule = this._prefixRules[c2.ToString(CultureInfo.CurrentUICulture)];
				foreach (object obj in arrayList)
				{
					string text4 = (string)obj;
					string text5 = AffixUtility.AddPrefix(text4, rule);
					if (text5 != text4)
					{
						arrayList2.Add(text5);
					}
				}
			}
			arrayList2.AddRange(arrayList);
			TraceWriter.TraceVerbose("Word Expanded: {0}; Child Words: {1}", new object[]
			{
				word.Text,
				arrayList2.Count
			});
			return arrayList2;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002A3C File Offset: 0x00001A3C
		public void Initialize()
		{
			this._baseWords.Clear();
			this._replaceCharacters.Clear();
			this._prefixRules.Clear();
			this._suffixRules.Clear();
			this._phoneticRules.Clear();
			this._tryCharacters = "";
			Regex regex = new Regex("[^\\s]+", RegexOptions.Compiled);
			string text = "";
			AffixRule affixRule = null;
			string text2 = Path.Combine(this._dictionaryFolder, this._dictionaryFile);
			TraceWriter.TraceInfo("Loading Dictionary:{0}", new object[]
			{
				text2
			});
			FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.Read);
			StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
			while (streamReader.Peek() >= 0)
			{
				string text3 = streamReader.ReadLine().Trim();
				if (text3.Length > 0)
				{
					string text4;
					if ((text4 = text3) != null)
					{
						text4 = string.IsInterned(text4);
						if (text4 == "[Copyright]" || text4 == "[Try]" || text4 == "[Replace]" || text4 == "[Prefix]" || text4 == "[Suffix]" || text4 == "[Phonetic]" || text4 == "[Words]")
						{
							text = text3;
							continue;
						}
					}
					if ((text4 = text) != null)
					{
						text4 = string.IsInterned(text4);
						if (text4 != "[Copyright]")
						{
							if (text4 != "[Try]")
							{
								if (text4 != "[Replace]")
								{
									if (text4 != "[Prefix]" && text4 != "[Suffix]")
									{
										if (text4 != "[Phonetic]")
										{
											if (text4 == "[Words]")
											{
												string[] array = text3.Split(new char[]
												{
													'/'
												});
												Word word = new Word();
												word.Text = array[0];
												if (array.Length >= 2)
												{
													word.AffixKeys = array[1];
												}
												if (array.Length >= 3)
												{
													word.PhoneticCode = array[2];
												}
												this.BaseWords.Add(word.Text, word);
											}
										}
										else
										{
											MatchCollection matchCollection = regex.Matches(text3);
											if (matchCollection.Count >= 2)
											{
												PhoneticRule phoneticRule = new PhoneticRule();
												PhoneticUtility.EncodeRule(matchCollection[0].Value, ref phoneticRule);
												phoneticRule.ReplaceString = matchCollection[1].Value;
												this._phoneticRules.Add(phoneticRule);
											}
										}
									}
									else
									{
										MatchCollection matchCollection = regex.Matches(text3);
										if (matchCollection.Count == 3)
										{
											affixRule = new AffixRule();
											affixRule.Name = matchCollection[0].Value;
											if (matchCollection[1].Value == "Y")
											{
												affixRule.AllowCombine = true;
											}
											if (text == "[Prefix]")
											{
												this.PrefixRules.Add(affixRule.Name, affixRule);
											}
											else
											{
												this.SuffixRules.Add(affixRule.Name, affixRule);
											}
										}
										else if (matchCollection.Count == 4 && affixRule.Name == matchCollection[0].Value)
										{
											AffixEntry affixEntry = new AffixEntry();
											if (matchCollection[1].Value != "0")
											{
												affixEntry.StripCharacters = matchCollection[1].Value;
											}
											affixEntry.AddCharacters = matchCollection[2].Value;
											AffixUtility.EncodeConditions(matchCollection[3].Value, affixEntry);
											affixRule.AffixEntries.Add(affixEntry);
										}
									}
								}
								else
								{
									this.ReplaceCharacters.Add(text3);
								}
							}
							else
							{
								this.TryCharacters += text3;
							}
						}
						else
						{
							this.Copyright = this.Copyright + text3 + "\r\n";
						}
					}
				}
			}
			streamReader.Close();
			fileStream.Close();
			TraceWriter.TraceInfo("Dictionary Loaded BaseWords:{0}; PrefixRules:{1}; SuffixRules:{2}; PhoneticRules:{3}", new object[]
			{
				this.BaseWords.Count,
				this.PrefixRules.Count,
				this.SuffixRules.Count,
				this.PhoneticRules.Count
			});
			this.LoadUserFile();
			this._initialized = true;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002EA4 File Offset: 0x00001EA4
		public string PhoneticCode(string word)
		{
			string text = word.ToUpper();
			string text2 = "";
			StringBuilder stringBuilder = new StringBuilder();
			while (text.Length > 0)
			{
				text2 = text;
				foreach (PhoneticRule phoneticRule in this._phoneticRules)
				{
					bool flag = text.Length == word.Length;
					bool flag2 = phoneticRule.ConditionCount == text.Length;
					if ((phoneticRule.BeginningOnly == flag || !phoneticRule.BeginningOnly) && (phoneticRule.EndOnly == flag2 || !phoneticRule.EndOnly) && phoneticRule.ConditionCount <= text.Length)
					{
						int num = 0;
						for (int i = 0; i < phoneticRule.ConditionCount; i++)
						{
							int num2 = (int)text[i];
							if ((phoneticRule.Condition[num2] & 1 << i) != 1 << i)
							{
								break;
							}
							num++;
						}
						if (num == phoneticRule.ConditionCount)
						{
							if (phoneticRule.ReplaceMode)
							{
								text = phoneticRule.ReplaceString + text.Substring(phoneticRule.ConditionCount - phoneticRule.ConsumeCount);
								break;
							}
							if (phoneticRule.ReplaceString != "_")
							{
								stringBuilder.Append(phoneticRule.ReplaceString);
							}
							text = text.Substring(phoneticRule.ConditionCount - phoneticRule.ConsumeCount);
							break;
						}
					}
				}
				if (text2.Length == text.Length)
				{
					text = text.Substring(1);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000305C File Offset: 0x0000205C
		public void Remove(string word)
		{
			this._userWords.Remove(word);
			this.SaveUserFile();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000307C File Offset: 0x0000207C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000030A8 File Offset: 0x000020A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Hashtable BaseWords
		{
			get
			{
				return this._baseWords;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000030BC File Offset: 0x000020BC
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000030D0 File Offset: 0x000020D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string Copyright
		{
			get
			{
				return this._copyright;
			}
			set
			{
				this._copyright = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000030E4 File Offset: 0x000020E4
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000030F8 File Offset: 0x000020F8
		[NotifyParentProperty(true)]
		[DefaultValue("en-US.dic")]
		[Category("Dictionary")]
		[Description("The file name for the main dictionary")]
		public string DictionaryFile
		{
			get
			{
				return this._dictionaryFile;
			}
			set
			{
				this._dictionaryFile = value;
				if (this._dictionaryFile.Length == 0)
				{
					this._dictionaryFile = Thread.CurrentThread.CurrentCulture.Name + ".dic";
				}
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00003138 File Offset: 0x00002138
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000314C File Offset: 0x0000214C
		[NotifyParentProperty(true)]
		[Category("Dictionary")]
		[Editor(typeof(FolderNameEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("The folder containing dictionaries")]
		public string DictionaryFolder
		{
			get
			{
				return this._dictionaryFolder;
			}
			set
			{
				this._dictionaryFolder = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00003160 File Offset: 0x00002160
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00003174 File Offset: 0x00002174
		[Description("Set this to true to automaticly create a user dictionary")]
		[Category("Options")]
		[NotifyParentProperty(true)]
		[DefaultValue(true)]
		public bool EnableUserFile
		{
			get
			{
				return this._enableUserFile;
			}
			set
			{
				this._enableUserFile = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00003188 File Offset: 0x00002188
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool Initialized
		{
			get
			{
				return this._initialized;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000319C File Offset: 0x0000219C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public PhoneticRuleCollection PhoneticRules
		{
			get
			{
				return this._phoneticRules;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000031B0 File Offset: 0x000021B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public AffixRuleCollection PrefixRules
		{
			get
			{
				return this._prefixRules;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000031C4 File Offset: 0x000021C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ArrayList ReplaceCharacters
		{
			get
			{
				return this._replaceCharacters;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000031D8 File Offset: 0x000021D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public AffixRuleCollection SuffixRules
		{
			get
			{
				return this._suffixRules;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000031EC File Offset: 0x000021EC
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00003200 File Offset: 0x00002200
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string TryCharacters
		{
			get
			{
				return this._tryCharacters;
			}
			set
			{
				this._tryCharacters = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00003214 File Offset: 0x00002214
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00003228 File Offset: 0x00002228
		[Category("Dictionary")]
		[NotifyParentProperty(true)]
		[DefaultValue("user.dic")]
		[Description("The file name for the user word list for this dictionary")]
		public string UserFile
		{
			get
			{
				return this._userFile;
			}
			set
			{
				this._userFile = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000323C File Offset: 0x0000223C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Hashtable UserWords
		{
			get
			{
				return this._userWords;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00003250 File Offset: 0x00002250
		internal ArrayList PossibleBaseWords
		{
			get
			{
				return this._possibleBaseWords;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003264 File Offset: 0x00002264
		private void InitializeComponent()
		{
			this.components = new Container();
		}

		// Token: 0x04000001 RID: 1
		private Hashtable _baseWords = new Hashtable();

		// Token: 0x04000002 RID: 2
		private string _copyright = "";

		// Token: 0x04000003 RID: 3
		private string _dictionaryFile = Thread.CurrentThread.CurrentCulture.Name + ".dic";

		// Token: 0x04000004 RID: 4
		private string _dictionaryFolder = "";

		// Token: 0x04000005 RID: 5
		private bool _enableUserFile = true;

		// Token: 0x04000006 RID: 6
		private bool _initialized = false;

		// Token: 0x04000007 RID: 7
		private PhoneticRuleCollection _phoneticRules = new PhoneticRuleCollection();

		// Token: 0x04000008 RID: 8
		private ArrayList _possibleBaseWords = new ArrayList();

		// Token: 0x04000009 RID: 9
		private AffixRuleCollection _prefixRules = new AffixRuleCollection();

		// Token: 0x0400000A RID: 10
		private ArrayList _replaceCharacters = new ArrayList();

		// Token: 0x0400000B RID: 11
		private AffixRuleCollection _suffixRules = new AffixRuleCollection();

		// Token: 0x0400000C RID: 12
		private string _tryCharacters = "";

		// Token: 0x0400000D RID: 13
		private string _userFile = "user.dic";

		// Token: 0x0400000E RID: 14
		private Hashtable _userWords = new Hashtable();

		// Token: 0x0400000F RID: 15
		private Container components = null;
	}
}
