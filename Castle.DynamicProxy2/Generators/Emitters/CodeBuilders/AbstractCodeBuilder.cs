using System;
using System.Collections;
using System.Reflection.Emit;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators.Emitters.CodeBuilders
{
	// Token: 0x02000002 RID: 2
	public abstract class AbstractCodeBuilder
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		protected AbstractCodeBuilder(ILGenerator generator)
		{
			this.generator = generator;
			this.stmts = new ArrayList();
			this.ilmarkers = new ArrayList();
			this.isEmpty = true;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020FC File Offset: 0x000010FC
		public ILGenerator Generator
		{
			get
			{
				return this.generator;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00001104
		public AbstractCodeBuilder AddStatement(Statement stmt)
		{
			this.SetNonEmpty();
			this.stmts.Add(stmt);
			return this;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000211C File Offset: 0x0000111C
		public LocalReference DeclareLocal(Type type)
		{
			LocalReference localReference = new LocalReference(type);
			this.ilmarkers.Add(localReference);
			return localReference;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000213E File Offset: 0x0000113E
		public void SetNonEmpty()
		{
			this.isEmpty = false;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002147 File Offset: 0x00001147
		internal bool IsEmpty
		{
			get
			{
				return this.isEmpty;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002150 File Offset: 0x00001150
		internal void Generate(IMemberEmitter member, ILGenerator il)
		{
			foreach (object obj in this.ilmarkers)
			{
				Reference reference = (Reference)obj;
				reference.Generate(il);
			}
			foreach (object obj2 in this.stmts)
			{
				Statement statement = (Statement)obj2;
				statement.Emit(member, il);
			}
		}

		// Token: 0x04000001 RID: 1
		private bool isEmpty;

		// Token: 0x04000002 RID: 2
		private ILGenerator generator;

		// Token: 0x04000003 RID: 3
		private ArrayList stmts;

		// Token: 0x04000004 RID: 4
		private ArrayList ilmarkers;
	}
}
