using System;
using System.CodeDom.Compiler;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ICodeLanguage interface
	/// </summary>
	// Token: 0x02000048 RID: 72
	public interface ICodeLanguage
	{
		/// <summary>
		/// Gets the code provider.
		/// </summary>
		/// <value>The code provider.</value>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003A9 RID: 937
		string CodeProvider { get; }

		/// <summary>
		/// Gets the file extension.
		/// </summary>
		/// <value>The file extension.</value>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003AA RID: 938
		string FileExtension { get; }

		/// <summary>
		/// Gets the template prefix.
		/// </summary>
		/// <value>The template prefix.</value>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003AB RID: 939
		string TemplatePrefix { get; }

		/// <summary>
		/// Gets the identifier.
		/// </summary>
		/// <value>The identifier.</value>
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003AC RID: 940
		string Identifier { get; }

		/// <summary>
		/// Gets the short name.
		/// </summary>
		/// <value>The short name.</value>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003AD RID: 941
		string ShortName { get; }

		/// <summary>
		/// Gets the default using statements.
		/// </summary>
		/// <value>The default using statements.</value>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003AE RID: 942
		string DefaultUsingStatements { get; }

		/// <summary>
		/// Creates the code provider.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003AF RID: 943
		CodeDomProvider CreateCodeProvider();

		/// <summary>
		/// Gets the default value.
		/// </summary>
		/// <param name="colName">Name of the col.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="isNullableColumn">if set to <c>true</c> [is nullable column].</param>
		/// <returns></returns>
		// Token: 0x060003B0 RID: 944
		string GetDefaultValue(string colName, DbType dbType, bool isNullableColumn);

		/// <summary>
		/// Gets the using statements.
		/// </summary>
		/// <param name="namespaces">The namespaces.</param>
		/// <returns></returns>
		// Token: 0x060003B1 RID: 945
		string GetUsingStatements(string[] namespaces);

		/// <summary>
		/// Gets the type of the variable.
		/// </summary>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="isNullableColumn">if set to <c>true</c> [is nullable column].</param>
		/// <returns></returns>
		// Token: 0x060003B2 RID: 946
		string GetVariableType(DbType dbType, bool isNullableColumn);

		/// <summary>
		/// Determines whether the specified word is keyword.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <returns>
		/// 	<c>true</c> if the specified word is keyword; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060003B3 RID: 947
		bool IsKeyword(string word);
	}
}
