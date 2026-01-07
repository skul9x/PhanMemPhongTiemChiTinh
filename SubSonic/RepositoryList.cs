using System;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	/// <typeparam name="ItemType">The type of the tem type.</typeparam>
	/// <typeparam name="ListType">The type of the ist type.</typeparam>
	// Token: 0x02000074 RID: 116
	[Serializable]
	public class RepositoryList<ItemType, ListType> : AbstractList<ItemType, ListType> where ItemType : RepositoryRecord<ItemType>, new() where ListType : AbstractList<ItemType, ListType>, new()
	{
	}
}
