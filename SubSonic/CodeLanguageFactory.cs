using System;
using System.Collections.Generic;

namespace SubSonic
{
	/// <summary>
	/// Summary for the CodeLanguageFactory class
	/// </summary>
	// Token: 0x0200003C RID: 60
	public static class CodeLanguageFactory
	{
		/// <summary>
		/// Gets all code languages.
		/// </summary>
		/// <value>All code languages.</value>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000BA34 File Offset: 0x00009C34
		public static IEnumerable<ICodeLanguage> AllCodeLanguages
		{
			get
			{
				return CodeLanguageFactory.languages;
			}
		}

		/// <summary>
		/// Initializes the <see cref="T:SubSonic.CodeLanguageFactory" /> class.
		/// </summary>
		// Token: 0x060002AE RID: 686 RVA: 0x0000BA3B File Offset: 0x00009C3B
		static CodeLanguageFactory()
		{
			CodeLanguageFactory.languages.Add(new CSharpCodeLanguage());
			CodeLanguageFactory.languages.Add(new VBCodeLanguage());
		}

		/// <summary>
		/// Gets the default code language.
		/// </summary>
		/// <value>The default code language.</value>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000BA65 File Offset: 0x00009C65
		public static ICodeLanguage DefaultCodeLanguage
		{
			get
			{
				return CodeLanguageFactory.languages[0];
			}
		}

		/// <summary>
		/// Gets the name of the by code provider.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060002B0 RID: 688 RVA: 0x0000BA74 File Offset: 0x00009C74
		public static ICodeLanguage GetByCodeProviderName(string providerName)
		{
			if (string.IsNullOrEmpty(providerName))
			{
				return CodeLanguageFactory.DefaultCodeLanguage;
			}
			foreach (ICodeLanguage codeLanguage in CodeLanguageFactory.languages)
			{
				if (codeLanguage.CodeProvider.Equals(providerName, StringComparison.InvariantCultureIgnoreCase))
				{
					return codeLanguage;
				}
			}
			throw new ArgumentException("Unknown language", "providerName");
		}

		/// <summary>
		/// Gets the short name of the by.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <returns></returns>
		// Token: 0x060002B1 RID: 689 RVA: 0x0000BAF4 File Offset: 0x00009CF4
		public static ICodeLanguage GetByShortName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return CodeLanguageFactory.DefaultCodeLanguage;
			}
			foreach (ICodeLanguage codeLanguage in CodeLanguageFactory.languages)
			{
				if (codeLanguage.ShortName.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					return codeLanguage;
				}
			}
			throw new ArgumentException("Unknown language", "name");
		}

		/// <summary>
		/// Ideally this would not be static and called against the correct language
		/// but callers do not have this information available at this time.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <param name="table">The table.</param>
		/// <param name="appendWith">The append with.</param>
		/// <returns></returns>
		// Token: 0x060002B2 RID: 690 RVA: 0x0000BB74 File Offset: 0x00009D74
		public static string AvoidKeyWord(string word, string table, string appendWith)
		{
			string result = word + appendWith;
			if (word.ToLower() == table)
			{
				return result;
			}
			string a;
			if ((a = word.ToLower()) != null && a == "schema")
			{
				return result;
			}
			foreach (ICodeLanguage codeLanguage in CodeLanguageFactory.languages)
			{
				if (codeLanguage.IsKeyword(word))
				{
					return result;
				}
			}
			return word;
		}

		// Token: 0x040001DE RID: 478
		private static readonly List<ICodeLanguage> languages = new List<ICodeLanguage>();
	}
}
