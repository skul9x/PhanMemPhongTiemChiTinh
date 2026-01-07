using System;
using System.Collections.Generic;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ActiveList&lt;ItemType, ListType&gt; class
	/// </summary>
	/// <typeparam name="ItemType">The type of the tem type.</typeparam>
	/// <typeparam name="ListType">The type of the ist type.</typeparam>
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class ActiveList<ItemType, ListType> : AbstractList<ItemType, ListType> where ItemType : ActiveRecord<ItemType>, new() where ListType : AbstractList<ItemType, ListType>, new()
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.ActiveList`2" /> class.
		/// </summary>
		// Token: 0x06000501 RID: 1281 RVA: 0x00018E7C File Offset: 0x0001707C
		public ActiveList()
		{
		}

		/// <summary>
		/// Creates and loads the collection, leaving the IDataReader open.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x06000502 RID: 1282 RVA: 0x00018E8F File Offset: 0x0001708F
		public ActiveList(IDataReader dataReader)
		{
			base.Load(dataReader);
		}

		/// <summary>
		/// Creates and loads the collection, with option to set IDataReader close behavior.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="closeReader">if set to <c>true</c> [close reader].</param>
		// Token: 0x06000503 RID: 1283 RVA: 0x00018EAC File Offset: 0x000170AC
		public ActiveList(IDataReader dataReader, bool closeReader)
		{
			if (closeReader)
			{
				try
				{
					base.Load(dataReader);
					dataReader.Close();
					return;
				}
				finally
				{
					if (dataReader != null)
					{
						dataReader.Dispose();
					}
				}
			}
			base.Load(dataReader);
		}

		/// <summary>
		/// Finds the specified primary key value.
		/// </summary>
		/// <param name="primaryKeyValue">The primary key value.</param>
		/// <returns></returns>
		// Token: 0x06000504 RID: 1284 RVA: 0x00018F00 File Offset: 0x00017100
		public ActiveRecord<ItemType> Find(object primaryKeyValue)
		{
			ActiveRecord<ItemType> result = null;
			foreach (ItemType itemType in this)
			{
				if (itemType.GetPrimaryKeyValue().Equals(primaryKeyValue))
				{
					result = itemType;
					break;
				}
			}
			return result;
		}

		/// <summary>
		/// Saves all the records in a collection to the DB
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		// Token: 0x06000505 RID: 1285 RVA: 0x00018F64 File Offset: 0x00017164
		public void SaveAll(string userName)
		{
			this.ProcessDeletedItems();
			foreach (ItemType itemType in this)
			{
				itemType.Save(userName);
			}
		}

		/// <summary>
		/// Saves all the records in a collection to the DB
		/// </summary>
		/// <param name="userID">The user ID.</param>
		// Token: 0x06000506 RID: 1286 RVA: 0x00018FBC File Offset: 0x000171BC
		public void SaveAll(Guid userID)
		{
			this.ProcessDeletedItems();
			foreach (ItemType itemType in this)
			{
				itemType.Save(userID);
			}
		}

		/// <summary>
		/// Saves all the records in a collection to the DB
		/// </summary>
		// Token: 0x06000507 RID: 1287 RVA: 0x00019014 File Offset: 0x00017214
		public void SaveAll()
		{
			this.ProcessDeletedItems();
			foreach (ItemType itemType in this)
			{
				itemType.Save();
			}
		}

		/// <summary>
		/// Uses a transaction to quickly persists all the records in a collection to the DB
		/// The primary keys of any new records are not updated in the collection
		/// You must reload the collection to get the latest data
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		// Token: 0x06000508 RID: 1288 RVA: 0x00019068 File Offset: 0x00017268
		public void BatchSave(string userName)
		{
			QueryCommandCollection queryCommandCollection = new QueryCommandCollection();
			queryCommandCollection.AddRange(this.GetSaveCommands(userName));
			queryCommandCollection.AddRange(this.GetDeleteCommands());
			DataService.ExecuteTransaction(queryCommandCollection);
		}

		/// <summary>
		/// Gets the save commands.
		/// </summary>
		/// <param name="userName">Name of the user.</param>
		/// <returns></returns>
		// Token: 0x06000509 RID: 1289 RVA: 0x0001909C File Offset: 0x0001729C
		public QueryCommandCollection GetSaveCommands(string userName)
		{
			QueryCommandCollection queryCommandCollection = new QueryCommandCollection();
			foreach (ItemType itemType in this)
			{
				QueryCommand saveCommand = itemType.GetSaveCommand(userName);
				if (saveCommand != null)
				{
					queryCommandCollection.Add(saveCommand);
				}
			}
			return queryCommandCollection;
		}

		/// <summary>
		/// Batches the save.
		/// </summary>
		// Token: 0x0600050A RID: 1290 RVA: 0x00019100 File Offset: 0x00017300
		public void BatchSave()
		{
			this.BatchSave(string.Empty);
		}

		/// <summary>
		/// Batches the save.
		/// </summary>
		/// <param name="userID">The user ID.</param>
		// Token: 0x0600050B RID: 1291 RVA: 0x0001910D File Offset: 0x0001730D
		public void BatchSave(Guid userID)
		{
			this.BatchSave(userID.ToString());
		}

		/// <summary>
		/// Batches the save.
		/// </summary>
		/// <param name="userID">The user ID.</param>
		// Token: 0x0600050C RID: 1292 RVA: 0x00019122 File Offset: 0x00017322
		public void BatchSave(int userID)
		{
			this.BatchSave(userID.ToString());
		}

		/// <summary>
		/// Saves all the records in a collection to the DB
		/// </summary>
		/// <param name="userId">The user id.</param>
		// Token: 0x0600050D RID: 1293 RVA: 0x00019134 File Offset: 0x00017334
		public void SaveAll(int userId)
		{
			foreach (ItemType itemType in this)
			{
				itemType.Save(userId);
			}
		}

		/// <summary>
		/// Provides out-of-the box support delete using windows forms databinding.
		/// </summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.NotSupportedException">You are removing a newly added item and <see cref="P:System.ComponentModel.IBindingList.AllowRemove" /> is set to false. </exception>
		// Token: 0x0600050E RID: 1294 RVA: 0x00019184 File Offset: 0x00017384
		protected override void RemoveItem(int index)
		{
			this._deleteList.Add(base[index]);
			base.RemoveItem(index);
		}

		/// <summary>
		/// Deletes records in the deleteList
		/// </summary>
		// Token: 0x0600050F RID: 1295 RVA: 0x000191A0 File Offset: 0x000173A0
		public void ProcessDeletedItems()
		{
			foreach (ItemType itemType in this._deleteList)
			{
				ActiveRecord<ItemType>.Delete(itemType.GetPrimaryKeyValue());
			}
			this._deleteList.Clear();
		}

		/// <summary>
		/// Uses a transaction to quickly delete all the records 
		/// marked for deletion
		/// </summary>
		// Token: 0x06000510 RID: 1296 RVA: 0x0001920C File Offset: 0x0001740C
		public void BatchDelete()
		{
			QueryCommandCollection deleteCommands = this.GetDeleteCommands();
			DataService.ExecuteTransaction(deleteCommands);
			this._deleteList.Clear();
		}

		/// <summary>
		/// Gets the delete commands.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000511 RID: 1297 RVA: 0x00019234 File Offset: 0x00017434
		public QueryCommandCollection GetDeleteCommands()
		{
			QueryCommandCollection queryCommandCollection = new QueryCommandCollection();
			foreach (ItemType itemType in this._deleteList)
			{
				QueryCommand deleteCommand = ActiveRecord<ItemType>.GetDeleteCommand(itemType.GetPrimaryKeyValue());
				if (deleteCommand != null)
				{
					queryCommandCollection.Add(deleteCommand);
				}
			}
			return queryCommandCollection;
		}

		// Token: 0x040002BD RID: 701
		private readonly List<ItemType> _deleteList = new List<ItemType>();
	}
}
