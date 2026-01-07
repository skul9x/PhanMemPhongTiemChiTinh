using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000006 RID: 6
	public class CommandCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00002E4D File Offset: 0x0000104D
		internal CommandCollection(JNSQ parent, bool isQuickAccessCollection)
		{
			this.a = parent;
			this.a = isQuickAccessCollection;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002E63 File Offset: 0x00001063
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002E66 File Offset: 0x00001066
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002E69 File Offset: 0x00001069
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓖᓖᓊᓗᓍ");
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002E78 File Offset: 0x00001078
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
			ArrayList arrayList = new ArrayList();
			while (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				string text = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
				CommandBase commandBase = this.a(text);
				if (commandBase == null)
				{
					string typeName = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒽᓢᓙᓎ"), typeof(string), global::a.a(""));
					Type type = Type.GetType(typeName);
					if (type != null)
					{
						commandBase = (CommandBase)Activator.CreateInstance(type);
					}
					else
					{
						commandBase = new CommandBase();
					}
				}
				if (commandBase.Container == null)
				{
					if (!(this.a is Ribbon) && this.a.Ribbon != null)
					{
						this.a.Ribbon.a(this.a as Component, global::a.a("ᒴᓎᓢ"));
					}
					this.a(commandBase, text);
					commandBase.a(this.a);
				}
				propertyValue.DeserializeObject(commandBase);
				arrayList.Add(commandBase);
				commandBase.a(num);
				num++;
				propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
			}
			for (int i = 0; i < base.Count; i++)
			{
				CommandBase commandBase2 = (CommandBase)base.List[i];
				if (!arrayList.Contains(commandBase2))
				{
					commandBase2.Dispose();
					if (!this.Contains(commandBase2))
					{
						i--;
					}
				}
			}
			this.a();
			foreach (object obj in arrayList)
			{
				CommandBase a_ = (CommandBase)obj;
				this.a(a_);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000307C File Offset: 0x0000127C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				CommandBase value = (CommandBase)obj;
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num, value);
				num++;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000030EC File Offset: 0x000012EC
		private void a(Component A_1, string A_2)
		{
			if (this.a != null)
			{
				Ribbon ribbon = this.a.Ribbon;
				if (ribbon != null && ribbon.p() && ribbon.Container != null)
				{
					if (A_2 != null && A_2.Length > 0 && ribbon.Site != null)
					{
						INameCreationService nameCreationService = (INameCreationService)ribbon.Site.GetService(typeof(INameCreationService));
						if (nameCreationService == null || nameCreationService.IsValidName(A_2))
						{
							ribbon.Container.Add(A_1, A_2);
							return;
						}
						ribbon.Container.Add(A_1);
						return;
					}
					else
					{
						ribbon.Container.Add(A_1);
					}
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003188 File Offset: 0x00001388
		public void Add(CommandBase command)
		{
			if (this.a(command))
			{
				base.List.Add(command);
				return;
			}
			throw new Exception(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒉᓘᓏᒉᓝᓢᓙᓎᒉ") + command.CommandType + global::a.a("ᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000031D8 File Offset: 0x000013D8
		public void AddRange(CommandBase[] commands)
		{
			foreach (CommandBase command in commands)
			{
				this.Add(command);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003200 File Offset: 0x00001400
		public void Remove(CommandBase command)
		{
			base.List.Remove(command);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000320E File Offset: 0x0000140E
		internal void a(CommandBase A_1)
		{
			base.InnerList.Add(A_1);
			if (this.a != null)
			{
				this.b();
				if (!A_1.g())
				{
					A_1.a(this.a);
					A_1.a = this;
				}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003246 File Offset: 0x00001446
		internal void b(CommandBase A_1)
		{
			if (this.Contains(A_1))
			{
				base.InnerList.Remove(A_1);
				if (this.a != null)
				{
					A_1.a(null);
					A_1.a = null;
					this.b();
				}
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000327C File Offset: 0x0000147C
		internal void a()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				CommandBase a_ = (CommandBase)base.List[i];
				this.b(a_);
				i--;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000032BC File Offset: 0x000014BC
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				CommandBase command = (CommandBase)base.List[i];
				this.Remove(command);
				i--;
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000032FC File Offset: 0x000014FC
		public void Insert(int index, CommandBase command)
		{
			if (this.a(command))
			{
				base.List.Insert(index, command);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003314 File Offset: 0x00001514
		internal void a(int A_1, CommandBase A_2)
		{
			if (this.Contains(A_2))
			{
				base.InnerList.Remove(A_2);
				base.InnerList.Insert(A_1, A_2);
				if (this.a != null)
				{
					this.b();
				}
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003346 File Offset: 0x00001546
		public bool Contains(CommandBase command)
		{
			return base.List.Contains(command);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003354 File Offset: 0x00001554
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Key != null && string.Compare(key, commandBase.Key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000033D0 File Offset: 0x000015D0
		public int IndexOf(CommandBase command)
		{
			return base.List.IndexOf(command);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000033E0 File Offset: 0x000015E0
		internal CommandBase a(string A_1)
		{
			if (A_1.Length == 0)
			{
				return null;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (string.Compare(A_1, commandBase.Name, true, invariantCulture) == 0)
				{
					return commandBase;
				}
			}
			return null;
		}

		// Token: 0x1700001E RID: 30
		public CommandBase this[int index]
		{
			get
			{
				return (CommandBase)base.List[index];
			}
		}

		// Token: 0x1700001F RID: 31
		public CommandBase this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					CommandBase commandBase = (CommandBase)obj;
					if (commandBase.Key != null && string.Compare(key, commandBase.Key, true, invariantCulture) == 0)
					{
						return commandBase;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003508 File Offset: 0x00001708
		private void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				CommandBase commandBase = (CommandBase)base.List[i];
				if (commandBase.a == this)
				{
					commandBase.a(i);
				}
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003548 File Offset: 0x00001748
		protected override void OnInsertComplete(int index, object value)
		{
			CommandBase commandBase = (CommandBase)value;
			if (this.a != null)
			{
				if (!commandBase.g())
				{
					if (commandBase.j() == null || (commandBase.j() is Ribbon && commandBase.a == null))
					{
						commandBase.a(this.a);
						commandBase.a = this;
					}
					else if (commandBase.j() is RibbonStatusBar)
					{
						commandBase.a(this.a);
						commandBase.a = this;
					}
					else if (commandBase.j() is Ribbon && commandBase.a != null && commandBase.a.a)
					{
						commandBase.a(this.a);
						commandBase.a = this;
					}
				}
				this.b();
				this.a.CommandAdded(commandBase);
				if (this.a && this.a is Ribbon)
				{
					((Ribbon)this.a).a(commandBase, this);
				}
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003634 File Offset: 0x00001834
		protected override void OnRemoveComplete(int index, object value)
		{
			if (this.a != null)
			{
				this.b();
				CommandBase commandBase = (CommandBase)value;
				if (!commandBase.g() && commandBase.a == this)
				{
					commandBase.a(null);
					commandBase.a = null;
				}
				this.a.CommandRemoved(commandBase);
				if (this.a && this.a is Ribbon)
				{
					((Ribbon)this.a).b(commandBase, this);
				}
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000036A8 File Offset: 0x000018A8
		internal bool a(CommandBase A_1)
		{
			return this.a == null || this.a.CanBeParentTo(A_1.CommandType);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000036CC File Offset: 0x000018CC
		internal CommandCollection a(JNSQ A_1)
		{
			CommandCollection commandCollection = new CommandCollection(A_1, this.a);
			foreach (object obj in base.List)
			{
				CommandBase commandBase = (CommandBase)obj;
				CommandBase command = (CommandBase)commandBase.Clone();
				commandCollection.Add(command);
			}
			return commandCollection;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003744 File Offset: 0x00001944
		internal CommandBase b(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Key != null && string.Compare(A_1, commandBase.Key, true, invariantCulture) == 0)
				{
					return commandBase;
				}
			}
			return null;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000037C0 File Offset: 0x000019C0
		private void c()
		{
			foreach (object obj in this)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.a == this)
				{
					commandBase.b(this.IndexOf(commandBase));
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003824 File Offset: 0x00001A24
		internal void a(CommandCollection A_1)
		{
			this.c();
			A_1.c();
			foreach (object obj in A_1)
			{
				CommandBase commandBase = (CommandBase)obj;
				CommandMergeType mergeType = commandBase.MergeType;
				CommandBase commandBase2 = this.b(commandBase.Key);
				if (this.a != null)
				{
					commandBase.a(this.a.Ribbon, true);
				}
				else
				{
					commandBase.b(true);
				}
				commandBase.a = this.a.Ribbon;
				switch (mergeType)
				{
				case CommandMergeType.Add:
					base.List.Add(commandBase);
					continue;
				case CommandMergeType.MergeItems:
				{
					if (commandBase2 == null)
					{
						base.List.Add(commandBase);
						continue;
					}
					if (commandBase2.CommandType != commandBase.CommandType)
					{
						continue;
					}
					CommandType commandType = commandBase2.CommandType;
					switch (commandType)
					{
					case CommandType.DropDownButton:
						((DropDownCommand)commandBase2).Commands.a(((DropDownCommand)commandBase).Commands);
						continue;
					case CommandType.ButtonGroup:
						((ButtonGroup)commandBase2).Commands.a(((ButtonGroup)commandBase).Commands);
						continue;
					case CommandType.ContainerControl:
						continue;
					case CommandType.Box:
						((CommandBox)commandBase2).Commands.a(((CommandBox)commandBase).Commands);
						continue;
					default:
						if (commandType == CommandType.Gallery)
						{
							((Gallery)commandBase2).Commands.a(((Gallery)commandBase).Commands);
							((Gallery)commandBase2).GalleryItems.a(((Gallery)commandBase).GalleryItems);
							continue;
						}
						continue;
					}
					break;
				}
				case CommandMergeType.Hide:
					if (commandBase2 != null && !this.Contains(commandBase))
					{
						commandBase2.a(true);
						commandBase.a = commandBase2;
						continue;
					}
					continue;
				}
				if (commandBase2 != null)
				{
					if (!this.Contains(commandBase))
					{
						commandBase.a = commandBase2;
						this.a(commandBase2, commandBase);
					}
				}
				else
				{
					base.List.Add(commandBase);
				}
			}
			JNSBU comparer = new JNSBU(this);
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003A5C File Offset: 0x00001C5C
		internal void d()
		{
			for (int i = 0; i < base.Count; i++)
			{
				CommandBase commandBase = (CommandBase)base.List[i];
				if (!commandBase.g())
				{
					commandBase.a(false);
					CommandType commandType = commandBase.CommandType;
					switch (commandType)
					{
					case CommandType.DropDownButton:
						((DropDownCommand)commandBase).Commands.d();
						break;
					case CommandType.ButtonGroup:
						((ButtonGroup)commandBase).Commands.d();
						break;
					case CommandType.ContainerControl:
						break;
					case CommandType.Box:
						((CommandBox)commandBase).Commands.d();
						break;
					default:
						if (commandType == CommandType.Gallery)
						{
							((Gallery)commandBase).Commands.d();
							((Gallery)commandBase).GalleryItems.e();
						}
						break;
					}
				}
				else if (commandBase.a != null)
				{
					if (commandBase.MergeType == CommandMergeType.Hide)
					{
						commandBase.a.a(false);
					}
					else
					{
						this.a(commandBase, commandBase.a);
					}
					if (!this.a)
					{
						commandBase.a = null;
						if (this.a != null)
						{
							commandBase.a(this.a.Ribbon, false);
						}
						else
						{
							commandBase.b(false);
						}
						commandBase.a = null;
					}
				}
				else
				{
					this.Remove(commandBase);
					i--;
					if (!this.a)
					{
						if (this.a != null)
						{
							commandBase.a(this.a.Ribbon, false);
						}
						else
						{
							commandBase.b(false);
						}
						commandBase.a = null;
					}
				}
			}
			JNSBX comparer = new JNSBX(this);
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003BF0 File Offset: 0x00001DF0
		internal void a(CommandBase A_1, CommandBase A_2)
		{
			int num = base.List.IndexOf(A_1);
			base.List[num] = A_2;
			A_2.a(num);
		}

		// Token: 0x04000021 RID: 33
		internal JNSQ a;

		// Token: 0x04000022 RID: 34
		private bool a;
	}
}
