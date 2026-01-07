using System;
using System.Xml.Serialization;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000093 RID: 147
	public interface IActiveRecord : IRecordBase
	{
		/// <summary>
		/// Gets the null exception message.
		/// </summary>
		/// <value>The null exception message.</value>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060007E7 RID: 2023
		[HiddenForDataBinding(true)]
		[XmlIgnore]
		string NullExceptionMessage { get; }

		/// <summary>
		/// Gets the invalid type exception message.
		/// </summary>
		/// <value>The invalid type exception message.</value>
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060007E8 RID: 2024
		[XmlIgnore]
		[HiddenForDataBinding(true)]
		string InvalidTypeExceptionMessage { get; }

		/// <summary>
		/// Gets the length exception message.
		/// </summary>
		/// <value>The length exception message.</value>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060007E9 RID: 2025
		[HiddenForDataBinding(true)]
		[XmlIgnore]
		string LengthExceptionMessage { get; }

		/// <summary>
		/// Made Public for use with transactions
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		/// <returns></returns>
		// Token: 0x060007EA RID: 2026
		QueryCommand GetInsertCommand(string userName);

		/// <summary>
		/// Gets the update command.
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		/// <returns></returns>
		// Token: 0x060007EB RID: 2027
		QueryCommand GetUpdateCommand(string userName);

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		// Token: 0x060007EC RID: 2028
		void Save();

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		/// <param name="userID">The user ID.</param>
		// Token: 0x060007ED RID: 2029
		void Save(int userID);

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		/// <param name="userID">The user ID.</param>
		// Token: 0x060007EE RID: 2030
		void Save(Guid userID);

		/// <summary>
		/// Validates this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060007EF RID: 2031
		bool Validate();

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		// Token: 0x060007F0 RID: 2032
		void Save(string userName);

		/// <summary>
		/// Gets the save command.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060007F1 RID: 2033
		QueryCommand GetSaveCommand();

		/// <summary>
		/// Gets the save command.
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		/// <returns></returns>
		// Token: 0x060007F2 RID: 2034
		QueryCommand GetSaveCommand(string userName);

		/// <summary>
		/// Initializes this instance.
		/// </summary>
		// Token: 0x060007F3 RID: 2035
		void Initialize();

		/// <summary>
		/// Loads the by param.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		// Token: 0x060007F4 RID: 2036
		void LoadByParam(string columnName, object paramValue);

		/// <summary>
		/// Loads the by key.
		/// </summary>
		/// <param name="keyID">The key ID.</param>
		// Token: 0x060007F5 RID: 2037
		void LoadByKey(object keyID);

		/// <summary>
		/// Gets the select command.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060007F6 RID: 2038
		QueryCommand GetSelectCommand();
	}
}
