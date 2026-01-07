using System;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ActiveRecord&lt;T&gt; class
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x02000040 RID: 64
	[Serializable]
	public abstract class ActiveRecord<T> : ReadOnlyRecord<T> where T : ReadOnlyRecord<T>, new()
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.ActiveRecord`1" /> class.
		/// </summary>
		// Token: 0x0600030B RID: 779 RVA: 0x0000D178 File Offset: 0x0000B378
		protected ActiveRecord()
		{
			base.MarkNew();
		}

		/// <summary>
		/// Gets the provider specific (SQL Server, Oracle, etc.) SQL parameter prefix.
		/// </summary>
		/// <value>The parameter prefix.</value>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000D186 File Offset: 0x0000B386
		protected static string ParameterPrefix
		{
			get
			{
				return RecordBase<T>.BaseSchema.Provider.GetParameterPrefix();
			}
		}

		/// <summary>
		/// Returns a INSERT QueryCommand object used to generate SQL.
		/// </summary>
		/// <param name="userName">An optional username to be used if audit fields are present</param>
		/// <returns></returns>
		// Token: 0x0600030D RID: 781 RVA: 0x0000D197 File Offset: 0x0000B397
		public QueryCommand GetInsertCommand(string userName)
		{
			return ActiveHelper<T>.GetInsertCommand(this, userName);
		}

		/// <summary>
		/// Returns a UPDATE QueryCommand object used to generate SQL.
		/// </summary>
		/// <param name="userName">An optional username to be used if audit fields are present</param>
		/// <returns></returns>
		// Token: 0x0600030E RID: 782 RVA: 0x0000D1A0 File Offset: 0x0000B3A0
		public QueryCommand GetUpdateCommand(string userName)
		{
			return ActiveHelper<T>.GetUpdateCommand(this, userName);
		}

		/// <summary>
		/// Returns a DELETE QueryCommand object to delete the record with
		/// the primary key value matching the passed value
		/// </summary>
		/// <param name="keyID">The primary key record value to match for the delete</param>
		/// <returns></returns>
		// Token: 0x0600030F RID: 783 RVA: 0x0000D1A9 File Offset: 0x0000B3A9
		public static QueryCommand GetDeleteCommand(object keyID)
		{
			return ActiveHelper<T>.GetDeleteCommand(keyID);
		}

		/// <summary>
		/// Returns a DELETE QueryCommand object to delete the records with
		/// matching passed column/value criteria
		/// </summary>
		/// <param name="columnName">Name of the column to match</param>
		/// <param name="oValue">Value of column to match</param>
		/// <returns></returns>
		// Token: 0x06000310 RID: 784 RVA: 0x0000D1B1 File Offset: 0x0000B3B1
		public static QueryCommand GetDeleteCommand(string columnName, object oValue)
		{
			return ActiveHelper<T>.GetDeleteCommand(columnName, oValue);
		}

		/// <summary>
		/// Executes before any operations occur within ActiveRecord Save() 
		/// </summary>
		// Token: 0x06000311 RID: 785 RVA: 0x0000D1BA File Offset: 0x0000B3BA
		protected virtual void BeforeValidate()
		{
		}

		/// <summary>
		/// Executes on existing records after validation and before the update command has been generated.
		/// </summary>
		// Token: 0x06000312 RID: 786 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		protected virtual void BeforeUpdate()
		{
		}

		/// <summary>
		/// Executes on existing records after validation and before the insert command has been generated.
		/// </summary>
		// Token: 0x06000313 RID: 787 RVA: 0x0000D1BE File Offset: 0x0000B3BE
		protected virtual void BeforeInsert()
		{
		}

		/// <summary>
		/// Executes after all steps have been performed for a successful ActiveRecord Save()
		/// </summary>
		// Token: 0x06000314 RID: 788 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		protected virtual void AfterCommit()
		{
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000D1C2 File Offset: 0x0000B3C2
		[Obsolete("Deprecated: Use BeforeInsert() and/or BeforeUpdate() instead.")]
		protected virtual void PreUpdate()
		{
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000D1C4 File Offset: 0x0000B3C4
		[Obsolete("Deprecated: Use AfterCommit() instead.")]
		protected virtual void PostUpdate()
		{
		}

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		// Token: 0x06000317 RID: 791 RVA: 0x0000D1C6 File Offset: 0x0000B3C6
		public void Save()
		{
			this.Save(string.Empty);
		}

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		/// <param name="userID">The user ID.</param>
		// Token: 0x06000318 RID: 792 RVA: 0x0000D1D3 File Offset: 0x0000B3D3
		public void Save(int userID)
		{
			this.Save(userID.ToString());
		}

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		/// <param name="userID">The user ID.</param>
		// Token: 0x06000319 RID: 793 RVA: 0x0000D1E4 File Offset: 0x0000B3E4
		public void Save(Guid userID)
		{
			string userName = userID.ToString();
			this.Save(userName);
		}

		/// <summary>
		/// Validates this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600031A RID: 794 RVA: 0x0000D206 File Offset: 0x0000B406
		public virtual bool Validate()
		{
			base.ValidateColumnSettings();
			return base.Errors.Count == 0;
		}

		/// <summary>
		/// Saves this object's state to the selected Database.
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		// Token: 0x0600031B RID: 795 RVA: 0x0000D21C File Offset: 0x0000B41C
		public void Save(string userName)
		{
			bool flag = true;
			if (base.ValidateWhenSaving)
			{
				this.BeforeValidate();
				flag = this.Validate();
			}
			if (!flag)
			{
				string text = string.Empty;
				foreach (string str in base.Errors)
				{
					text = text + str + Environment.NewLine;
				}
				throw new Exception("Can't save: " + text);
			}
			if (base.IsNew)
			{
				this.BeforeInsert();
			}
			else if (base.IsDirty)
			{
				this.BeforeUpdate();
			}
			QueryCommand saveCommand = this.GetSaveCommand(userName);
			if (saveCommand == null)
			{
				return;
			}
			object obj = DataService.ExecuteScalar(saveCommand);
			base.DirtyColumns.Clear();
			if (obj != null)
			{
				if (obj.GetType() == typeof(decimal))
				{
					obj = Convert.ToInt32(obj);
				}
				if (!RecordBase<T>.BaseSchema.PrimaryKey.AutoIncrement)
				{
					if (RecordBase<T>.BaseSchema.PrimaryKey.DataType != DbType.Guid)
					{
						goto IL_B3;
					}
				}
				try
				{
					this.SetPrimaryKey(obj);
				}
				catch
				{
					throw new Exception("No Primary Key is defined for this table. A primary key is required to use SubSonic");
				}
			}
			IL_B3:
			base.MarkOld();
			base.MarkClean();
			this.AfterCommit();
		}

		/// <summary>
		/// Returns a QueryCommand object used to persist the instance to the underlying database.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600031C RID: 796 RVA: 0x0000D360 File Offset: 0x0000B560
		public QueryCommand GetSaveCommand()
		{
			return this.GetSaveCommand(string.Empty);
		}

		/// <summary>
		/// Returns a QueryCommand object used to persist the instance to the underlying database.
		/// </summary>
		/// <param name="userName">An optional username to be used if audit fields are present</param>
		/// <returns></returns>
		// Token: 0x0600031D RID: 797 RVA: 0x0000D36D File Offset: 0x0000B56D
		public QueryCommand GetSaveCommand(string userName)
		{
			if (base.IsNew)
			{
				return this.GetInsertCommand(userName);
			}
			if (base.IsDirty)
			{
				return this.GetUpdateCommand(userName);
			}
			return null;
		}

		/// <summary>
		/// If the record contains Deleted or IsDeleted flag columns, sets them to true. If not, invokes Destroy()
		/// </summary>
		/// <param name="keyID">The key ID.</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x0600031E RID: 798 RVA: 0x0000D390 File Offset: 0x0000B590
		public static int Delete(object keyID)
		{
			return ActiveRecord<T>.DeleteByParameter(RecordBase<T>.BaseSchema.PrimaryKey.ColumnName, keyID, null);
		}

		/// <summary>
		/// If the record contains Deleted or IsDeleted flag columns, sets them to true. If not, invokes Destroy()
		/// </summary>
		/// <param name="columnName">The name of the column that whose value will be evaluated for deletion</param>
		/// <param name="oValue">The value that will be compared against columnName to determine deletion</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x0600031F RID: 799 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
		public static int Delete(string columnName, object oValue)
		{
			return ActiveRecord<T>.DeleteByParameter(columnName, oValue, null);
		}

		/// <summary>
		/// If the record contains Deleted or IsDeleted flag columns, sets them to true. If not, invokes Destroy()
		/// </summary>
		/// <param name="columnName">The name of the column that whose value will be evaluated for deletion</param>
		/// <param name="oValue">The value that will be compared against columnName to determine deletion</param>
		/// <param name="userName">The userName that the record will be updated with. Only relevant if the record contains Deleted or IsDeleted properties</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x06000320 RID: 800 RVA: 0x0000D3B2 File Offset: 0x0000B5B2
		public static int Delete(string columnName, object oValue, string userName)
		{
			return ActiveRecord<T>.DeleteByParameter(columnName, oValue, userName);
		}

		/// <summary>
		/// If the record contains Deleted or IsDeleted flag columns, sets them to true. If not, invokes Destroy()
		/// </summary>
		/// <param name="columnName">The name of the column that whose value will be evaluated for deletion</param>
		/// <param name="oValue">The value that will be compared against columnName to determine deletion</param>
		/// <param name="userName">The userName that the record will be updated with. Only relevant if the record contains Deleted or IsDeleted properties</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x06000321 RID: 801 RVA: 0x0000D3BC File Offset: 0x0000B5BC
		private static int DeleteByParameter(string columnName, object oValue, string userName)
		{
			return ActiveHelper<T>.Delete(columnName, oValue, userName);
		}

		/// <summary>
		/// Deletes the record in the table, even if it contains Deleted or IsDeleted flag columns
		/// </summary>
		/// <param name="keyID">The key ID.</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x06000322 RID: 802 RVA: 0x0000D3C6 File Offset: 0x0000B5C6
		public static int Destroy(object keyID)
		{
			return ActiveHelper<T>.DestroyByParameter(RecordBase<T>.BaseSchema.PrimaryKey.ColumnName, keyID);
		}

		/// <summary>
		/// Deletes the record in the table, even if it contains Deleted or IsDeleted flag columns
		/// </summary>
		/// <param name="columnName">The name of the column that whose value will be evaluated for deletion</param>
		/// <param name="oValue">The value that will be compared against columnName to determine deletion</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x06000323 RID: 803 RVA: 0x0000D3DD File Offset: 0x0000B5DD
		public static int Destroy(string columnName, object oValue)
		{
			return ActiveHelper<T>.DestroyByParameter(columnName, oValue);
		}

		/// <summary>
		/// Deletes the record in the table, even if it contains Deleted or IsDeleted flag columns
		/// </summary>
		/// <param name="columnName">The name of the column that whose value will be evaluated for deletion</param>
		/// <param name="oValue">The value that will be compared against columnName to determine deletion</param>
		/// <returns>Number of rows affected by the operation</returns>
		// Token: 0x06000324 RID: 804 RVA: 0x0000D3E6 File Offset: 0x0000B5E6
		private static int DestroyByParameter(string columnName, object oValue)
		{
			return ActiveHelper<T>.DestroyByParameter(columnName, oValue);
		}

		/// <summary>
		/// Gets the column value.
		/// </summary>
		/// <typeparam name="CT">The type of the T.</typeparam>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000325 RID: 805 RVA: 0x0000D3EF File Offset: 0x0000B5EF
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		/// <summary>
		/// Gets the column value.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000326 RID: 806 RVA: 0x0000D3F8 File Offset: 0x0000B5F8
		public object GetColumnValue(string columnName)
		{
			return this.GetColumnValue<object>(columnName);
		}
	}
}
