using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000031 RID: 49
	[Designer("MySql.Data.MySqlClient.Design.MySqlDataAdapterDesigner,MySqlClient.Design")]
	[DesignerCategory("Code")]
	[ToolboxBitmap(typeof(MySqlDataAdapter), "MySqlClient.resources.dataadapter.bmp")]
	public sealed class MySqlDataAdapter : DbDataAdapter, IDbDataAdapter, IDataAdapter, ICloneable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060002A3 RID: 675 RVA: 0x00012C8B File Offset: 0x00011C8B
		// (remove) Token: 0x060002A4 RID: 676 RVA: 0x00012CA4 File Offset: 0x00011CA4
		public event MySqlRowUpdatingEventHandler RowUpdating;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060002A5 RID: 677 RVA: 0x00012CBD File Offset: 0x00011CBD
		// (remove) Token: 0x060002A6 RID: 678 RVA: 0x00012CD6 File Offset: 0x00011CD6
		public event MySqlRowUpdatedEventHandler RowUpdated;

		// Token: 0x060002A7 RID: 679 RVA: 0x00012CEF File Offset: 0x00011CEF
		public MySqlDataAdapter()
		{
			this.loadingDefaults = true;
			this.updateBatchSize = 1;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00012D05 File Offset: 0x00011D05
		public MySqlDataAdapter(MySqlCommand selectCommand) : this()
		{
			this.SelectCommand = selectCommand;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00012D14 File Offset: 0x00011D14
		public MySqlDataAdapter(string selectCommandText, MySqlConnection connection) : this()
		{
			this.SelectCommand = new MySqlCommand(selectCommandText, connection);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00012D29 File Offset: 0x00011D29
		public MySqlDataAdapter(string selectCommandText, string selectConnString) : this()
		{
			this.SelectCommand = new MySqlCommand(selectCommandText, new MySqlConnection(selectConnString));
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00012D43 File Offset: 0x00011D43
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00012D50 File Offset: 0x00011D50
		[Description("Used during Update for deleted rows in Dataset.")]
		public new MySqlCommand DeleteCommand
		{
			get
			{
				return (MySqlCommand)base.DeleteCommand;
			}
			set
			{
				base.DeleteCommand = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00012D59 File Offset: 0x00011D59
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00012D66 File Offset: 0x00011D66
		[Description("Used during Update for new rows in Dataset.")]
		public new MySqlCommand InsertCommand
		{
			get
			{
				return (MySqlCommand)base.InsertCommand;
			}
			set
			{
				base.InsertCommand = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00012D6F File Offset: 0x00011D6F
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00012D7C File Offset: 0x00011D7C
		[Description("Used during Fill/FillSchema")]
		[Category("Fill")]
		public new MySqlCommand SelectCommand
		{
			get
			{
				return (MySqlCommand)base.SelectCommand;
			}
			set
			{
				base.SelectCommand = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00012D85 File Offset: 0x00011D85
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00012D92 File Offset: 0x00011D92
		[Description("Used during Update for modified rows in Dataset.")]
		public new MySqlCommand UpdateCommand
		{
			get
			{
				return (MySqlCommand)base.UpdateCommand;
			}
			set
			{
				base.UpdateCommand = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00012D9B File Offset: 0x00011D9B
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x00012DA3 File Offset: 0x00011DA3
		internal bool LoadDefaults
		{
			get
			{
				return this.loadingDefaults;
			}
			set
			{
				this.loadingDefaults = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00012DAC File Offset: 0x00011DAC
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x00012DB4 File Offset: 0x00011DB4
		public override int UpdateBatchSize
		{
			get
			{
				return this.updateBatchSize;
			}
			set
			{
				this.updateBatchSize = value;
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00012DBD File Offset: 0x00011DBD
		protected override void InitializeBatching()
		{
			this.commandBatch = new List<IDbCommand>();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00012DCC File Offset: 0x00011DCC
		protected override int AddToBatch(IDbCommand command)
		{
			MySqlCommand mySqlCommand = (MySqlCommand)command;
			if (mySqlCommand.BatchableCommandText == null)
			{
				mySqlCommand.GetCommandTextForBatching();
			}
			IDbCommand item = (IDbCommand)((ICloneable)command).Clone();
			this.commandBatch.Add(item);
			return this.commandBatch.Count - 1;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00012E1C File Offset: 0x00011E1C
		protected override int ExecuteBatch()
		{
			int num = 0;
			int i = 0;
			while (i < this.commandBatch.Count)
			{
				MySqlCommand mySqlCommand = (MySqlCommand)this.commandBatch[i++];
				int j = i;
				while (j < this.commandBatch.Count)
				{
					MySqlCommand mySqlCommand2 = (MySqlCommand)this.commandBatch[j];
					if (mySqlCommand2.CommandText != mySqlCommand.CommandText)
					{
						break;
					}
					mySqlCommand.AddToBatch(mySqlCommand2);
					j++;
					i++;
				}
				num += mySqlCommand.ExecuteNonQuery();
			}
			return num;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00012EA8 File Offset: 0x00011EA8
		protected override void ClearBatch()
		{
			if (this.commandBatch.Count > 0)
			{
				MySqlCommand mySqlCommand = (MySqlCommand)this.commandBatch[0];
				if (mySqlCommand.Batch != null)
				{
					mySqlCommand.Batch.Clear();
				}
			}
			this.commandBatch.Clear();
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00012EF3 File Offset: 0x00011EF3
		protected override void TerminateBatching()
		{
			this.ClearBatch();
			this.commandBatch = null;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00012F02 File Offset: 0x00011F02
		protected override IDataParameter GetBatchedParameter(int commandIdentifier, int parameterIndex)
		{
			return (IDataParameter)this.commandBatch[commandIdentifier].Parameters[parameterIndex];
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00012F20 File Offset: 0x00011F20
		protected override RowUpdatedEventArgs CreateRowUpdatedEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new MySqlRowUpdatedEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00012F2C File Offset: 0x00011F2C
		protected override RowUpdatingEventArgs CreateRowUpdatingEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new MySqlRowUpdatingEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00012F38 File Offset: 0x00011F38
		protected override void OnRowUpdating(RowUpdatingEventArgs value)
		{
			if (this.RowUpdating != null)
			{
				this.RowUpdating(this, value as MySqlRowUpdatingEventArgs);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00012F54 File Offset: 0x00011F54
		protected override void OnRowUpdated(RowUpdatedEventArgs value)
		{
			if (this.RowUpdated != null)
			{
				this.RowUpdated(this, value as MySqlRowUpdatedEventArgs);
			}
		}

		// Token: 0x04000222 RID: 546
		private bool loadingDefaults;

		// Token: 0x04000223 RID: 547
		private int updateBatchSize;

		// Token: 0x04000224 RID: 548
		private List<IDbCommand> commandBatch;
	}
}
