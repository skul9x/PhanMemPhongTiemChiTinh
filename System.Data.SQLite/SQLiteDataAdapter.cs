using System;
using System.ComponentModel;
using System.Data.Common;

namespace System.Data.SQLite
{
	// Token: 0x02000005 RID: 5
	[DefaultEvent("RowUpdated")]
	[Designer("Microsoft.VSDesigner.Data.VS.SqlDataAdapterDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem("SQLite.Designer.SQLiteDataAdapterToolboxItem, SQLite.Designer, Version=1.0.36.0, Culture=neutral, PublicKeyToken=db937bc2d44ff139")]
	public sealed class SQLiteDataAdapter : DbDataAdapter
	{
		// Token: 0x06000051 RID: 81 RVA: 0x000AA86E File Offset: 0x000A5C6E
		public SQLiteDataAdapter()
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000AA876 File Offset: 0x000A5C76
		public SQLiteDataAdapter(SQLiteCommand cmd)
		{
			this.SelectCommand = cmd;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000AA885 File Offset: 0x000A5C85
		public SQLiteDataAdapter(string commandText, SQLiteConnection connection)
		{
			this.SelectCommand = new SQLiteCommand(commandText, connection);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000AA89C File Offset: 0x000A5C9C
		public SQLiteDataAdapter(string commandText, string connectionString)
		{
			SQLiteConnection connection = new SQLiteConnection(connectionString);
			this.SelectCommand = new SQLiteCommand(commandText, connection);
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000055 RID: 85 RVA: 0x000AA8C4 File Offset: 0x000A5CC4
		// (remove) Token: 0x06000056 RID: 86 RVA: 0x000AA928 File Offset: 0x000A5D28
		public event EventHandler<RowUpdatingEventArgs> RowUpdating
		{
			add
			{
				EventHandler<RowUpdatingEventArgs> eventHandler = (EventHandler<RowUpdatingEventArgs>)base.Events[SQLiteDataAdapter._updatingEventPH];
				if (eventHandler != null && value.Target is DbCommandBuilder)
				{
					EventHandler<RowUpdatingEventArgs> eventHandler2 = (EventHandler<RowUpdatingEventArgs>)SQLiteDataAdapter.FindBuilder(eventHandler);
					if (eventHandler2 != null)
					{
						base.Events.RemoveHandler(SQLiteDataAdapter._updatingEventPH, eventHandler2);
					}
				}
				base.Events.AddHandler(SQLiteDataAdapter._updatingEventPH, value);
			}
			remove
			{
				base.Events.RemoveHandler(SQLiteDataAdapter._updatingEventPH, value);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000AA93C File Offset: 0x000A5D3C
		internal static Delegate FindBuilder(MulticastDelegate mcd)
		{
			if (mcd != null)
			{
				Delegate[] invocationList = mcd.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					if (invocationList[i].Target is DbCommandBuilder)
					{
						return invocationList[i];
					}
				}
			}
			return null;
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000058 RID: 88 RVA: 0x000AA975 File Offset: 0x000A5D75
		// (remove) Token: 0x06000059 RID: 89 RVA: 0x000AA988 File Offset: 0x000A5D88
		public event EventHandler<RowUpdatedEventArgs> RowUpdated
		{
			add
			{
				base.Events.AddHandler(SQLiteDataAdapter._updatedEventPH, value);
			}
			remove
			{
				base.Events.RemoveHandler(SQLiteDataAdapter._updatedEventPH, value);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000AA99C File Offset: 0x000A5D9C
		protected override void OnRowUpdating(RowUpdatingEventArgs value)
		{
			EventHandler<RowUpdatingEventArgs> eventHandler = base.Events[SQLiteDataAdapter._updatingEventPH] as EventHandler<RowUpdatingEventArgs>;
			if (eventHandler != null)
			{
				eventHandler(this, value);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000AA9CC File Offset: 0x000A5DCC
		protected override void OnRowUpdated(RowUpdatedEventArgs value)
		{
			EventHandler<RowUpdatedEventArgs> eventHandler = base.Events[SQLiteDataAdapter._updatedEventPH] as EventHandler<RowUpdatedEventArgs>;
			if (eventHandler != null)
			{
				eventHandler(this, value);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000AA9FA File Offset: 0x000A5DFA
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000AAA07 File Offset: 0x000A5E07
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(null)]
		public new SQLiteCommand SelectCommand
		{
			get
			{
				return (SQLiteCommand)base.SelectCommand;
			}
			set
			{
				base.SelectCommand = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000AAA10 File Offset: 0x000A5E10
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000AAA1D File Offset: 0x000A5E1D
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(null)]
		public new SQLiteCommand InsertCommand
		{
			get
			{
				return (SQLiteCommand)base.InsertCommand;
			}
			set
			{
				base.InsertCommand = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000AAA26 File Offset: 0x000A5E26
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000AAA33 File Offset: 0x000A5E33
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(null)]
		public new SQLiteCommand UpdateCommand
		{
			get
			{
				return (SQLiteCommand)base.UpdateCommand;
			}
			set
			{
				base.UpdateCommand = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000AAA3C File Offset: 0x000A5E3C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000AAA49 File Offset: 0x000A5E49
		[DefaultValue(null)]
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public new SQLiteCommand DeleteCommand
		{
			get
			{
				return (SQLiteCommand)base.DeleteCommand;
			}
			set
			{
				base.DeleteCommand = value;
			}
		}

		// Token: 0x0400001B RID: 27
		private static object _updatingEventPH = new object();

		// Token: 0x0400001C RID: 28
		private static object _updatedEventPH = new object();
	}
}
