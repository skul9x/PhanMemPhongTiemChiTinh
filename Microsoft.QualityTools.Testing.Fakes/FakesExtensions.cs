using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.QualityTools.Testing.Fakes.Shims;

namespace Microsoft.QualityTools.Testing.Fakes
{
	// Token: 0x02000020 RID: 32
	[__Instrument]
	public static class FakesExtensions
	{
		// Token: 0x0600007B RID: 123 RVA: 0x000033A1 File Offset: 0x000015A1
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1> Uncurrify<T0, T1>(FakesDelegates.Action<T1> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1>(new FakesExtensions.UncurrifyActionClosure<T0, T1>(action).Get);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000033B9 File Offset: 0x000015B9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, TResult> Uncurrify<T0, T1, TResult>(FakesDelegates.Func<T1, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, TResult>(func).Get);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000033D1 File Offset: 0x000015D1
		public static FakesDelegates.OutAction<T0, T1, TOut> Uncurrify<T0, T1, TOut>(FakesDelegates.OutAction<T1, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, TOut>(action).Get);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000033E9 File Offset: 0x000015E9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, TOut1, TOut2> Uncurrify<T0, T1, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, TOut1, TOut2>(action).Get);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003401 File Offset: 0x00001601
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, TOut, TResult> Uncurrify<T0, T1, TOut, TResult>(FakesDelegates.OutFunc<T1, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, TOut, TResult>(func).Get);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003419 File Offset: 0x00001619
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, TOut1, TOut2, TResult> Uncurrify<T0, T1, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003431 File Offset: 0x00001631
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, TRef> Uncurrify<T0, T1, TRef>(FakesDelegates.RefAction<T1, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, TRef>(action).Get);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003449 File Offset: 0x00001649
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, TRef1, TRef2> Uncurrify<T0, T1, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, TRef1, TRef2>(action).Get);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003461 File Offset: 0x00001661
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, TRef, TResult> Uncurrify<T0, T1, TRef, TResult>(FakesDelegates.RefFunc<T1, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, TRef, TResult>(func).Get);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003479 File Offset: 0x00001679
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, TRef1, TRef2, TResult> Uncurrify<T0, T1, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003491 File Offset: 0x00001691
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2> Uncurrify<T0, T1, T2>(FakesDelegates.Action<T1, T2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2>(action).Get);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000034A9 File Offset: 0x000016A9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, TResult> Uncurrify<T0, T1, T2, TResult>(FakesDelegates.Func<T1, T2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, TResult>(func).Get);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000034C1 File Offset: 0x000016C1
		public static FakesDelegates.OutAction<T0, T1, T2, TOut> Uncurrify<T0, T1, T2, TOut>(FakesDelegates.OutAction<T1, T2, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, TOut>(action).Get);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000034D9 File Offset: 0x000016D9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, TOut1, TOut2> Uncurrify<T0, T1, T2, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, TOut1, TOut2>(action).Get);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000034F1 File Offset: 0x000016F1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, TOut, TResult> Uncurrify<T0, T1, T2, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, TOut, TResult>(func).Get);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003509 File Offset: 0x00001709
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003521 File Offset: 0x00001721
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, TRef> Uncurrify<T0, T1, T2, TRef>(FakesDelegates.RefAction<T1, T2, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, TRef>(action).Get);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003539 File Offset: 0x00001739
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, TRef1, TRef2> Uncurrify<T0, T1, T2, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, TRef1, TRef2>(action).Get);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003551 File Offset: 0x00001751
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, TRef, TResult> Uncurrify<T0, T1, T2, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, TRef, TResult>(func).Get);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003569 File Offset: 0x00001769
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003581 File Offset: 0x00001781
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3> Uncurrify<T0, T1, T2, T3>(FakesDelegates.Action<T1, T2, T3> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3>(action).Get);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003599 File Offset: 0x00001799
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, TResult> Uncurrify<T0, T1, T2, T3, TResult>(FakesDelegates.Func<T1, T2, T3, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, TResult>(func).Get);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000035B1 File Offset: 0x000017B1
		public static FakesDelegates.OutAction<T0, T1, T2, T3, TOut> Uncurrify<T0, T1, T2, T3, TOut>(FakesDelegates.OutAction<T1, T2, T3, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, TOut>(action).Get);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000035C9 File Offset: 0x000017C9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, TOut1, TOut2>(action).Get);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000035E1 File Offset: 0x000017E1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, TOut, TResult> Uncurrify<T0, T1, T2, T3, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, TOut, TResult>(func).Get);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000035F9 File Offset: 0x000017F9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003611 File Offset: 0x00001811
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, TRef> Uncurrify<T0, T1, T2, T3, TRef>(FakesDelegates.RefAction<T1, T2, T3, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, TRef>(action).Get);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00003629 File Offset: 0x00001829
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, TRef1, TRef2>(action).Get);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003641 File Offset: 0x00001841
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, TRef, TResult> Uncurrify<T0, T1, T2, T3, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, TRef, TResult>(func).Get);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003659 File Offset: 0x00001859
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003671 File Offset: 0x00001871
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4> Uncurrify<T0, T1, T2, T3, T4>(FakesDelegates.Action<T1, T2, T3, T4> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4>(action).Get);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003689 File Offset: 0x00001889
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, TResult> Uncurrify<T0, T1, T2, T3, T4, TResult>(FakesDelegates.Func<T1, T2, T3, T4, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, TResult>(func).Get);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000036A1 File Offset: 0x000018A1
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, TOut> Uncurrify<T0, T1, T2, T3, T4, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, TOut>(action).Get);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000036B9 File Offset: 0x000018B9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, TOut1, TOut2>(action).Get);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000036D1 File Offset: 0x000018D1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, TOut, TResult>(func).Get);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000036E9 File Offset: 0x000018E9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003701 File Offset: 0x00001901
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, TRef> Uncurrify<T0, T1, T2, T3, T4, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, TRef>(action).Get);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003719 File Offset: 0x00001919
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003731 File Offset: 0x00001931
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, TRef, TResult>(func).Get);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00003749 File Offset: 0x00001949
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003761 File Offset: 0x00001961
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5> Uncurrify<T0, T1, T2, T3, T4, T5>(FakesDelegates.Action<T1, T2, T3, T4, T5> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5>(action).Get);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003779 File Offset: 0x00001979
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, TResult>(func).Get);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00003791 File Offset: 0x00001991
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, TOut>(action).Get);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000037A9 File Offset: 0x000019A9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000037C1 File Offset: 0x000019C1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, TOut, TResult>(func).Get);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000037D9 File Offset: 0x000019D9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000037F1 File Offset: 0x000019F1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, TRef>(action).Get);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003809 File Offset: 0x00001A09
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003821 File Offset: 0x00001A21
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, TRef, TResult>(func).Get);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003839 File Offset: 0x00001A39
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003851 File Offset: 0x00001A51
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6> Uncurrify<T0, T1, T2, T3, T4, T5, T6>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6>(action).Get);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003869 File Offset: 0x00001A69
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, TResult>(func).Get);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003881 File Offset: 0x00001A81
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, TOut>(action).Get);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003899 File Offset: 0x00001A99
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000038B1 File Offset: 0x00001AB1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, TOut, TResult>(func).Get);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000038C9 File Offset: 0x00001AC9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000038E1 File Offset: 0x00001AE1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, TRef>(action).Get);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000038F9 File Offset: 0x00001AF9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003911 File Offset: 0x00001B11
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, TRef, TResult>(func).Get);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003929 File Offset: 0x00001B29
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003941 File Offset: 0x00001B41
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7>(action).Get);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00003959 File Offset: 0x00001B59
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TResult>(func).Get);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00003971 File Offset: 0x00001B71
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut>(action).Get);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003989 File Offset: 0x00001B89
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000039A1 File Offset: 0x00001BA1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut, TResult>(func).Get);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000039B9 File Offset: 0x00001BB9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000039D1 File Offset: 0x00001BD1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef>(action).Get);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000039E9 File Offset: 0x00001BE9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00003A01 File Offset: 0x00001C01
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef, TResult>(func).Get);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003A19 File Offset: 0x00001C19
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00003A31 File Offset: 0x00001C31
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8>(action).Get);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00003A49 File Offset: 0x00001C49
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TResult>(func).Get);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003A61 File Offset: 0x00001C61
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut>(action).Get);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003A79 File Offset: 0x00001C79
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003A91 File Offset: 0x00001C91
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult>(func).Get);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003AA9 File Offset: 0x00001CA9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003AC1 File Offset: 0x00001CC1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef>(action).Get);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003AD9 File Offset: 0x00001CD9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003AF1 File Offset: 0x00001CF1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult>(func).Get);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00003B09 File Offset: 0x00001D09
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003B21 File Offset: 0x00001D21
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(action).Get);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003B39 File Offset: 0x00001D39
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(func).Get);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00003B51 File Offset: 0x00001D51
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut>(action).Get);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003B69 File Offset: 0x00001D69
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00003B81 File Offset: 0x00001D81
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult>(func).Get);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00003B99 File Offset: 0x00001D99
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00003BB1 File Offset: 0x00001DB1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef>(action).Get);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00003BC9 File Offset: 0x00001DC9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00003BE1 File Offset: 0x00001DE1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult>(func).Get);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00003BF9 File Offset: 0x00001DF9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003C11 File Offset: 0x00001E11
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(action).Get);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003C29 File Offset: 0x00001E29
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(func).Get);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003C41 File Offset: 0x00001E41
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut>(action).Get);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003C59 File Offset: 0x00001E59
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003C71 File Offset: 0x00001E71
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult>(func).Get);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00003C89 File Offset: 0x00001E89
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003CA1 File Offset: 0x00001EA1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef>(action).Get);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003CB9 File Offset: 0x00001EB9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003CD1 File Offset: 0x00001ED1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult>(func).Get);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003CE9 File Offset: 0x00001EE9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003D01 File Offset: 0x00001F01
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(action).Get);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003D19 File Offset: 0x00001F19
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(func).Get);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003D31 File Offset: 0x00001F31
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut>(action).Get);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003D49 File Offset: 0x00001F49
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003D61 File Offset: 0x00001F61
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult>(func).Get);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003D79 File Offset: 0x00001F79
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003D91 File Offset: 0x00001F91
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef>(action).Get);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003DA9 File Offset: 0x00001FA9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003DC1 File Offset: 0x00001FC1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult>(func).Get);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003DD9 File Offset: 0x00001FD9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003DF1 File Offset: 0x00001FF1
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(action).Get);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003E09 File Offset: 0x00002009
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(func).Get);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00003E21 File Offset: 0x00002021
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut>(action).Get);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003E39 File Offset: 0x00002039
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003E51 File Offset: 0x00002051
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult>(func).Get);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00003E69 File Offset: 0x00002069
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003E81 File Offset: 0x00002081
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef>(action).Get);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00003E99 File Offset: 0x00002099
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00003EB1 File Offset: 0x000020B1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult>(func).Get);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00003EC9 File Offset: 0x000020C9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00003EE1 File Offset: 0x000020E1
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(action).Get);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003EF9 File Offset: 0x000020F9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(func).Get);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00003F11 File Offset: 0x00002111
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut>(action).Get);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003F29 File Offset: 0x00002129
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2>(action).Get);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003F41 File Offset: 0x00002141
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult>(func).Get);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00003F59 File Offset: 0x00002159
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00003F71 File Offset: 0x00002171
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef>(action).Get);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00003F89 File Offset: 0x00002189
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2>(action).Get);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00003FA1 File Offset: 0x000021A1
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult>(func).Get);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00003FB9 File Offset: 0x000021B9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00003FD1 File Offset: 0x000021D1
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(action).Get);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003FE9 File Offset: 0x000021E9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(func).Get);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004001 File Offset: 0x00002201
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut>(action).Get);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00004019 File Offset: 0x00002219
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2>(action).Get);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004031 File Offset: 0x00002231
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult>(func).Get);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00004049 File Offset: 0x00002249
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00004061 File Offset: 0x00002261
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef>(action).Get);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00004079 File Offset: 0x00002279
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2>(action).Get);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00004091 File Offset: 0x00002291
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult>(func).Get);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000040A9 File Offset: 0x000022A9
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000040C1 File Offset: 0x000022C1
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(action).Get);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000040D9 File Offset: 0x000022D9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(func).Get);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000040F1 File Offset: 0x000022F1
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut>(action).Get);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00004109 File Offset: 0x00002309
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2>(action).Get);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00004121 File Offset: 0x00002321
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult>(func).Get);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00004139 File Offset: 0x00002339
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00004151 File Offset: 0x00002351
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef>(action).Get);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00004169 File Offset: 0x00002369
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2>(action).Get);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00004181 File Offset: 0x00002381
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult>(func).Get);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00004199 File Offset: 0x00002399
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000041B1 File Offset: 0x000023B1
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(action).Get);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000041C9 File Offset: 0x000023C9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(func).Get);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000041E1 File Offset: 0x000023E1
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut>(action).Get);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000041F9 File Offset: 0x000023F9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2>(action).Get);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00004211 File Offset: 0x00002411
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult>(func).Get);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00004229 File Offset: 0x00002429
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00004241 File Offset: 0x00002441
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef>(action).Get);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00004259 File Offset: 0x00002459
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2>(action).Get);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00004271 File Offset: 0x00002471
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult>(func).Get);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00004289 File Offset: 0x00002489
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000042A1 File Offset: 0x000024A1
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(action).Get);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000042B9 File Offset: 0x000024B9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult>(func).Get);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000042D1 File Offset: 0x000024D1
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut>(action).Get);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000042E9 File Offset: 0x000024E9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2>(action).Get);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00004301 File Offset: 0x00002501
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult>(func).Get);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00004319 File Offset: 0x00002519
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00004331 File Offset: 0x00002531
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef>(action).Get);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00004349 File Offset: 0x00002549
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2>(action).Get);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00004361 File Offset: 0x00002561
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult>(func).Get);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00004379 File Offset: 0x00002579
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00004391 File Offset: 0x00002591
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(new FakesExtensions.UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(action).Get);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000043A9 File Offset: 0x000025A9
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult>(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult>(new FakesExtensions.UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult>(func).Get);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000043C1 File Offset: 0x000025C1
		public static FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut>(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut>(new FakesExtensions.UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut>(action).Get);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000043D9 File Offset: 0x000025D9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2>(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2>(new FakesExtensions.UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2>(action).Get);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000043F1 File Offset: 0x000025F1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult>(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult>(new FakesExtensions.UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult>(func).Get);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00004409 File Offset: 0x00002609
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult>(new FakesExtensions.UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00004421 File Offset: 0x00002621
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef>(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef>(new FakesExtensions.UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef>(action).Get);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004439 File Offset: 0x00002639
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2>(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2>(new FakesExtensions.UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2>(action).Get);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00004451 File Offset: 0x00002651
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult>(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult>(new FakesExtensions.UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult>(func).Get);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004469 File Offset: 0x00002669
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult> Uncurrify<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult>(new FakesExtensions.UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004481 File Offset: 0x00002681
		[DebuggerNonUserCode]
		public static FakesDelegates.Action<T0> Uncurrify<T0>(FakesDelegates.Action action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.Action<T0>(new FakesExtensions.UnCurryActionClosure<T0>(action).Get);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00004499 File Offset: 0x00002699
		[DebuggerNonUserCode]
		public static FakesDelegates.Func<T0, TResult> Uncurrify<T0, TResult>(FakesDelegates.Func<TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.Func<T0, TResult>(new FakesExtensions.UnCurryFuncClosure<T0, TResult>(func).Get);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000044B1 File Offset: 0x000026B1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutAction<T0, TOut> Uncurrify<T0, TOut>(FakesDelegates.OutAction<TOut> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutAction<T0, TOut>(new FakesExtensions.UnCurryOutActionClosure<T0, TOut>(action).Get);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000044C9 File Offset: 0x000026C9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutAction<T0, TOut1, TOut2> Uncurrify<T0, TOut1, TOut2>(FakesDelegates.OutOutAction<TOut1, TOut2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutAction<T0, TOut1, TOut2>(new FakesExtensions.UnCurryOutOutActionClosure<T0, TOut1, TOut2>(action).Get);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000044E1 File Offset: 0x000026E1
		[DebuggerNonUserCode]
		public static FakesDelegates.OutFunc<T0, TOut, TResult> Uncurrify<T0, TOut, TResult>(FakesDelegates.OutFunc<TOut, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutFunc<T0, TOut, TResult>(new FakesExtensions.UnCurryOutFuncClosure<T0, TOut, TResult>(func).Get);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000044F9 File Offset: 0x000026F9
		[DebuggerNonUserCode]
		public static FakesDelegates.OutOutFunc<T0, TOut1, TOut2, TResult> Uncurrify<T0, TOut1, TOut2, TResult>(FakesDelegates.OutOutFunc<TOut1, TOut2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.OutOutFunc<T0, TOut1, TOut2, TResult>(new FakesExtensions.UnCurryOutOutFuncClosure<T0, TOut1, TOut2, TResult>(func).Get);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00004511 File Offset: 0x00002711
		[DebuggerNonUserCode]
		public static FakesDelegates.RefAction<T0, TRef> Uncurrify<T0, TRef>(FakesDelegates.RefAction<TRef> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefAction<T0, TRef>(new FakesExtensions.UnCurryRefActionClosure<T0, TRef>(action).Get);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00004529 File Offset: 0x00002729
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefAction<T0, TRef1, TRef2> Uncurrify<T0, TRef1, TRef2>(FakesDelegates.RefRefAction<TRef1, TRef2> action)
		{
			if (action == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefAction<T0, TRef1, TRef2>(new FakesExtensions.UnCurryRefRefActionClosure<T0, TRef1, TRef2>(action).Get);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004541 File Offset: 0x00002741
		[DebuggerNonUserCode]
		public static FakesDelegates.RefFunc<T0, TRef, TResult> Uncurrify<T0, TRef, TResult>(FakesDelegates.RefFunc<TRef, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefFunc<T0, TRef, TResult>(new FakesExtensions.UnCurryRefFuncClosure<T0, TRef, TResult>(func).Get);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00004559 File Offset: 0x00002759
		[DebuggerNonUserCode]
		public static FakesDelegates.RefRefFunc<T0, TRef1, TRef2, TResult> Uncurrify<T0, TRef1, TRef2, TResult>(FakesDelegates.RefRefFunc<TRef1, TRef2, TResult> func)
		{
			if (func == null)
			{
				return null;
			}
			return new FakesDelegates.RefRefFunc<T0, TRef1, TRef2, TResult>(new FakesExtensions.UnCurryRefRefFuncClosure<T0, TRef1, TRef2, TResult>(func).Get);
		}

		// Token: 0x02000021 RID: 33
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1> : Uncurrifier<FakesDelegates.Action<T1>>
		{
			// Token: 0x06000139 RID: 313 RVA: 0x00004571 File Offset: 0x00002771
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1> action) : base(action)
			{
			}

			// Token: 0x0600013A RID: 314 RVA: 0x0000457A File Offset: 0x0000277A
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1)
			{
				this.InnerDelegate(t1);
			}
		}

		// Token: 0x02000022 RID: 34
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, TResult> : Uncurrifier<FakesDelegates.Func<T1, TResult>>
		{
			// Token: 0x0600013B RID: 315 RVA: 0x00004588 File Offset: 0x00002788
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, TResult> func) : base(func)
			{
			}

			// Token: 0x0600013C RID: 316 RVA: 0x00004591 File Offset: 0x00002791
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1)
			{
				return this.InnerDelegate(t1);
			}
		}

		// Token: 0x02000023 RID: 35
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, TOut>>
		{
			// Token: 0x0600013D RID: 317 RVA: 0x0000459F File Offset: 0x0000279F
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, TOut> action) : base(action)
			{
			}

			// Token: 0x0600013E RID: 318 RVA: 0x000045A8 File Offset: 0x000027A8
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, out TOut @out)
			{
				this.InnerDelegate(t1, out @out);
			}
		}

		// Token: 0x02000024 RID: 36
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, TOut1, TOut2>>
		{
			// Token: 0x0600013F RID: 319 RVA: 0x000045B7 File Offset: 0x000027B7
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000140 RID: 320 RVA: 0x000045C0 File Offset: 0x000027C0
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, out out1, out out2);
			}
		}

		// Token: 0x02000025 RID: 37
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, TOut, TResult>>
		{
			// Token: 0x06000141 RID: 321 RVA: 0x000045D1 File Offset: 0x000027D1
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x06000142 RID: 322 RVA: 0x000045DA File Offset: 0x000027DA
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, out TOut @out)
			{
				return this.InnerDelegate(t1, out @out);
			}
		}

		// Token: 0x02000026 RID: 38
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, TOut1, TOut2, TResult>>
		{
			// Token: 0x06000143 RID: 323 RVA: 0x000045E9 File Offset: 0x000027E9
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000144 RID: 324 RVA: 0x000045F2 File Offset: 0x000027F2
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, out out1, out out2);
			}
		}

		// Token: 0x02000027 RID: 39
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, TRef>>
		{
			// Token: 0x06000145 RID: 325 RVA: 0x00004603 File Offset: 0x00002803
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, TRef> action) : base(action)
			{
			}

			// Token: 0x06000146 RID: 326 RVA: 0x0000460C File Offset: 0x0000280C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, ref TRef @ref)
			{
				this.InnerDelegate(t1, ref @ref);
			}
		}

		// Token: 0x02000028 RID: 40
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, TRef1, TRef2>>
		{
			// Token: 0x06000147 RID: 327 RVA: 0x0000461B File Offset: 0x0000281B
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000148 RID: 328 RVA: 0x00004624 File Offset: 0x00002824
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000029 RID: 41
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, TRef, TResult>>
		{
			// Token: 0x06000149 RID: 329 RVA: 0x00004635 File Offset: 0x00002835
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x0600014A RID: 330 RVA: 0x0000463E File Offset: 0x0000283E
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, ref TRef @ref)
			{
				return this.InnerDelegate(t1, ref @ref);
			}
		}

		// Token: 0x0200002A RID: 42
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, TRef1, TRef2, TResult>>
		{
			// Token: 0x0600014B RID: 331 RVA: 0x0000464D File Offset: 0x0000284D
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00004656 File Offset: 0x00002856
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200002B RID: 43
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2> : Uncurrifier<FakesDelegates.Action<T1, T2>>
		{
			// Token: 0x0600014D RID: 333 RVA: 0x00004667 File Offset: 0x00002867
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2> action) : base(action)
			{
			}

			// Token: 0x0600014E RID: 334 RVA: 0x00004670 File Offset: 0x00002870
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2)
			{
				this.InnerDelegate(t1, t2);
			}
		}

		// Token: 0x0200002C RID: 44
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, TResult>>
		{
			// Token: 0x0600014F RID: 335 RVA: 0x0000467F File Offset: 0x0000287F
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000150 RID: 336 RVA: 0x00004688 File Offset: 0x00002888
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2)
			{
				return this.InnerDelegate(t1, t2);
			}
		}

		// Token: 0x0200002D RID: 45
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, TOut>>
		{
			// Token: 0x06000151 RID: 337 RVA: 0x00004697 File Offset: 0x00002897
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, TOut> action) : base(action)
			{
			}

			// Token: 0x06000152 RID: 338 RVA: 0x000046A0 File Offset: 0x000028A0
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, out TOut @out)
			{
				this.InnerDelegate(t1, t2, out @out);
			}
		}

		// Token: 0x0200002E RID: 46
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, TOut1, TOut2>>
		{
			// Token: 0x06000153 RID: 339 RVA: 0x000046B1 File Offset: 0x000028B1
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000154 RID: 340 RVA: 0x000046BA File Offset: 0x000028BA
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, out out1, out out2);
			}
		}

		// Token: 0x0200002F RID: 47
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, TOut, TResult>>
		{
			// Token: 0x06000155 RID: 341 RVA: 0x000046CD File Offset: 0x000028CD
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x06000156 RID: 342 RVA: 0x000046D6 File Offset: 0x000028D6
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, out @out);
			}
		}

		// Token: 0x02000030 RID: 48
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, TOut1, TOut2, TResult>>
		{
			// Token: 0x06000157 RID: 343 RVA: 0x000046E7 File Offset: 0x000028E7
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000158 RID: 344 RVA: 0x000046F0 File Offset: 0x000028F0
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, out out1, out out2);
			}
		}

		// Token: 0x02000031 RID: 49
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, TRef>>
		{
			// Token: 0x06000159 RID: 345 RVA: 0x00004703 File Offset: 0x00002903
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, TRef> action) : base(action)
			{
			}

			// Token: 0x0600015A RID: 346 RVA: 0x0000470C File Offset: 0x0000290C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, ref @ref);
			}
		}

		// Token: 0x02000032 RID: 50
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, TRef1, TRef2>>
		{
			// Token: 0x0600015B RID: 347 RVA: 0x0000471D File Offset: 0x0000291D
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x0600015C RID: 348 RVA: 0x00004726 File Offset: 0x00002926
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000033 RID: 51
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, TRef, TResult>>
		{
			// Token: 0x0600015D RID: 349 RVA: 0x00004739 File Offset: 0x00002939
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x0600015E RID: 350 RVA: 0x00004742 File Offset: 0x00002942
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, ref @ref);
			}
		}

		// Token: 0x02000034 RID: 52
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, TRef1, TRef2, TResult>>
		{
			// Token: 0x0600015F RID: 351 RVA: 0x00004753 File Offset: 0x00002953
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000160 RID: 352 RVA: 0x0000475C File Offset: 0x0000295C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000035 RID: 53
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3> : Uncurrifier<FakesDelegates.Action<T1, T2, T3>>
		{
			// Token: 0x06000161 RID: 353 RVA: 0x0000476F File Offset: 0x0000296F
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3> action) : base(action)
			{
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00004778 File Offset: 0x00002978
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3)
			{
				this.InnerDelegate(t1, t2, t3);
			}
		}

		// Token: 0x02000036 RID: 54
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, TResult>>
		{
			// Token: 0x06000163 RID: 355 RVA: 0x00004789 File Offset: 0x00002989
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, TResult> func) : base(func)
			{
			}

			// Token: 0x06000164 RID: 356 RVA: 0x00004792 File Offset: 0x00002992
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3)
			{
				return this.InnerDelegate(t1, t2, t3);
			}
		}

		// Token: 0x02000037 RID: 55
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, TOut>>
		{
			// Token: 0x06000165 RID: 357 RVA: 0x000047A3 File Offset: 0x000029A3
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, TOut> action) : base(action)
			{
			}

			// Token: 0x06000166 RID: 358 RVA: 0x000047AC File Offset: 0x000029AC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, out @out);
			}
		}

		// Token: 0x02000038 RID: 56
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, TOut1, TOut2>>
		{
			// Token: 0x06000167 RID: 359 RVA: 0x000047BF File Offset: 0x000029BF
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000168 RID: 360 RVA: 0x000047C8 File Offset: 0x000029C8
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, out out1, out out2);
			}
		}

		// Token: 0x02000039 RID: 57
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, TOut, TResult>>
		{
			// Token: 0x06000169 RID: 361 RVA: 0x000047DD File Offset: 0x000029DD
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x0600016A RID: 362 RVA: 0x000047E6 File Offset: 0x000029E6
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, out @out);
			}
		}

		// Token: 0x0200003A RID: 58
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, TOut1, TOut2, TResult>>
		{
			// Token: 0x0600016B RID: 363 RVA: 0x000047F9 File Offset: 0x000029F9
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x0600016C RID: 364 RVA: 0x00004802 File Offset: 0x00002A02
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, out out1, out out2);
			}
		}

		// Token: 0x0200003B RID: 59
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, TRef>>
		{
			// Token: 0x0600016D RID: 365 RVA: 0x00004817 File Offset: 0x00002A17
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, TRef> action) : base(action)
			{
			}

			// Token: 0x0600016E RID: 366 RVA: 0x00004820 File Offset: 0x00002A20
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, ref @ref);
			}
		}

		// Token: 0x0200003C RID: 60
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, TRef1, TRef2>>
		{
			// Token: 0x0600016F RID: 367 RVA: 0x00004833 File Offset: 0x00002A33
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000170 RID: 368 RVA: 0x0000483C File Offset: 0x00002A3C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200003D RID: 61
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, TRef, TResult>>
		{
			// Token: 0x06000171 RID: 369 RVA: 0x00004851 File Offset: 0x00002A51
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x06000172 RID: 370 RVA: 0x0000485A File Offset: 0x00002A5A
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, ref @ref);
			}
		}

		// Token: 0x0200003E RID: 62
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, TRef1, TRef2, TResult>>
		{
			// Token: 0x06000173 RID: 371 RVA: 0x0000486D File Offset: 0x00002A6D
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000174 RID: 372 RVA: 0x00004876 File Offset: 0x00002A76
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200003F RID: 63
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4>>
		{
			// Token: 0x06000175 RID: 373 RVA: 0x0000488B File Offset: 0x00002A8B
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4> action) : base(action)
			{
			}

			// Token: 0x06000176 RID: 374 RVA: 0x00004894 File Offset: 0x00002A94
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4)
			{
				this.InnerDelegate(t1, t2, t3, t4);
			}
		}

		// Token: 0x02000040 RID: 64
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, TResult>>
		{
			// Token: 0x06000177 RID: 375 RVA: 0x000048A7 File Offset: 0x00002AA7
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, TResult> func) : base(func)
			{
			}

			// Token: 0x06000178 RID: 376 RVA: 0x000048B0 File Offset: 0x00002AB0
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4)
			{
				return this.InnerDelegate(t1, t2, t3, t4);
			}
		}

		// Token: 0x02000041 RID: 65
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, TOut>>
		{
			// Token: 0x06000179 RID: 377 RVA: 0x000048C3 File Offset: 0x00002AC3
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, TOut> action) : base(action)
			{
			}

			// Token: 0x0600017A RID: 378 RVA: 0x000048CC File Offset: 0x00002ACC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, out @out);
			}
		}

		// Token: 0x02000042 RID: 66
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, TOut1, TOut2>>
		{
			// Token: 0x0600017B RID: 379 RVA: 0x000048E1 File Offset: 0x00002AE1
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x0600017C RID: 380 RVA: 0x000048EA File Offset: 0x00002AEA
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, out out1, out out2);
			}
		}

		// Token: 0x02000043 RID: 67
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, TOut, TResult>>
		{
			// Token: 0x0600017D RID: 381 RVA: 0x00004901 File Offset: 0x00002B01
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x0600017E RID: 382 RVA: 0x0000490A File Offset: 0x00002B0A
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, out @out);
			}
		}

		// Token: 0x02000044 RID: 68
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, TOut1, TOut2, TResult>>
		{
			// Token: 0x0600017F RID: 383 RVA: 0x0000491F File Offset: 0x00002B1F
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000180 RID: 384 RVA: 0x00004928 File Offset: 0x00002B28
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, out out1, out out2);
			}
		}

		// Token: 0x02000045 RID: 69
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, TRef>>
		{
			// Token: 0x06000181 RID: 385 RVA: 0x0000493F File Offset: 0x00002B3F
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, TRef> action) : base(action)
			{
			}

			// Token: 0x06000182 RID: 386 RVA: 0x00004948 File Offset: 0x00002B48
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, ref @ref);
			}
		}

		// Token: 0x02000046 RID: 70
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, TRef1, TRef2>>
		{
			// Token: 0x06000183 RID: 387 RVA: 0x0000495D File Offset: 0x00002B5D
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000184 RID: 388 RVA: 0x00004966 File Offset: 0x00002B66
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000047 RID: 71
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, TRef, TResult>>
		{
			// Token: 0x06000185 RID: 389 RVA: 0x0000497D File Offset: 0x00002B7D
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x06000186 RID: 390 RVA: 0x00004986 File Offset: 0x00002B86
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, ref @ref);
			}
		}

		// Token: 0x02000048 RID: 72
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, TRef1, TRef2, TResult>>
		{
			// Token: 0x06000187 RID: 391 RVA: 0x0000499B File Offset: 0x00002B9B
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000188 RID: 392 RVA: 0x000049A4 File Offset: 0x00002BA4
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000049 RID: 73
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5>>
		{
			// Token: 0x06000189 RID: 393 RVA: 0x000049BB File Offset: 0x00002BBB
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5> action) : base(action)
			{
			}

			// Token: 0x0600018A RID: 394 RVA: 0x000049C4 File Offset: 0x00002BC4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5);
			}
		}

		// Token: 0x0200004A RID: 74
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, TResult>>
		{
			// Token: 0x0600018B RID: 395 RVA: 0x000049D9 File Offset: 0x00002BD9
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, TResult> func) : base(func)
			{
			}

			// Token: 0x0600018C RID: 396 RVA: 0x000049E2 File Offset: 0x00002BE2
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5);
			}
		}

		// Token: 0x0200004B RID: 75
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, TOut>>
		{
			// Token: 0x0600018D RID: 397 RVA: 0x000049F7 File Offset: 0x00002BF7
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, TOut> action) : base(action)
			{
			}

			// Token: 0x0600018E RID: 398 RVA: 0x00004A00 File Offset: 0x00002C00
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, out @out);
			}
		}

		// Token: 0x0200004C RID: 76
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, TOut1, TOut2>>
		{
			// Token: 0x0600018F RID: 399 RVA: 0x00004A17 File Offset: 0x00002C17
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000190 RID: 400 RVA: 0x00004A20 File Offset: 0x00002C20
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, out out1, out out2);
			}
		}

		// Token: 0x0200004D RID: 77
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, TOut, TResult>>
		{
			// Token: 0x06000191 RID: 401 RVA: 0x00004A39 File Offset: 0x00002C39
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x06000192 RID: 402 RVA: 0x00004A42 File Offset: 0x00002C42
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, out @out);
			}
		}

		// Token: 0x0200004E RID: 78
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, TOut1, TOut2, TResult>>
		{
			// Token: 0x06000193 RID: 403 RVA: 0x00004A59 File Offset: 0x00002C59
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000194 RID: 404 RVA: 0x00004A62 File Offset: 0x00002C62
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, out out1, out out2);
			}
		}

		// Token: 0x0200004F RID: 79
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, TRef>>
		{
			// Token: 0x06000195 RID: 405 RVA: 0x00004A7B File Offset: 0x00002C7B
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, TRef> action) : base(action)
			{
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00004A84 File Offset: 0x00002C84
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, ref @ref);
			}
		}

		// Token: 0x02000050 RID: 80
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, TRef1, TRef2>>
		{
			// Token: 0x06000197 RID: 407 RVA: 0x00004A9B File Offset: 0x00002C9B
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000198 RID: 408 RVA: 0x00004AA4 File Offset: 0x00002CA4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000051 RID: 81
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, TRef, TResult>>
		{
			// Token: 0x06000199 RID: 409 RVA: 0x00004ABD File Offset: 0x00002CBD
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x0600019A RID: 410 RVA: 0x00004AC6 File Offset: 0x00002CC6
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, ref @ref);
			}
		}

		// Token: 0x02000052 RID: 82
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, TRef1, TRef2, TResult>>
		{
			// Token: 0x0600019B RID: 411 RVA: 0x00004ADD File Offset: 0x00002CDD
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x0600019C RID: 412 RVA: 0x00004AE6 File Offset: 0x00002CE6
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000053 RID: 83
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6>>
		{
			// Token: 0x0600019D RID: 413 RVA: 0x00004AFF File Offset: 0x00002CFF
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6> action) : base(action)
			{
			}

			// Token: 0x0600019E RID: 414 RVA: 0x00004B08 File Offset: 0x00002D08
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6);
			}
		}

		// Token: 0x02000054 RID: 84
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, TResult>>
		{
			// Token: 0x0600019F RID: 415 RVA: 0x00004B1F File Offset: 0x00002D1F
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, TResult> func) : base(func)
			{
			}

			// Token: 0x060001A0 RID: 416 RVA: 0x00004B28 File Offset: 0x00002D28
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6);
			}
		}

		// Token: 0x02000055 RID: 85
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, TOut>>
		{
			// Token: 0x060001A1 RID: 417 RVA: 0x00004B3F File Offset: 0x00002D3F
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, TOut> action) : base(action)
			{
			}

			// Token: 0x060001A2 RID: 418 RVA: 0x00004B48 File Offset: 0x00002D48
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, out @out);
			}
		}

		// Token: 0x02000056 RID: 86
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, TOut1, TOut2>>
		{
			// Token: 0x060001A3 RID: 419 RVA: 0x00004B61 File Offset: 0x00002D61
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x060001A4 RID: 420 RVA: 0x00004B6C File Offset: 0x00002D6C
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, out out1, out out2);
			}
		}

		// Token: 0x02000057 RID: 87
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, TOut, TResult>>
		{
			// Token: 0x060001A5 RID: 421 RVA: 0x00004B92 File Offset: 0x00002D92
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x060001A6 RID: 422 RVA: 0x00004B9B File Offset: 0x00002D9B
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, out @out);
			}
		}

		// Token: 0x02000058 RID: 88
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult>>
		{
			// Token: 0x060001A7 RID: 423 RVA: 0x00004BB4 File Offset: 0x00002DB4
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001A8 RID: 424 RVA: 0x00004BC0 File Offset: 0x00002DC0
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, out out1, out out2);
			}
		}

		// Token: 0x02000059 RID: 89
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, TRef>>
		{
			// Token: 0x060001A9 RID: 425 RVA: 0x00004BE6 File Offset: 0x00002DE6
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, TRef> action) : base(action)
			{
			}

			// Token: 0x060001AA RID: 426 RVA: 0x00004BEF File Offset: 0x00002DEF
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, ref @ref);
			}
		}

		// Token: 0x0200005A RID: 90
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, TRef1, TRef2>>
		{
			// Token: 0x060001AB RID: 427 RVA: 0x00004C08 File Offset: 0x00002E08
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x060001AC RID: 428 RVA: 0x00004C14 File Offset: 0x00002E14
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200005B RID: 91
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, TRef, TResult>>
		{
			// Token: 0x060001AD RID: 429 RVA: 0x00004C3A File Offset: 0x00002E3A
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x060001AE RID: 430 RVA: 0x00004C43 File Offset: 0x00002E43
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, ref @ref);
			}
		}

		// Token: 0x0200005C RID: 92
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult>>
		{
			// Token: 0x060001AF RID: 431 RVA: 0x00004C5C File Offset: 0x00002E5C
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x00004C68 File Offset: 0x00002E68
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200005D RID: 93
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7>>
		{
			// Token: 0x060001B1 RID: 433 RVA: 0x00004C8E File Offset: 0x00002E8E
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7> action) : base(action)
			{
			}

			// Token: 0x060001B2 RID: 434 RVA: 0x00004C97 File Offset: 0x00002E97
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7);
			}
		}

		// Token: 0x0200005E RID: 94
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, TResult>>
		{
			// Token: 0x060001B3 RID: 435 RVA: 0x00004CB0 File Offset: 0x00002EB0
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, TResult> func) : base(func)
			{
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x00004CB9 File Offset: 0x00002EB9
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7);
			}
		}

		// Token: 0x0200005F RID: 95
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, TOut>>
		{
			// Token: 0x060001B5 RID: 437 RVA: 0x00004CD2 File Offset: 0x00002ED2
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, TOut> action) : base(action)
			{
			}

			// Token: 0x060001B6 RID: 438 RVA: 0x00004CDC File Offset: 0x00002EDC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, out @out);
			}
		}

		// Token: 0x02000060 RID: 96
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2>>
		{
			// Token: 0x060001B7 RID: 439 RVA: 0x00004D02 File Offset: 0x00002F02
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x060001B8 RID: 440 RVA: 0x00004D0C File Offset: 0x00002F0C
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, out out1, out out2);
			}
		}

		// Token: 0x02000061 RID: 97
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, TOut, TResult>>
		{
			// Token: 0x060001B9 RID: 441 RVA: 0x00004D34 File Offset: 0x00002F34
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x060001BA RID: 442 RVA: 0x00004D40 File Offset: 0x00002F40
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, out @out);
			}
		}

		// Token: 0x02000062 RID: 98
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult>>
		{
			// Token: 0x060001BB RID: 443 RVA: 0x00004D66 File Offset: 0x00002F66
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001BC RID: 444 RVA: 0x00004D70 File Offset: 0x00002F70
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, out out1, out out2);
			}
		}

		// Token: 0x02000063 RID: 99
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, TRef>>
		{
			// Token: 0x060001BD RID: 445 RVA: 0x00004D98 File Offset: 0x00002F98
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, TRef> action) : base(action)
			{
			}

			// Token: 0x060001BE RID: 446 RVA: 0x00004DA4 File Offset: 0x00002FA4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, ref @ref);
			}
		}

		// Token: 0x02000064 RID: 100
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2>>
		{
			// Token: 0x060001BF RID: 447 RVA: 0x00004DCA File Offset: 0x00002FCA
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x060001C0 RID: 448 RVA: 0x00004DD4 File Offset: 0x00002FD4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000065 RID: 101
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, TRef, TResult>>
		{
			// Token: 0x060001C1 RID: 449 RVA: 0x00004DFC File Offset: 0x00002FFC
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x060001C2 RID: 450 RVA: 0x00004E08 File Offset: 0x00003008
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, ref @ref);
			}
		}

		// Token: 0x02000066 RID: 102
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult>>
		{
			// Token: 0x060001C3 RID: 451 RVA: 0x00004E2E File Offset: 0x0000302E
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x00004E38 File Offset: 0x00003038
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000067 RID: 103
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8>>
		{
			// Token: 0x060001C5 RID: 453 RVA: 0x00004E60 File Offset: 0x00003060
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8> action) : base(action)
			{
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x00004E6C File Offset: 0x0000306C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8);
			}
		}

		// Token: 0x02000068 RID: 104
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult>>
		{
			// Token: 0x060001C7 RID: 455 RVA: 0x00004E92 File Offset: 0x00003092
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> func) : base(func)
			{
			}

			// Token: 0x060001C8 RID: 456 RVA: 0x00004E9C File Offset: 0x0000309C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8);
			}
		}

		// Token: 0x02000069 RID: 105
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, TOut>>
		{
			// Token: 0x060001C9 RID: 457 RVA: 0x00004EC2 File Offset: 0x000030C2
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, TOut> action) : base(action)
			{
			}

			// Token: 0x060001CA RID: 458 RVA: 0x00004ECC File Offset: 0x000030CC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, out @out);
			}
		}

		// Token: 0x0200006A RID: 106
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2>>
		{
			// Token: 0x060001CB RID: 459 RVA: 0x00004EF4 File Offset: 0x000030F4
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x060001CC RID: 460 RVA: 0x00004F00 File Offset: 0x00003100
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, out out1, out out2);
			}
		}

		// Token: 0x0200006B RID: 107
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult>>
		{
			// Token: 0x060001CD RID: 461 RVA: 0x00004F2A File Offset: 0x0000312A
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x060001CE RID: 462 RVA: 0x00004F34 File Offset: 0x00003134
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, out @out);
			}
		}

		// Token: 0x0200006C RID: 108
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult>>
		{
			// Token: 0x060001CF RID: 463 RVA: 0x00004F5C File Offset: 0x0000315C
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001D0 RID: 464 RVA: 0x00004F68 File Offset: 0x00003168
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, out out1, out out2);
			}
		}

		// Token: 0x0200006D RID: 109
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, TRef>>
		{
			// Token: 0x060001D1 RID: 465 RVA: 0x00004F92 File Offset: 0x00003192
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, TRef> action) : base(action)
			{
			}

			// Token: 0x060001D2 RID: 466 RVA: 0x00004F9C File Offset: 0x0000319C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, ref @ref);
			}
		}

		// Token: 0x0200006E RID: 110
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2>>
		{
			// Token: 0x060001D3 RID: 467 RVA: 0x00004FC4 File Offset: 0x000031C4
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x00004FD0 File Offset: 0x000031D0
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200006F RID: 111
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult>>
		{
			// Token: 0x060001D5 RID: 469 RVA: 0x00004FFA File Offset: 0x000031FA
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x060001D6 RID: 470 RVA: 0x00005004 File Offset: 0x00003204
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, ref @ref);
			}
		}

		// Token: 0x02000070 RID: 112
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult>>
		{
			// Token: 0x060001D7 RID: 471 RVA: 0x0000502C File Offset: 0x0000322C
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001D8 RID: 472 RVA: 0x00005038 File Offset: 0x00003238
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000071 RID: 113
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9>>
		{
			// Token: 0x060001D9 RID: 473 RVA: 0x00005062 File Offset: 0x00003262
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9> action) : base(action)
			{
			}

			// Token: 0x060001DA RID: 474 RVA: 0x0000506C File Offset: 0x0000326C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9);
			}
		}

		// Token: 0x02000072 RID: 114
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>>
		{
			// Token: 0x060001DB RID: 475 RVA: 0x00005094 File Offset: 0x00003294
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> func) : base(func)
			{
			}

			// Token: 0x060001DC RID: 476 RVA: 0x000050A0 File Offset: 0x000032A0
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9);
			}
		}

		// Token: 0x02000073 RID: 115
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut>>
		{
			// Token: 0x060001DD RID: 477 RVA: 0x000050C8 File Offset: 0x000032C8
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut> action) : base(action)
			{
			}

			// Token: 0x060001DE RID: 478 RVA: 0x000050D4 File Offset: 0x000032D4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, out @out);
			}
		}

		// Token: 0x02000074 RID: 116
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2>>
		{
			// Token: 0x060001DF RID: 479 RVA: 0x000050FE File Offset: 0x000032FE
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x00005108 File Offset: 0x00003308
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, out out1, out out2);
			}
		}

		// Token: 0x02000075 RID: 117
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult>>
		{
			// Token: 0x060001E1 RID: 481 RVA: 0x00005134 File Offset: 0x00003334
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x00005140 File Offset: 0x00003340
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, out @out);
			}
		}

		// Token: 0x02000076 RID: 118
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult>>
		{
			// Token: 0x060001E3 RID: 483 RVA: 0x0000516A File Offset: 0x0000336A
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x00005174 File Offset: 0x00003374
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, out out1, out out2);
			}
		}

		// Token: 0x02000077 RID: 119
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef>>
		{
			// Token: 0x060001E5 RID: 485 RVA: 0x000051A0 File Offset: 0x000033A0
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef> action) : base(action)
			{
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x000051AC File Offset: 0x000033AC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, ref @ref);
			}
		}

		// Token: 0x02000078 RID: 120
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2>>
		{
			// Token: 0x060001E7 RID: 487 RVA: 0x000051D6 File Offset: 0x000033D6
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x000051E0 File Offset: 0x000033E0
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000079 RID: 121
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult>>
		{
			// Token: 0x060001E9 RID: 489 RVA: 0x0000520C File Offset: 0x0000340C
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x060001EA RID: 490 RVA: 0x00005218 File Offset: 0x00003418
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, ref @ref);
			}
		}

		// Token: 0x0200007A RID: 122
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult>>
		{
			// Token: 0x060001EB RID: 491 RVA: 0x00005242 File Offset: 0x00003442
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001EC RID: 492 RVA: 0x0000524C File Offset: 0x0000344C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200007B RID: 123
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>
		{
			// Token: 0x060001ED RID: 493 RVA: 0x00005278 File Offset: 0x00003478
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> action) : base(action)
			{
			}

			// Token: 0x060001EE RID: 494 RVA: 0x00005284 File Offset: 0x00003484
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10);
			}
		}

		// Token: 0x0200007C RID: 124
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>>
		{
			// Token: 0x060001EF RID: 495 RVA: 0x000052AE File Offset: 0x000034AE
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> func) : base(func)
			{
			}

			// Token: 0x060001F0 RID: 496 RVA: 0x000052B8 File Offset: 0x000034B8
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10);
			}
		}

		// Token: 0x0200007D RID: 125
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut>>
		{
			// Token: 0x060001F1 RID: 497 RVA: 0x000052E2 File Offset: 0x000034E2
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut> action) : base(action)
			{
			}

			// Token: 0x060001F2 RID: 498 RVA: 0x000052EC File Offset: 0x000034EC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, out @out);
			}
		}

		// Token: 0x0200007E RID: 126
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2>>
		{
			// Token: 0x060001F3 RID: 499 RVA: 0x00005318 File Offset: 0x00003518
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x060001F4 RID: 500 RVA: 0x00005324 File Offset: 0x00003524
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, out out1, out out2);
			}
		}

		// Token: 0x0200007F RID: 127
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult>>
		{
			// Token: 0x060001F5 RID: 501 RVA: 0x00005352 File Offset: 0x00003552
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x0000535C File Offset: 0x0000355C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, out @out);
			}
		}

		// Token: 0x02000080 RID: 128
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult>>
		{
			// Token: 0x060001F7 RID: 503 RVA: 0x00005388 File Offset: 0x00003588
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x00005394 File Offset: 0x00003594
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, out out1, out out2);
			}
		}

		// Token: 0x02000081 RID: 129
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef>>
		{
			// Token: 0x060001F9 RID: 505 RVA: 0x000053C2 File Offset: 0x000035C2
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef> action) : base(action)
			{
			}

			// Token: 0x060001FA RID: 506 RVA: 0x000053CC File Offset: 0x000035CC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, ref @ref);
			}
		}

		// Token: 0x02000082 RID: 130
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2>>
		{
			// Token: 0x060001FB RID: 507 RVA: 0x000053F8 File Offset: 0x000035F8
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x060001FC RID: 508 RVA: 0x00005404 File Offset: 0x00003604
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000083 RID: 131
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult>>
		{
			// Token: 0x060001FD RID: 509 RVA: 0x00005432 File Offset: 0x00003632
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x060001FE RID: 510 RVA: 0x0000543C File Offset: 0x0000363C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, ref @ref);
			}
		}

		// Token: 0x02000084 RID: 132
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult>>
		{
			// Token: 0x060001FF RID: 511 RVA: 0x00005468 File Offset: 0x00003668
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000200 RID: 512 RVA: 0x00005474 File Offset: 0x00003674
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000085 RID: 133
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>>
		{
			// Token: 0x06000201 RID: 513 RVA: 0x000054A2 File Offset: 0x000036A2
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> action) : base(action)
			{
			}

			// Token: 0x06000202 RID: 514 RVA: 0x000054AC File Offset: 0x000036AC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11);
			}
		}

		// Token: 0x02000086 RID: 134
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>>
		{
			// Token: 0x06000203 RID: 515 RVA: 0x000054D8 File Offset: 0x000036D8
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> func) : base(func)
			{
			}

			// Token: 0x06000204 RID: 516 RVA: 0x000054E4 File Offset: 0x000036E4
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11);
			}
		}

		// Token: 0x02000087 RID: 135
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut>>
		{
			// Token: 0x06000205 RID: 517 RVA: 0x00005510 File Offset: 0x00003710
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut> action) : base(action)
			{
			}

			// Token: 0x06000206 RID: 518 RVA: 0x0000551C File Offset: 0x0000371C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, out @out);
			}
		}

		// Token: 0x02000088 RID: 136
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2>>
		{
			// Token: 0x06000207 RID: 519 RVA: 0x0000554A File Offset: 0x0000374A
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000208 RID: 520 RVA: 0x00005554 File Offset: 0x00003754
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, out out1, out out2);
			}
		}

		// Token: 0x02000089 RID: 137
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult>>
		{
			// Token: 0x06000209 RID: 521 RVA: 0x00005584 File Offset: 0x00003784
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x0600020A RID: 522 RVA: 0x00005590 File Offset: 0x00003790
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, out @out);
			}
		}

		// Token: 0x0200008A RID: 138
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult>>
		{
			// Token: 0x0600020B RID: 523 RVA: 0x000055BE File Offset: 0x000037BE
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x0600020C RID: 524 RVA: 0x000055C8 File Offset: 0x000037C8
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, out out1, out out2);
			}
		}

		// Token: 0x0200008B RID: 139
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef>>
		{
			// Token: 0x0600020D RID: 525 RVA: 0x000055F8 File Offset: 0x000037F8
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef> action) : base(action)
			{
			}

			// Token: 0x0600020E RID: 526 RVA: 0x00005604 File Offset: 0x00003804
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, ref @ref);
			}
		}

		// Token: 0x0200008C RID: 140
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2>>
		{
			// Token: 0x0600020F RID: 527 RVA: 0x00005632 File Offset: 0x00003832
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000210 RID: 528 RVA: 0x0000563C File Offset: 0x0000383C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200008D RID: 141
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult>>
		{
			// Token: 0x06000211 RID: 529 RVA: 0x0000566C File Offset: 0x0000386C
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x06000212 RID: 530 RVA: 0x00005678 File Offset: 0x00003878
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, ref @ref);
			}
		}

		// Token: 0x0200008E RID: 142
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult>>
		{
			// Token: 0x06000213 RID: 531 RVA: 0x000056A6 File Offset: 0x000038A6
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000214 RID: 532 RVA: 0x000056B0 File Offset: 0x000038B0
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, ref ref1, ref ref2);
			}
		}

		// Token: 0x0200008F RID: 143
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>>
		{
			// Token: 0x06000215 RID: 533 RVA: 0x000056E0 File Offset: 0x000038E0
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> action) : base(action)
			{
			}

			// Token: 0x06000216 RID: 534 RVA: 0x000056EC File Offset: 0x000038EC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12);
			}
		}

		// Token: 0x02000090 RID: 144
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>>
		{
			// Token: 0x06000217 RID: 535 RVA: 0x0000571A File Offset: 0x0000391A
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> func) : base(func)
			{
			}

			// Token: 0x06000218 RID: 536 RVA: 0x00005724 File Offset: 0x00003924
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12);
			}
		}

		// Token: 0x02000091 RID: 145
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut>>
		{
			// Token: 0x06000219 RID: 537 RVA: 0x00005752 File Offset: 0x00003952
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut> action) : base(action)
			{
			}

			// Token: 0x0600021A RID: 538 RVA: 0x0000575C File Offset: 0x0000395C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, out @out);
			}
		}

		// Token: 0x02000092 RID: 146
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2>>
		{
			// Token: 0x0600021B RID: 539 RVA: 0x0000578C File Offset: 0x0000398C
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x0600021C RID: 540 RVA: 0x00005798 File Offset: 0x00003998
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, out out1, out out2);
			}
		}

		// Token: 0x02000093 RID: 147
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult>>
		{
			// Token: 0x0600021D RID: 541 RVA: 0x000057CA File Offset: 0x000039CA
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x0600021E RID: 542 RVA: 0x000057D4 File Offset: 0x000039D4
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, out @out);
			}
		}

		// Token: 0x02000094 RID: 148
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult>>
		{
			// Token: 0x0600021F RID: 543 RVA: 0x00005804 File Offset: 0x00003A04
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000220 RID: 544 RVA: 0x00005810 File Offset: 0x00003A10
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, out out1, out out2);
			}
		}

		// Token: 0x02000095 RID: 149
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef>>
		{
			// Token: 0x06000221 RID: 545 RVA: 0x00005842 File Offset: 0x00003A42
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef> action) : base(action)
			{
			}

			// Token: 0x06000222 RID: 546 RVA: 0x0000584C File Offset: 0x00003A4C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, ref @ref);
			}
		}

		// Token: 0x02000096 RID: 150
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2>>
		{
			// Token: 0x06000223 RID: 547 RVA: 0x0000587C File Offset: 0x00003A7C
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000224 RID: 548 RVA: 0x00005888 File Offset: 0x00003A88
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000097 RID: 151
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult>>
		{
			// Token: 0x06000225 RID: 549 RVA: 0x000058BA File Offset: 0x00003ABA
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x06000226 RID: 550 RVA: 0x000058C4 File Offset: 0x00003AC4
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, ref @ref);
			}
		}

		// Token: 0x02000098 RID: 152
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult>>
		{
			// Token: 0x06000227 RID: 551 RVA: 0x000058F4 File Offset: 0x00003AF4
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000228 RID: 552 RVA: 0x00005900 File Offset: 0x00003B00
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, ref ref1, ref ref2);
			}
		}

		// Token: 0x02000099 RID: 153
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>>
		{
			// Token: 0x06000229 RID: 553 RVA: 0x00005932 File Offset: 0x00003B32
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> action) : base(action)
			{
			}

			// Token: 0x0600022A RID: 554 RVA: 0x0000593C File Offset: 0x00003B3C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13);
			}
		}

		// Token: 0x0200009A RID: 154
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>>
		{
			// Token: 0x0600022B RID: 555 RVA: 0x0000596C File Offset: 0x00003B6C
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> func) : base(func)
			{
			}

			// Token: 0x0600022C RID: 556 RVA: 0x00005978 File Offset: 0x00003B78
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13);
			}
		}

		// Token: 0x0200009B RID: 155
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut>>
		{
			// Token: 0x0600022D RID: 557 RVA: 0x000059A8 File Offset: 0x00003BA8
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut> action) : base(action)
			{
			}

			// Token: 0x0600022E RID: 558 RVA: 0x000059B4 File Offset: 0x00003BB4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, out @out);
			}
		}

		// Token: 0x0200009C RID: 156
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2>>
		{
			// Token: 0x0600022F RID: 559 RVA: 0x000059E6 File Offset: 0x00003BE6
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000230 RID: 560 RVA: 0x000059F0 File Offset: 0x00003BF0
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, out out1, out out2);
			}
		}

		// Token: 0x0200009D RID: 157
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult>>
		{
			// Token: 0x06000231 RID: 561 RVA: 0x00005A24 File Offset: 0x00003C24
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x06000232 RID: 562 RVA: 0x00005A30 File Offset: 0x00003C30
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, out @out);
			}
		}

		// Token: 0x0200009E RID: 158
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult>>
		{
			// Token: 0x06000233 RID: 563 RVA: 0x00005A62 File Offset: 0x00003C62
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000234 RID: 564 RVA: 0x00005A6C File Offset: 0x00003C6C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, out out1, out out2);
			}
		}

		// Token: 0x0200009F RID: 159
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef>>
		{
			// Token: 0x06000235 RID: 565 RVA: 0x00005AA0 File Offset: 0x00003CA0
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef> action) : base(action)
			{
			}

			// Token: 0x06000236 RID: 566 RVA: 0x00005AAC File Offset: 0x00003CAC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, ref @ref);
			}
		}

		// Token: 0x020000A0 RID: 160
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2>>
		{
			// Token: 0x06000237 RID: 567 RVA: 0x00005ADE File Offset: 0x00003CDE
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000238 RID: 568 RVA: 0x00005AE8 File Offset: 0x00003CE8
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000A1 RID: 161
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult>>
		{
			// Token: 0x06000239 RID: 569 RVA: 0x00005B1C File Offset: 0x00003D1C
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x0600023A RID: 570 RVA: 0x00005B28 File Offset: 0x00003D28
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, ref @ref);
			}
		}

		// Token: 0x020000A2 RID: 162
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult>>
		{
			// Token: 0x0600023B RID: 571 RVA: 0x00005B5A File Offset: 0x00003D5A
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x0600023C RID: 572 RVA: 0x00005B64 File Offset: 0x00003D64
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000A3 RID: 163
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>>
		{
			// Token: 0x0600023D RID: 573 RVA: 0x00005B98 File Offset: 0x00003D98
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> action) : base(action)
			{
			}

			// Token: 0x0600023E RID: 574 RVA: 0x00005BA4 File Offset: 0x00003DA4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14);
			}
		}

		// Token: 0x020000A4 RID: 164
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>>
		{
			// Token: 0x0600023F RID: 575 RVA: 0x00005BD6 File Offset: 0x00003DD6
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> func) : base(func)
			{
			}

			// Token: 0x06000240 RID: 576 RVA: 0x00005BE0 File Offset: 0x00003DE0
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14);
			}
		}

		// Token: 0x020000A5 RID: 165
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut>>
		{
			// Token: 0x06000241 RID: 577 RVA: 0x00005C12 File Offset: 0x00003E12
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut> action) : base(action)
			{
			}

			// Token: 0x06000242 RID: 578 RVA: 0x00005C1C File Offset: 0x00003E1C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, out @out);
			}
		}

		// Token: 0x020000A6 RID: 166
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2>>
		{
			// Token: 0x06000243 RID: 579 RVA: 0x00005C50 File Offset: 0x00003E50
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000244 RID: 580 RVA: 0x00005C5C File Offset: 0x00003E5C
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, out out1, out out2);
			}
		}

		// Token: 0x020000A7 RID: 167
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult>>
		{
			// Token: 0x06000245 RID: 581 RVA: 0x00005C92 File Offset: 0x00003E92
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x06000246 RID: 582 RVA: 0x00005C9C File Offset: 0x00003E9C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, out @out);
			}
		}

		// Token: 0x020000A8 RID: 168
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult>>
		{
			// Token: 0x06000247 RID: 583 RVA: 0x00005CD0 File Offset: 0x00003ED0
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000248 RID: 584 RVA: 0x00005CDC File Offset: 0x00003EDC
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, out out1, out out2);
			}
		}

		// Token: 0x020000A9 RID: 169
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef>>
		{
			// Token: 0x06000249 RID: 585 RVA: 0x00005D12 File Offset: 0x00003F12
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef> action) : base(action)
			{
			}

			// Token: 0x0600024A RID: 586 RVA: 0x00005D1C File Offset: 0x00003F1C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, ref @ref);
			}
		}

		// Token: 0x020000AA RID: 170
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2>>
		{
			// Token: 0x0600024B RID: 587 RVA: 0x00005D50 File Offset: 0x00003F50
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x0600024C RID: 588 RVA: 0x00005D5C File Offset: 0x00003F5C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000AB RID: 171
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult>>
		{
			// Token: 0x0600024D RID: 589 RVA: 0x00005D92 File Offset: 0x00003F92
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x0600024E RID: 590 RVA: 0x00005D9C File Offset: 0x00003F9C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, ref @ref);
			}
		}

		// Token: 0x020000AC RID: 172
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult>>
		{
			// Token: 0x0600024F RID: 591 RVA: 0x00005DD0 File Offset: 0x00003FD0
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000250 RID: 592 RVA: 0x00005DDC File Offset: 0x00003FDC
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000AD RID: 173
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>>
		{
			// Token: 0x06000251 RID: 593 RVA: 0x00005E12 File Offset: 0x00004012
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> action) : base(action)
			{
			}

			// Token: 0x06000252 RID: 594 RVA: 0x00005E1C File Offset: 0x0000401C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15);
			}
		}

		// Token: 0x020000AE RID: 174
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>>
		{
			// Token: 0x06000253 RID: 595 RVA: 0x00005E50 File Offset: 0x00004050
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> func) : base(func)
			{
			}

			// Token: 0x06000254 RID: 596 RVA: 0x00005E5C File Offset: 0x0000405C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15);
			}
		}

		// Token: 0x020000AF RID: 175
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut>>
		{
			// Token: 0x06000255 RID: 597 RVA: 0x00005E90 File Offset: 0x00004090
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut> action) : base(action)
			{
			}

			// Token: 0x06000256 RID: 598 RVA: 0x00005E9C File Offset: 0x0000409C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, out @out);
			}
		}

		// Token: 0x020000B0 RID: 176
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2>>
		{
			// Token: 0x06000257 RID: 599 RVA: 0x00005ED2 File Offset: 0x000040D2
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000258 RID: 600 RVA: 0x00005EDC File Offset: 0x000040DC
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, out out1, out out2);
			}
		}

		// Token: 0x020000B1 RID: 177
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult>>
		{
			// Token: 0x06000259 RID: 601 RVA: 0x00005F14 File Offset: 0x00004114
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x0600025A RID: 602 RVA: 0x00005F20 File Offset: 0x00004120
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, out @out);
			}
		}

		// Token: 0x020000B2 RID: 178
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult>>
		{
			// Token: 0x0600025B RID: 603 RVA: 0x00005F56 File Offset: 0x00004156
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x0600025C RID: 604 RVA: 0x00005F60 File Offset: 0x00004160
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, out out1, out out2);
			}
		}

		// Token: 0x020000B3 RID: 179
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef>>
		{
			// Token: 0x0600025D RID: 605 RVA: 0x00005F98 File Offset: 0x00004198
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef> action) : base(action)
			{
			}

			// Token: 0x0600025E RID: 606 RVA: 0x00005FA4 File Offset: 0x000041A4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, ref @ref);
			}
		}

		// Token: 0x020000B4 RID: 180
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2>>
		{
			// Token: 0x0600025F RID: 607 RVA: 0x00005FDA File Offset: 0x000041DA
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000260 RID: 608 RVA: 0x00005FE4 File Offset: 0x000041E4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000B5 RID: 181
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult>>
		{
			// Token: 0x06000261 RID: 609 RVA: 0x0000601C File Offset: 0x0000421C
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x06000262 RID: 610 RVA: 0x00006028 File Offset: 0x00004228
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, ref @ref);
			}
		}

		// Token: 0x020000B6 RID: 182
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult>>
		{
			// Token: 0x06000263 RID: 611 RVA: 0x0000605E File Offset: 0x0000425E
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000264 RID: 612 RVA: 0x00006068 File Offset: 0x00004268
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000B7 RID: 183
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>>
		{
			// Token: 0x06000265 RID: 613 RVA: 0x000060A0 File Offset: 0x000042A0
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> action) : base(action)
			{
			}

			// Token: 0x06000266 RID: 614 RVA: 0x000060AC File Offset: 0x000042AC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16);
			}
		}

		// Token: 0x020000B8 RID: 184
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>>
		{
			// Token: 0x06000267 RID: 615 RVA: 0x000060E2 File Offset: 0x000042E2
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> func) : base(func)
			{
			}

			// Token: 0x06000268 RID: 616 RVA: 0x000060EC File Offset: 0x000042EC
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16);
			}
		}

		// Token: 0x020000B9 RID: 185
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut>>
		{
			// Token: 0x06000269 RID: 617 RVA: 0x00006122 File Offset: 0x00004322
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut> action) : base(action)
			{
			}

			// Token: 0x0600026A RID: 618 RVA: 0x0000612C File Offset: 0x0000432C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, out @out);
			}
		}

		// Token: 0x020000BA RID: 186
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2>>
		{
			// Token: 0x0600026B RID: 619 RVA: 0x00006164 File Offset: 0x00004364
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x0600026C RID: 620 RVA: 0x00006170 File Offset: 0x00004370
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, out out1, out out2);
			}
		}

		// Token: 0x020000BB RID: 187
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult>>
		{
			// Token: 0x0600026D RID: 621 RVA: 0x000061AA File Offset: 0x000043AA
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x0600026E RID: 622 RVA: 0x000061B4 File Offset: 0x000043B4
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, out @out);
			}
		}

		// Token: 0x020000BC RID: 188
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult>>
		{
			// Token: 0x0600026F RID: 623 RVA: 0x000061EC File Offset: 0x000043EC
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000270 RID: 624 RVA: 0x000061F8 File Offset: 0x000043F8
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, out out1, out out2);
			}
		}

		// Token: 0x020000BD RID: 189
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef>>
		{
			// Token: 0x06000271 RID: 625 RVA: 0x00006232 File Offset: 0x00004432
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef> action) : base(action)
			{
			}

			// Token: 0x06000272 RID: 626 RVA: 0x0000623C File Offset: 0x0000443C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, ref @ref);
			}
		}

		// Token: 0x020000BE RID: 190
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2>>
		{
			// Token: 0x06000273 RID: 627 RVA: 0x00006274 File Offset: 0x00004474
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000274 RID: 628 RVA: 0x00006280 File Offset: 0x00004480
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000BF RID: 191
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult>>
		{
			// Token: 0x06000275 RID: 629 RVA: 0x000062BA File Offset: 0x000044BA
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x06000276 RID: 630 RVA: 0x000062C4 File Offset: 0x000044C4
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, ref @ref);
			}
		}

		// Token: 0x020000C0 RID: 192
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult>>
		{
			// Token: 0x06000277 RID: 631 RVA: 0x000062FC File Offset: 0x000044FC
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000278 RID: 632 RVA: 0x00006308 File Offset: 0x00004508
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000C1 RID: 193
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>>
		{
			// Token: 0x06000279 RID: 633 RVA: 0x00006342 File Offset: 0x00004542
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17> action) : base(action)
			{
			}

			// Token: 0x0600027A RID: 634 RVA: 0x0000634C File Offset: 0x0000454C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17);
			}
		}

		// Token: 0x020000C2 RID: 194
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult>>
		{
			// Token: 0x0600027B RID: 635 RVA: 0x00006384 File Offset: 0x00004584
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TResult> func) : base(func)
			{
			}

			// Token: 0x0600027C RID: 636 RVA: 0x00006390 File Offset: 0x00004590
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17);
			}
		}

		// Token: 0x020000C3 RID: 195
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut>>
		{
			// Token: 0x0600027D RID: 637 RVA: 0x000063C8 File Offset: 0x000045C8
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut> action) : base(action)
			{
			}

			// Token: 0x0600027E RID: 638 RVA: 0x000063D4 File Offset: 0x000045D4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, out @out);
			}
		}

		// Token: 0x020000C4 RID: 196
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2>>
		{
			// Token: 0x0600027F RID: 639 RVA: 0x0000640E File Offset: 0x0000460E
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000280 RID: 640 RVA: 0x00006418 File Offset: 0x00004618
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, out out1, out out2);
			}
		}

		// Token: 0x020000C5 RID: 197
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult>>
		{
			// Token: 0x06000281 RID: 641 RVA: 0x00006454 File Offset: 0x00004654
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x06000282 RID: 642 RVA: 0x00006460 File Offset: 0x00004660
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, out @out);
			}
		}

		// Token: 0x020000C6 RID: 198
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult>>
		{
			// Token: 0x06000283 RID: 643 RVA: 0x0000649A File Offset: 0x0000469A
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000284 RID: 644 RVA: 0x000064A4 File Offset: 0x000046A4
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, out out1, out out2);
			}
		}

		// Token: 0x020000C7 RID: 199
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef>>
		{
			// Token: 0x06000285 RID: 645 RVA: 0x000064E0 File Offset: 0x000046E0
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef> action) : base(action)
			{
			}

			// Token: 0x06000286 RID: 646 RVA: 0x000064EC File Offset: 0x000046EC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, ref @ref);
			}
		}

		// Token: 0x020000C8 RID: 200
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2>>
		{
			// Token: 0x06000287 RID: 647 RVA: 0x00006526 File Offset: 0x00004726
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x06000288 RID: 648 RVA: 0x00006530 File Offset: 0x00004730
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000C9 RID: 201
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult>>
		{
			// Token: 0x06000289 RID: 649 RVA: 0x0000656C File Offset: 0x0000476C
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x0600028A RID: 650 RVA: 0x00006578 File Offset: 0x00004778
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, ref @ref);
			}
		}

		// Token: 0x020000CA RID: 202
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult>>
		{
			// Token: 0x0600028B RID: 651 RVA: 0x000065B2 File Offset: 0x000047B2
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x0600028C RID: 652 RVA: 0x000065BC File Offset: 0x000047BC
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000CB RID: 203
		[CompilerGenerated]
		private sealed class UncurrifyActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18> : Uncurrifier<FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>>
		{
			// Token: 0x0600028D RID: 653 RVA: 0x000065F8 File Offset: 0x000047F8
			[DebuggerNonUserCode]
			internal UncurrifyActionClosure(FakesDelegates.Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18> action) : base(action)
			{
			}

			// Token: 0x0600028E RID: 654 RVA: 0x00006604 File Offset: 0x00004804
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18);
			}
		}

		// Token: 0x020000CC RID: 204
		[CompilerGenerated]
		private sealed class UncurrifyFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult> : Uncurrifier<FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult>>
		{
			// Token: 0x0600028F RID: 655 RVA: 0x0000663E File Offset: 0x0000483E
			[DebuggerNonUserCode]
			internal UncurrifyFuncClosure(FakesDelegates.Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TResult> func) : base(func)
			{
			}

			// Token: 0x06000290 RID: 656 RVA: 0x00006648 File Offset: 0x00004848
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18);
			}
		}

		// Token: 0x020000CD RID: 205
		[CompilerGenerated]
		private sealed class UncurrifyOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut> : Uncurrifier<FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut>>
		{
			// Token: 0x06000291 RID: 657 RVA: 0x00006682 File Offset: 0x00004882
			[DebuggerNonUserCode]
			internal UncurrifyOutActionClosure(FakesDelegates.OutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut> action) : base(action)
			{
			}

			// Token: 0x06000292 RID: 658 RVA: 0x0000668C File Offset: 0x0000488C
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, out TOut @out)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, out @out);
			}
		}

		// Token: 0x020000CE RID: 206
		[CompilerGenerated]
		private sealed class UncurrifyOutOutActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2>>
		{
			// Token: 0x06000293 RID: 659 RVA: 0x000066C8 File Offset: 0x000048C8
			[DebuggerNonUserCode]
			internal UncurrifyOutOutActionClosure(FakesDelegates.OutOutAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x06000294 RID: 660 RVA: 0x000066D4 File Offset: 0x000048D4
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, out out1, out out2);
			}
		}

		// Token: 0x020000CF RID: 207
		[CompilerGenerated]
		private sealed class UncurrifyOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult>>
		{
			// Token: 0x06000295 RID: 661 RVA: 0x00006712 File Offset: 0x00004912
			[DebuggerNonUserCode]
			internal UncurrifyOutFuncClosure(FakesDelegates.OutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x06000296 RID: 662 RVA: 0x0000671C File Offset: 0x0000491C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, out TOut @out)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, out @out);
			}
		}

		// Token: 0x020000D0 RID: 208
		[CompilerGenerated]
		private sealed class UncurrifyOutOutFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult>>
		{
			// Token: 0x06000297 RID: 663 RVA: 0x00006758 File Offset: 0x00004958
			[DebuggerNonUserCode]
			internal UncurrifyOutOutFuncClosure(FakesDelegates.OutOutFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x06000298 RID: 664 RVA: 0x00006764 File Offset: 0x00004964
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, out out1, out out2);
			}
		}

		// Token: 0x020000D1 RID: 209
		[CompilerGenerated]
		private sealed class UncurrifyRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef> : Uncurrifier<FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef>>
		{
			// Token: 0x06000299 RID: 665 RVA: 0x000067A2 File Offset: 0x000049A2
			[DebuggerNonUserCode]
			internal UncurrifyRefActionClosure(FakesDelegates.RefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef> action) : base(action)
			{
			}

			// Token: 0x0600029A RID: 666 RVA: 0x000067AC File Offset: 0x000049AC
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, ref TRef @ref)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, ref @ref);
			}
		}

		// Token: 0x020000D2 RID: 210
		[CompilerGenerated]
		private sealed class UncurrifyRefRefActionClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2>>
		{
			// Token: 0x0600029B RID: 667 RVA: 0x000067E8 File Offset: 0x000049E8
			[DebuggerNonUserCode]
			internal UncurrifyRefRefActionClosure(FakesDelegates.RefRefAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x0600029C RID: 668 RVA: 0x000067F4 File Offset: 0x000049F4
			[DebuggerNonUserCode]
			public void Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000D3 RID: 211
		[CompilerGenerated]
		private sealed class UncurrifyRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult>>
		{
			// Token: 0x0600029D RID: 669 RVA: 0x00006832 File Offset: 0x00004A32
			[DebuggerNonUserCode]
			internal UncurrifyRefFuncClosure(FakesDelegates.RefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x0600029E RID: 670 RVA: 0x0000683C File Offset: 0x00004A3C
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, ref TRef @ref)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, ref @ref);
			}
		}

		// Token: 0x020000D4 RID: 212
		[CompilerGenerated]
		private sealed class UncurrifyRefRefFuncClosure<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult>>
		{
			// Token: 0x0600029F RID: 671 RVA: 0x00006878 File Offset: 0x00004A78
			[DebuggerNonUserCode]
			internal UncurrifyRefRefFuncClosure(FakesDelegates.RefRefFunc<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x060002A0 RID: 672 RVA: 0x00006884 File Offset: 0x00004A84
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, ref ref1, ref ref2);
			}
		}

		// Token: 0x020000D5 RID: 213
		[__Instrument]
		[CompilerGenerated]
		private sealed class UnCurryActionClosure<T0> : Uncurrifier<FakesDelegates.Action>
		{
			// Token: 0x060002A1 RID: 673 RVA: 0x000068C2 File Offset: 0x00004AC2
			[DebuggerNonUserCode]
			internal UnCurryActionClosure(FakesDelegates.Action action) : base(action)
			{
			}

			// Token: 0x060002A2 RID: 674 RVA: 0x000068CB File Offset: 0x00004ACB
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0)
			{
				this.InnerDelegate();
			}
		}

		// Token: 0x020000D6 RID: 214
		[__Instrument]
		[CompilerGenerated]
		private sealed class UnCurryFuncClosure<T0, TResult> : Uncurrifier<FakesDelegates.Func<TResult>>
		{
			// Token: 0x060002A3 RID: 675 RVA: 0x000068D8 File Offset: 0x00004AD8
			[DebuggerNonUserCode]
			internal UnCurryFuncClosure(FakesDelegates.Func<TResult> func) : base(func)
			{
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x000068E1 File Offset: 0x00004AE1
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public TResult Get(T0 t0)
			{
				return this.InnerDelegate();
			}
		}

		// Token: 0x020000D7 RID: 215
		[__Instrument]
		[CompilerGenerated]
		private sealed class UnCurryOutActionClosure<T0, TOut> : Uncurrifier<FakesDelegates.OutAction<TOut>>
		{
			// Token: 0x060002A5 RID: 677 RVA: 0x000068EE File Offset: 0x00004AEE
			[DebuggerNonUserCode]
			internal UnCurryOutActionClosure(FakesDelegates.OutAction<TOut> action) : base(action)
			{
			}

			// Token: 0x060002A6 RID: 678 RVA: 0x000068F7 File Offset: 0x00004AF7
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, out TOut @out)
			{
				this.InnerDelegate(out @out);
			}
		}

		// Token: 0x020000D8 RID: 216
		[__Instrument]
		[CompilerGenerated]
		private sealed class UnCurryOutOutActionClosure<T0, TOut1, TOut2> : Uncurrifier<FakesDelegates.OutOutAction<TOut1, TOut2>>
		{
			// Token: 0x060002A7 RID: 679 RVA: 0x00006905 File Offset: 0x00004B05
			[DebuggerNonUserCode]
			internal UnCurryOutOutActionClosure(FakesDelegates.OutOutAction<TOut1, TOut2> action) : base(action)
			{
			}

			// Token: 0x060002A8 RID: 680 RVA: 0x0000690E File Offset: 0x00004B0E
			[DebuggerNonUserCode]
			public void Get(T0 t0, out TOut1 out1, out TOut2 out2)
			{
				this.InnerDelegate(out out1, out out2);
			}
		}

		// Token: 0x020000D9 RID: 217
		[CompilerGenerated]
		[__Instrument]
		private sealed class UnCurryOutFuncClosure<T0, TOut, TResult> : Uncurrifier<FakesDelegates.OutFunc<TOut, TResult>>
		{
			// Token: 0x060002A9 RID: 681 RVA: 0x0000691D File Offset: 0x00004B1D
			[DebuggerNonUserCode]
			internal UnCurryOutFuncClosure(FakesDelegates.OutFunc<TOut, TResult> func) : base(func)
			{
			}

			// Token: 0x060002AA RID: 682 RVA: 0x00006926 File Offset: 0x00004B26
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public TResult Get(T0 t0, out TOut @out)
			{
				return this.InnerDelegate(out @out);
			}
		}

		// Token: 0x020000DA RID: 218
		[CompilerGenerated]
		[__Instrument]
		private sealed class UnCurryOutOutFuncClosure<T0, TOut1, TOut2, TResult> : Uncurrifier<FakesDelegates.OutOutFunc<TOut1, TOut2, TResult>>
		{
			// Token: 0x060002AB RID: 683 RVA: 0x00006934 File Offset: 0x00004B34
			[DebuggerNonUserCode]
			internal UnCurryOutOutFuncClosure(FakesDelegates.OutOutFunc<TOut1, TOut2, TResult> func) : base(func)
			{
			}

			// Token: 0x060002AC RID: 684 RVA: 0x0000693D File Offset: 0x00004B3D
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public TResult Get(T0 t0, out TOut1 out1, out TOut2 out2)
			{
				return this.InnerDelegate(out out1, out out2);
			}
		}

		// Token: 0x020000DB RID: 219
		[CompilerGenerated]
		[__Instrument]
		private sealed class UnCurryRefActionClosure<T0, TRef> : Uncurrifier<FakesDelegates.RefAction<TRef>>
		{
			// Token: 0x060002AD RID: 685 RVA: 0x0000694C File Offset: 0x00004B4C
			[DebuggerNonUserCode]
			internal UnCurryRefActionClosure(FakesDelegates.RefAction<TRef> action) : base(action)
			{
			}

			// Token: 0x060002AE RID: 686 RVA: 0x00006955 File Offset: 0x00004B55
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public void Get(T0 t0, ref TRef @ref)
			{
				this.InnerDelegate(ref @ref);
			}
		}

		// Token: 0x020000DC RID: 220
		[CompilerGenerated]
		[__Instrument]
		private sealed class UnCurryRefRefActionClosure<T0, TRef1, TRef2> : Uncurrifier<FakesDelegates.RefRefAction<TRef1, TRef2>>
		{
			// Token: 0x060002AF RID: 687 RVA: 0x00006963 File Offset: 0x00004B63
			[DebuggerNonUserCode]
			internal UnCurryRefRefActionClosure(FakesDelegates.RefRefAction<TRef1, TRef2> action) : base(action)
			{
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x0000696C File Offset: 0x00004B6C
			[DebuggerHidden]
			[DebuggerNonUserCode]
			public void Get(T0 t0, ref TRef1 ref1, ref TRef2 ref2)
			{
				this.InnerDelegate(ref ref1, ref ref2);
			}
		}

		// Token: 0x020000DD RID: 221
		[CompilerGenerated]
		[__Instrument]
		private sealed class UnCurryRefFuncClosure<T0, TRef, TResult> : Uncurrifier<FakesDelegates.RefFunc<TRef, TResult>>
		{
			// Token: 0x060002B1 RID: 689 RVA: 0x0000697B File Offset: 0x00004B7B
			[DebuggerNonUserCode]
			public UnCurryRefFuncClosure(FakesDelegates.RefFunc<TRef, TResult> func) : base(func)
			{
			}

			// Token: 0x060002B2 RID: 690 RVA: 0x00006984 File Offset: 0x00004B84
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public TResult Get(T0 t0, ref TRef @ref)
			{
				return this.InnerDelegate(ref @ref);
			}
		}

		// Token: 0x020000DE RID: 222
		[__Instrument]
		[CompilerGenerated]
		private sealed class UnCurryRefRefFuncClosure<T0, TRef1, TRef2, TResult> : Uncurrifier<FakesDelegates.RefRefFunc<TRef1, TRef2, TResult>>
		{
			// Token: 0x060002B3 RID: 691 RVA: 0x00006992 File Offset: 0x00004B92
			[DebuggerNonUserCode]
			public UnCurryRefRefFuncClosure(FakesDelegates.RefRefFunc<TRef1, TRef2, TResult> func) : base(func)
			{
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x0000699B File Offset: 0x00004B9B
			[DebuggerNonUserCode]
			[DebuggerHidden]
			public TResult Get(T0 t0, ref TRef1 ref1, ref TRef2 ref2)
			{
				return this.InnerDelegate(ref ref1, ref ref2);
			}
		}
	}
}
