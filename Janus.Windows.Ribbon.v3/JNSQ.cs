using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000003 RID: 3
	internal interface JNSQ
	{
		// Token: 0x06000045 RID: 69
		bool CanBeParentTo(CommandType commandType);

		// Token: 0x06000046 RID: 70
		void CommandClicked(CommandEventArgs e);

		// Token: 0x06000047 RID: 71
		void CommandAdded(CommandBase command);

		// Token: 0x06000048 RID: 72
		void CommandRemoved(CommandBase command);

		// Token: 0x06000049 RID: 73
		bool CommandDropDownClosing(DropDownClosingEventArgs e);

		// Token: 0x0600004A RID: 74
		void CommandDropDownClosed(CommandEventArgs e);

		// Token: 0x0600004B RID: 75
		bool CommandDropDownOpening(CommandCancelEventArgs e);

		// Token: 0x0600004C RID: 76
		void CommandDropDownOpened(CommandEventArgs e);

		// Token: 0x0600004D RID: 77
		void CommandDisposed(CommandEventArgs e);

		// Token: 0x0600004E RID: 78
		void CommandCheckedChanged(CommandEventArgs e);

		// Token: 0x0600004F RID: 79
		void RemoveCore(CommandBase command);

		// Token: 0x06000050 RID: 80
		void InsertCommand(int index, CommandBase command);

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000051 RID: 81
		CommandCollection Commands { get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000052 RID: 82
		Ribbon Ribbon { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000053 RID: 83
		CommandType CommandType { get; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000054 RID: 84
		CommandSizeStyle DefaultSizeStyle { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000055 RID: 85
		bool IsEnabled { get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000056 RID: 86
		BoxStyle LayoutDirection { get; }
	}
}
