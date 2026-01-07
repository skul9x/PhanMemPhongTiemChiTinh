using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Leadtools.Codecs.Fax;
using Leadtools.Internal;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x0002D93C File Offset: 0x0002CD3C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0002D958 File Offset: 0x0002CD58
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0002D970 File Offset: 0x0002CD70
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0002D988 File Offset: 0x0002CD88
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0002D9A4 File Offset: 0x0002CDA4
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsSafeForManagedCode()
	{
		if (((<Module>.__native_dllmain_reason != 4294967295U) ? 1 : 0) == 0)
		{
			return 1;
		}
		if (((<Module>.__native_vcclrit_reason != 4294967295U) ? 1 : 0) != 0)
		{
			return 1;
		}
		int num;
		if (((<Module>.__native_dllmain_reason == 1U) ? 1 : 0) == 0 && ((<Module>.__native_dllmain_reason == 0U) ? 1 : 0) == 0)
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x0002DA0C File Offset: 0x0002CE0C
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0002DA2C File Offset: 0x0002CE2C
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasPerProcess()
	{
		if (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.?A0x1386e2db.__xc_mp_a);
			if (ref <Module>.?A0x1386e2db.__xc_mp_a < ref <Module>.?A0x1386e2db.__xc_mp_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.?A0x1386e2db.__xc_mp_z))
					{
						goto IL_35;
					}
				}
				<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_35:
			<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0002DA80 File Offset: 0x0002CE80
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasNative()
	{
		if (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.__xi_a);
			if (ref <Module>.__xi_a < ref <Module>.__xi_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.__xi_z))
					{
						goto IL_35;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_35:
			void** ptr2 = (void**)(&<Module>.__xc_a);
			if (ref <Module>.__xc_a < ref <Module>.__xc_z)
			{
				while (*(long*)ptr2 == 0L)
				{
					ptr2 += 8L / (long)sizeof(void*);
					if (ptr2 >= (void**)(&<Module>.__xc_z))
					{
						goto IL_62;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_62:
			<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0002DB00 File Offset: 0x0002CF00
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsInitialization()
	{
		int num;
		if ((<Module>.<CrtImplementationDetails>.DefaultDomain.HasPerProcess() != null && !<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA) || (<Module>.<CrtImplementationDetails>.DefaultDomain.HasNative() != null && !<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA && <Module>.__native_startup_state == (__enative_startup_state)0))
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0002DB3C File Offset: 0x0002CF3C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0002DB50 File Offset: 0x0002CF50
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0002EE0C File Offset: 0x0002E20C
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0002EE20 File Offset: 0x0002E220
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0002EE34 File Offset: 0x0002E234
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x0002EE48 File Offset: 0x0002E248
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0002EE5C File Offset: 0x0002E25C
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0002EE70 File Offset: 0x0002E270
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0002EE84 File Offset: 0x0002E284
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0002DD3C File Offset: 0x0002D13C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xi_vt_a), (method*)(&<Module>.?A0x1386e2db.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0002DD70 File Offset: 0x0002D170
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0002DD90 File Offset: 0x0002D190
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeNative(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during native initialization.\n");
		<Module>.__security_init_cookie();
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
		if (<Module>.<CrtImplementationDetails>.NativeDll.IsSafeForManagedCode() == null)
		{
			<Module>._amsg_exit(33);
		}
		if (<Module>.__native_startup_state == (__enative_startup_state)1)
		{
			<Module>._amsg_exit(33);
		}
		else if (<Module>.__native_startup_state == (__enative_startup_state)0)
		{
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
			<Module>.__native_startup_state = (__enative_startup_state)1;
			if (<Module>._initterm_e((method*)(&<Module>.__xi_a), (method*)(&<Module>.__xi_z)) != 0)
			{
				<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0));
			}
			<Module>._initterm((method*)(&<Module>.__xc_a), (method*)(&<Module>.__xc_z));
			<Module>.__native_startup_state = (__enative_startup_state)2;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		}
	}

	// Token: 0x06000016 RID: 22 RVA: 0x0002DE2C File Offset: 0x0002D22C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerProcess(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during process initialization.\n");
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_m();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_mp_a), (method*)(&<Module>.?A0x1386e2db.__xc_mp_z));
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0002DE6C File Offset: 0x0002D26C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_ma_a), (method*)(&<Module>.?A0x1386e2db.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0002DEA8 File Offset: 0x0002D2A8
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0002DED4 File Offset: 0x0002D2D4
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport._Initialize(LanguageSupport* A_0)
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = AppDomain.CurrentDomain.IsDefaultAppDomain();
		<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA = (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA || <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA);
		<Module>.<CrtImplementationDetails>.DoDllLanguageSupportValidation();
		void* ptr = <Module>._getFiberPtrId();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			while (num2 == 0)
			{
				try
				{
				}
				finally
				{
					void* ptr2 = Interlocked.CompareExchange(ref <Module>.__native_startup_lock, ptr, 0L);
					if (ptr2 == null)
					{
						num2 = 1;
					}
					else if (ptr2 == ptr)
					{
						num = 1;
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					<Module>.Sleep(1000);
				}
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeVtables(A_0);
			if (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeNative(A_0);
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerProcess(A_0);
			}
			else
			{
				num3 = ((<Module>.<CrtImplementationDetails>.DefaultDomain.NeedsInitialization() != 0) ? 1 : num3);
			}
		}
		finally
		{
			if (num == 0)
			{
				Interlocked.Exchange(ref <Module>.__native_startup_lock, 0L);
			}
		}
		if (num3 != 0)
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(A_0);
		}
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(A_0);
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 1;
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(A_0);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0002DB6C File Offset: 0x0002CF6C
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0002DB80 File Offset: 0x0002CF80
	internal unsafe static int <CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(void* cookie)
	{
		<Module>._exit_callback();
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		if (<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			<Module>._cexit();
			<Module>.__native_startup_state = (__enative_startup_state)0;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		}
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		return 0;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0002DBBC File Offset: 0x0002CFBC
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain()
	{
		if (<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			if (AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(null);
			}
			else
			{
				<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
			}
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0002DBF4 File Offset: 0x0002CFF4
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[PrePrepareMethod]
	internal static void <CrtImplementationDetails>.LanguageSupport.DomainUnload(object source, EventArgs arguments)
	{
		if (<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA != 0 && Interlocked.Exchange(ref <Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA, 1) == 0)
		{
			byte b = (Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0;
			<Module>._app_exit_callback();
			if (b != 0)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x0002DC30 File Offset: 0x0002D030
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Cleanup(LanguageSupport* A_0, Exception innerException)
	{
		try
		{
			bool flag = ((Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0) != 0;
			<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain();
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
		catch (Exception ex)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, ex);
		}
		catch (object obj)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, null);
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0002DFDC File Offset: 0x0002D3DC
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Initialize(LanguageSupport* A_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load.\n");
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Interlocked.Increment(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA);
				flag = true;
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport._Initialize(A_0);
		}
		catch (Exception ex)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, ex);
			}
			<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0), ex);
		}
		catch (object obj)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, null);
			}
			<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0), null);
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0002E0CC File Offset: 0x0002D4CC
	[DebuggerStepThrough]
	static unsafe <Module>()
	{
		LanguageSupport languageSupport;
		<Module>.<CrtImplementationDetails>.LanguageSupport.{ctor}(ref languageSupport);
		try
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.Initialize(ref languageSupport);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(<CrtImplementationDetails>.LanguageSupport.{dtor}), (void*)(&languageSupport));
			throw;
		}
		<Module>.<CrtImplementationDetails>.LanguageSupport.{dtor}(ref languageSupport);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0002E098 File Offset: 0x0002D498
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0002E0B4 File Offset: 0x0002D4B4
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0002DCA4 File Offset: 0x0002D0A4
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0002DCC8 File Offset: 0x0002D0C8
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0002DCF0 File Offset: 0x0002D0F0
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0002DD18 File Offset: 0x0002D118
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0002E190 File Offset: 0x0002D590
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void __ehvec_dtor(void* ptr, ulong size, int count, method pDtor)
	{
		int num = 0;
		ptr = (void*)((byte*)((long)count * (long)size) + ptr);
		try
		{
			for (;;)
			{
				count += -1;
				if (count < 0)
				{
					break;
				}
				ptr = (void*)((byte*)ptr - size);
				calli(System.Void(System.Void*), ptr, pDtor);
			}
			num = 1;
		}
		finally
		{
			if (num == 0)
			{
				<Module>.__ArrayUnwind(ptr, size, count, pDtor);
			}
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x0002E11C File Offset: 0x0002D51C
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static int ArrayUnwindFilter(_EXCEPTION_POINTERS* pExPtrs)
	{
		if (*(*(long*)pExPtrs) != -529697949)
		{
			return 0;
		}
		<Module>.terminate();
		return 0;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0002E13C File Offset: 0x0002D53C
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void __ArrayUnwind(void* ptr, ulong size, int count, method pDtor)
	{
		try
		{
			for (;;)
			{
				count += -1;
				if (count < 0)
				{
					break;
				}
				ptr = (void*)((byte*)ptr - size);
				calli(System.Void(System.Void*), ptr, pDtor);
			}
		}
		catch when (endfilter(<Module>.?A0xb1e1c3ea.ArrayUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x0002E1EC File Offset: 0x0002D5EC
	[DebuggerStepThrough]
	internal static ValueType <CrtImplementationDetails>.AtExitLock._handle()
	{
		if (<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA != null)
		{
			IntPtr value = new IntPtr(<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA);
			return GCHandle.FromIntPtr(value);
		}
		return null;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x0002E6C8 File Offset: 0x0002DAC8
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x0002E21C File Offset: 0x0002D61C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Set(object value)
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType == null)
		{
			valueType = GCHandle.Alloc(value);
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = GCHandle.ToIntPtr((GCHandle)valueType).ToPointer();
		}
		else
		{
			((GCHandle)valueType).Target = value;
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0002E26C File Offset: 0x0002D66C
	[DebuggerStepThrough]
	internal static object <CrtImplementationDetails>.AtExitLock._lock_Get()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			return ((GCHandle)valueType).Target;
		}
		return null;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x0002E290 File Offset: 0x0002D690
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Destruct()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			((GCHandle)valueType).Free();
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0002E2B8 File Offset: 0x0002D6B8
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0002E6E4 File Offset: 0x0002DAE4
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.AddRef()
	{
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() == null)
		{
			object value = new object();
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
			<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA = 0;
		}
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA++;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0002E34C File Offset: 0x0002D74C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x0002E2D4 File Offset: 0x0002D6D4
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000033 RID: 51 RVA: 0x0002E2EC File Offset: 0x0002D6EC
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0002E304 File Offset: 0x0002D704
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __global_lock()
	{
		bool result = false;
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() != null)
		{
			Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
			result = true;
		}
		return result;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0002E328 File Offset: 0x0002D728
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __global_unlock()
	{
		bool result = false;
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() != null)
		{
			Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
			result = true;
		}
		return result;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x0002E71C File Offset: 0x0002DB1C
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000037 RID: 55 RVA: 0x0002E34C File Offset: 0x0002D74C
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0002E374 File Offset: 0x0002D774
	internal unsafe static int _atexit_helper(method func, ulong* __pexit_list_size, method** __ponexitend_e, method** __ponexitbegin_e)
	{
		method system.Void_u0020() = 0L;
		if (func == null)
		{
			return -1;
		}
		if (<Module>.?A0x27fb6efc.__global_lock() == 1)
		{
			try
			{
				method* ptr = <Module>._decode_pointer(*(long*)__ponexitbegin_e);
				method* ptr2 = <Module>._decode_pointer(*(long*)__ponexitend_e);
				method* ptr3 = ptr2 - ptr;
				if (*__pexit_list_size - 1UL < ptr3 >> 3)
				{
					try
					{
						ulong num = *__pexit_list_size * 8UL;
						ulong num2 = (num < 4096UL) ? num : 4096UL;
						IntPtr cb = new IntPtr((int)(num + num2));
						IntPtr pv = new IntPtr((void*)ptr);
						IntPtr intPtr = Marshal.ReAllocHGlobal(pv, cb);
						ptr2 = (method*)((byte*)intPtr.ToPointer() + ptr3);
						ptr = (method*)intPtr.ToPointer();
						ulong num3 = *__pexit_list_size;
						ulong num4 = (512UL < num3) ? 512UL : num3;
						*__pexit_list_size = num3 + num4;
					}
					catch (OutOfMemoryException)
					{
						IntPtr cb2 = new IntPtr((int)(*__pexit_list_size * 8UL + 12UL));
						IntPtr pv2 = new IntPtr((void*)ptr);
						IntPtr intPtr2 = Marshal.ReAllocHGlobal(pv2, cb2);
						ptr2 = (intPtr2.ToPointer() - ptr) / (IntPtr)sizeof(method) + ptr2;
						ptr = (method*)intPtr2.ToPointer();
						*__pexit_list_size += 4UL;
					}
				}
				*(long*)ptr2 = func;
				ptr2 += 8L / (long)sizeof(method);
				system.Void_u0020() = func;
				*(long*)__ponexitbegin_e = <Module>._encode_pointer((void*)ptr);
				*(long*)__ponexitend_e = <Module>._encode_pointer((void*)ptr2);
			}
			catch (OutOfMemoryException)
			{
			}
			finally
			{
				<Module>.?A0x27fb6efc.__global_unlock();
			}
			if (system.Void_u0020() != null)
			{
				return 0;
			}
		}
		return -1;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0002E4EC File Offset: 0x0002D8EC
	internal unsafe static void _exit_callback()
	{
		if (<Module>.?A0x27fb6efc.__exit_list_size != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitbegin_m);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitend_m);
			if (ptr != -1L && ptr != null && ptr2 != null)
			{
				method* ptr3 = ptr;
				method* ptr4 = ptr2;
				for (;;)
				{
					ptr2 -= 8L / (long)sizeof(method);
					if (ptr2 < ptr)
					{
						break;
					}
					if (*(long*)ptr2 != <Module>._encoded_null())
					{
						void* ptr5 = <Module>._decode_pointer(*(long*)ptr2);
						*(long*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), ptr5);
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitbegin_m);
						method* ptr7 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitend_m);
						if (ptr3 != ptr6 || ptr4 != ptr7)
						{
							ptr3 = ptr6;
							ptr = ptr6;
							ptr4 = ptr7;
							ptr2 = ptr7;
						}
					}
				}
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
			}
			<Module>.?A0x27fb6efc.__dealloc_global_lock();
		}
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0002E734 File Offset: 0x0002DB34
	[DebuggerStepThrough]
	internal static int _initatexit_m()
	{
		int result = 0;
		if (<Module>.?A0x27fb6efc.__alloc_global_lock() == 1)
		{
			<Module>.?A0x27fb6efc.__onexitbegin_m = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.?A0x27fb6efc.__onexitend_m = <Module>.?A0x27fb6efc.__onexitbegin_m;
			<Module>.?A0x27fb6efc.__exit_list_size = 32UL;
			result = 1;
		}
		return result;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x0002E77C File Offset: 0x0002DB7C
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x0002E598 File Offset: 0x0002D998
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0x27fb6efc.__exit_list_size, &<Module>.?A0x27fb6efc.__onexitend_m, &<Module>.?A0x27fb6efc.__onexitbegin_m);
	}

	// Token: 0x0600003D RID: 61 RVA: 0x0002E798 File Offset: 0x0002DB98
	[DebuggerStepThrough]
	internal static int _initatexit_app_domain()
	{
		if (<Module>.?A0x27fb6efc.__alloc_global_lock() == 1)
		{
			<Module>.__onexitbegin_app_domain = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.__onexitend_app_domain = <Module>.__onexitbegin_app_domain;
			<Module>.__exit_list_size_app_domain = 32UL;
		}
		return 1;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0002E5C0 File Offset: 0x0002D9C0
	internal unsafe static void _app_exit_callback()
	{
		if (<Module>.__exit_list_size_app_domain != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.__onexitbegin_app_domain);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.__onexitend_app_domain);
			try
			{
				if (ptr != -1L && ptr != null && ptr2 != null)
				{
					method* ptr3 = ptr;
					method* ptr4 = ptr2;
					for (;;)
					{
						do
						{
							ptr2 -= 8L / (long)sizeof(method);
						}
						while (ptr2 >= ptr && *(long*)ptr2 == <Module>._encoded_null());
						if (ptr2 < ptr)
						{
							break;
						}
						method system.Void_u0020() = <Module>._decode_pointer(*(long*)ptr2);
						*(long*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), system.Void_u0020());
						method* ptr5 = <Module>._decode_pointer((void*)<Module>.__onexitbegin_app_domain);
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.__onexitend_app_domain);
						if (ptr3 != ptr5 || ptr4 != ptr6)
						{
							ptr3 = ptr5;
							ptr = ptr5;
							ptr4 = ptr6;
							ptr2 = ptr6;
						}
					}
				}
			}
			finally
			{
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
				<Module>.?A0x27fb6efc.__dealloc_global_lock();
			}
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x0002E7DC File Offset: 0x0002DBDC
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x0002E6A0 File Offset: 0x0002DAA0
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x0002E7F8 File Offset: 0x0002DBF8
	[DebuggerStepThrough]
	internal unsafe static int _initterm_e(method* pfbegin, method* pfend)
	{
		int num = 0;
		if (pfbegin < pfend)
		{
			while (num == 0)
			{
				ulong num2 = (ulong)(*(long*)pfbegin);
				if (num2 != 0UL)
				{
					num = calli(System.Int32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num2);
				}
				pfbegin += 8L / (long)sizeof(method);
				if (pfbegin >= pfend)
				{
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x06000042 RID: 66 RVA: 0x0002E828 File Offset: 0x0002DC28
	[DebuggerStepThrough]
	internal unsafe static void _initterm(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				ulong num = (ulong)(*(long*)pfbegin);
				if (num != 0UL)
				{
					calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num);
				}
				pfbegin += 8L / (long)sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0002E850 File Offset: 0x0002DC50
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x0002E8A0 File Offset: 0x0002DCA0
	[DebuggerStepThrough]
	internal unsafe static void _initterm_m(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				ulong num = (ulong)(*(long*)pfbegin);
				if (num != 0UL)
				{
					object obj = calli(System.Void modopt(System.Runtime.CompilerServices.IsConst)*(), <Module>.<CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(num));
				}
				pfbegin += 8L / (long)sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x06000045 RID: 69 RVA: 0x0002E874 File Offset: 0x0002DC74
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000046 RID: 70 RVA: 0x0002E8D0 File Offset: 0x0002DCD0
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindDtor(method pDtor, void* pThis)
	{
		try
		{
			calli(System.Void(System.Void*), pThis, pDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000047 RID: 71 RVA: 0x0002E8D0 File Offset: 0x0002DCD0
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindDelDtor(method pDtor, void* pThis)
	{
		try
		{
			calli(System.Void(System.Void*), pThis, pDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000048 RID: 72 RVA: 0x0002E914 File Offset: 0x0002DD14
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindVecDtor(method pVecDtor, void* ptr, ulong size, int count, method pDtor)
	{
		try
		{
			calli(System.Void(System.Void*,System.UInt64,System.Int32,System.Void (System.Void*)), ptr, size, count, pDtor, pVecDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000049 RID: 73 RVA: 0x0002EDC4 File Offset: 0x0002E1C4
	internal static void ??__E?A0x7d81a71f@LT_NaN@@YMXXZ()
	{
		<Module>.?A0x7d81a71f.LT_NaN = <Module>.?A0x7d81a71f._mynan;
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00001298 File Offset: 0x00000698
	internal static int L_GetScreenDpiX()
	{
		return LtSystemExports.L_GetScreenDpiX();
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000012AC File Offset: 0x000006AC
	internal static int L_GetScreenDpiY()
	{
		return LtSystemExports.L_GetScreenDpiY();
	}

	// Token: 0x0600004C RID: 76 RVA: 0x000012C0 File Offset: 0x000006C0
	internal unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00023928 File Offset: 0x00022D28
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x000012D8 File Offset: 0x000006D8
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000012F0 File Offset: 0x000006F0
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00001308 File Offset: 0x00000708
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00001320 File Offset: 0x00000720
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00001338 File Offset: 0x00000738
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00001350 File Offset: 0x00000750
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00001368 File Offset: 0x00000768
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00001380 File Offset: 0x00000780
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001398 File Offset: 0x00000798
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x000013B0 File Offset: 0x000007B0
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x000013C8 File Offset: 0x000007C8
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000013E0 File Offset: 0x000007E0
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000013F8 File Offset: 0x000007F8
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00001410 File Offset: 0x00000810
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00001428 File Offset: 0x00000828
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00001440 File Offset: 0x00000840
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00001454 File Offset: 0x00000854
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00001468 File Offset: 0x00000868
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00001480 File Offset: 0x00000880
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001494 File Offset: 0x00000894
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x000014A8 File Offset: 0x000008A8
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x000014C4 File Offset: 0x000008C4
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000014DC File Offset: 0x000008DC
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x000014F4 File Offset: 0x000008F4
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00001508 File Offset: 0x00000908
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x0000151C File Offset: 0x0000091C
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00001530 File Offset: 0x00000930
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x0000154C File Offset: 0x0000094C
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00001568 File Offset: 0x00000968
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00001580 File Offset: 0x00000980
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001598 File Offset: 0x00000998
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x000015B0 File Offset: 0x000009B0
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x000015C8 File Offset: 0x000009C8
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000015E0 File Offset: 0x000009E0
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000015F8 File Offset: 0x000009F8
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00001610 File Offset: 0x00000A10
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x0000162C File Offset: 0x00000A2C
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00001644 File Offset: 0x00000A44
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x0000165C File Offset: 0x00000A5C
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0000167C File Offset: 0x00000A7C
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x0000169C File Offset: 0x00000A9C
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000016B4 File Offset: 0x00000AB4
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000016CC File Offset: 0x00000ACC
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000016EC File Offset: 0x00000AEC
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0000170C File Offset: 0x00000B0C
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00001724 File Offset: 0x00000B24
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x0000173C File Offset: 0x00000B3C
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00001758 File Offset: 0x00000B58
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00001770 File Offset: 0x00000B70
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001788 File Offset: 0x00000B88
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x000017A0 File Offset: 0x00000BA0
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x000017B8 File Offset: 0x00000BB8
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x000017D0 File Offset: 0x00000BD0
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x000017E8 File Offset: 0x00000BE8
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00001818 File Offset: 0x00000C18
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00001848 File Offset: 0x00000C48
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00001860 File Offset: 0x00000C60
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00001878 File Offset: 0x00000C78
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001894 File Offset: 0x00000C94
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x000018AC File Offset: 0x00000CAC
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x000018C4 File Offset: 0x00000CC4
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x000018E0 File Offset: 0x00000CE0
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000018FC File Offset: 0x00000CFC
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00001914 File Offset: 0x00000D14
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00001934 File Offset: 0x00000D34
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x0000194C File Offset: 0x00000D4C
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00001964 File Offset: 0x00000D64
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000197C File Offset: 0x00000D7C
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x000019A8 File Offset: 0x00000DA8
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x000019D4 File Offset: 0x00000DD4
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000019EC File Offset: 0x00000DEC
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00001A08 File Offset: 0x00000E08
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00001A24 File Offset: 0x00000E24
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00001A40 File Offset: 0x00000E40
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00001A5C File Offset: 0x00000E5C
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00001A7C File Offset: 0x00000E7C
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00001A9C File Offset: 0x00000E9C
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00001ABC File Offset: 0x00000EBC
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00001ADC File Offset: 0x00000EDC
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00001AF4 File Offset: 0x00000EF4
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00001B0C File Offset: 0x00000F0C
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00001B24 File Offset: 0x00000F24
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001B40 File Offset: 0x00000F40
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00001B5C File Offset: 0x00000F5C
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00001B74 File Offset: 0x00000F74
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00001B8C File Offset: 0x00000F8C
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001BA4 File Offset: 0x00000FA4
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00001BBC File Offset: 0x00000FBC
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00001BD4 File Offset: 0x00000FD4
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00001BEC File Offset: 0x00000FEC
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00001C04 File Offset: 0x00001004
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00001C1C File Offset: 0x0000101C
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00001C34 File Offset: 0x00001034
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00001C4C File Offset: 0x0000104C
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00001C64 File Offset: 0x00001064
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00001C7C File Offset: 0x0000107C
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00001C94 File Offset: 0x00001094
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00001CB4 File Offset: 0x000010B4
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00001CD0 File Offset: 0x000010D0
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00001CEC File Offset: 0x000010EC
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00001D04 File Offset: 0x00001104
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00001D1C File Offset: 0x0000111C
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00001D3C File Offset: 0x0000113C
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00001D50 File Offset: 0x00001150
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00001D64 File Offset: 0x00001164
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00001D78 File Offset: 0x00001178
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00001D8C File Offset: 0x0000118C
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00001DA4 File Offset: 0x000011A4
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00001DBC File Offset: 0x000011BC
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00001DD4 File Offset: 0x000011D4
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00001DE8 File Offset: 0x000011E8
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00001DFC File Offset: 0x000011FC
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00001E10 File Offset: 0x00001210
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00001E24 File Offset: 0x00001224
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00001E38 File Offset: 0x00001238
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00001E4C File Offset: 0x0000124C
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00001E60 File Offset: 0x00001260
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00001E78 File Offset: 0x00001278
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00001E8C File Offset: 0x0000128C
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00001EA0 File Offset: 0x000012A0
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00001EB4 File Offset: 0x000012B4
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00001ED0 File Offset: 0x000012D0
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00001EF4 File Offset: 0x000012F4
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00001F0C File Offset: 0x0000130C
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00001F24 File Offset: 0x00001324
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00001F3C File Offset: 0x0000133C
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00001F50 File Offset: 0x00001350
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00001F64 File Offset: 0x00001364
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00001F78 File Offset: 0x00001378
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00001F90 File Offset: 0x00001390
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00001FA8 File Offset: 0x000013A8
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00001FC0 File Offset: 0x000013C0
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00001FD4 File Offset: 0x000013D4
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00001FE8 File Offset: 0x000013E8
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00002004 File Offset: 0x00001404
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0000201C File Offset: 0x0000141C
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00002034 File Offset: 0x00001434
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00002048 File Offset: 0x00001448
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x0000205C File Offset: 0x0000145C
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00002070 File Offset: 0x00001470
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00002088 File Offset: 0x00001488
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x0000209C File Offset: 0x0000149C
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x000020B0 File Offset: 0x000014B0
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DE RID: 222 RVA: 0x000020C4 File Offset: 0x000014C4
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x000020D8 File Offset: 0x000014D8
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000020F8 File Offset: 0x000014F8
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x0000210C File Offset: 0x0000150C
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00002120 File Offset: 0x00001520
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00002134 File Offset: 0x00001534
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x0000214C File Offset: 0x0000154C
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00002164 File Offset: 0x00001564
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x0000217C File Offset: 0x0000157C
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00002190 File Offset: 0x00001590
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x000021A4 File Offset: 0x000015A4
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x000021B8 File Offset: 0x000015B8
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x000021CC File Offset: 0x000015CC
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x000021E0 File Offset: 0x000015E0
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000021F8 File Offset: 0x000015F8
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00002210 File Offset: 0x00001610
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00002228 File Offset: 0x00001628
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00002240 File Offset: 0x00001640
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00002258 File Offset: 0x00001658
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00002270 File Offset: 0x00001670
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x0000228C File Offset: 0x0000168C
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x000022A0 File Offset: 0x000016A0
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x000022B8 File Offset: 0x000016B8
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000022D0 File Offset: 0x000016D0
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000022E8 File Offset: 0x000016E8
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00002300 File Offset: 0x00001700
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00002318 File Offset: 0x00001718
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00002330 File Offset: 0x00001730
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00002348 File Offset: 0x00001748
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000235C File Offset: 0x0000175C
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00002374 File Offset: 0x00001774
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x0000238C File Offset: 0x0000178C
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x000023A4 File Offset: 0x000017A4
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x000023BC File Offset: 0x000017BC
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x000023D8 File Offset: 0x000017D8
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000023F0 File Offset: 0x000017F0
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00002404 File Offset: 0x00001804
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00002418 File Offset: 0x00001818
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x0000242C File Offset: 0x0000182C
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00002444 File Offset: 0x00001844
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00002458 File Offset: 0x00001858
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x0000246C File Offset: 0x0000186C
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002484 File Offset: 0x00001884
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x000024A8 File Offset: 0x000018A8
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000024CC File Offset: 0x000018CC
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x000024E0 File Offset: 0x000018E0
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x000024F8 File Offset: 0x000018F8
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010D RID: 269 RVA: 0x0000250C File Offset: 0x0000190C
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00002524 File Offset: 0x00001924
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010F RID: 271 RVA: 0x0000253C File Offset: 0x0000193C
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00002550 File Offset: 0x00001950
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00002568 File Offset: 0x00001968
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x06000112 RID: 274 RVA: 0x0000257C File Offset: 0x0000197C
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00002590 File Offset: 0x00001990
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x000025A4 File Offset: 0x000019A4
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x000025B8 File Offset: 0x000019B8
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x000025CC File Offset: 0x000019CC
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x000025E4 File Offset: 0x000019E4
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000025F8 File Offset: 0x000019F8
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0000260C File Offset: 0x00001A0C
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00002620 File Offset: 0x00001A20
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00002638 File Offset: 0x00001A38
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00002650 File Offset: 0x00001A50
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00002668 File Offset: 0x00001A68
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x0000267C File Offset: 0x00001A7C
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00002690 File Offset: 0x00001A90
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x000026A4 File Offset: 0x00001AA4
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x000026BC File Offset: 0x00001ABC
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x000026D4 File Offset: 0x00001AD4
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x000026E8 File Offset: 0x00001AE8
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x000026FC File Offset: 0x00001AFC
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00002710 File Offset: 0x00001B10
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00002734 File Offset: 0x00001B34
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00002750 File Offset: 0x00001B50
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002770 File Offset: 0x00001B70
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00002788 File Offset: 0x00001B88
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x000027A0 File Offset: 0x00001BA0
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x000027C0 File Offset: 0x00001BC0
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000027E4 File Offset: 0x00001BE4
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0000280C File Offset: 0x00001C0C
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00002838 File Offset: 0x00001C38
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00002850 File Offset: 0x00001C50
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00002864 File Offset: 0x00001C64
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x0000287C File Offset: 0x00001C7C
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002894 File Offset: 0x00001C94
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x000028A8 File Offset: 0x00001CA8
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x000028C0 File Offset: 0x00001CC0
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x000028D8 File Offset: 0x00001CD8
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x000028F4 File Offset: 0x00001CF4
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00002914 File Offset: 0x00001D14
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00002938 File Offset: 0x00001D38
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x0000294C File Offset: 0x00001D4C
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002960 File Offset: 0x00001D60
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00002974 File Offset: 0x00001D74
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002988 File Offset: 0x00001D88
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x000029A0 File Offset: 0x00001DA0
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x000029B4 File Offset: 0x00001DB4
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x000029CC File Offset: 0x00001DCC
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x000029E0 File Offset: 0x00001DE0
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x000029F4 File Offset: 0x00001DF4
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00002A08 File Offset: 0x00001E08
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00002A20 File Offset: 0x00001E20
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00002A38 File Offset: 0x00001E38
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00002A4C File Offset: 0x00001E4C
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00002A64 File Offset: 0x00001E64
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002A78 File Offset: 0x00001E78
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002A8C File Offset: 0x00001E8C
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00002AA0 File Offset: 0x00001EA0
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002AB8 File Offset: 0x00001EB8
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00002ACC File Offset: 0x00001ECC
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00002AE4 File Offset: 0x00001EE4
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00002AFC File Offset: 0x00001EFC
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00002B14 File Offset: 0x00001F14
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00002B30 File Offset: 0x00001F30
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002B48 File Offset: 0x00001F48
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002B5C File Offset: 0x00001F5C
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002B74 File Offset: 0x00001F74
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002B88 File Offset: 0x00001F88
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00002BA0 File Offset: 0x00001FA0
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002BB8 File Offset: 0x00001FB8
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00002BCC File Offset: 0x00001FCC
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00002BE4 File Offset: 0x00001FE4
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00002C00 File Offset: 0x00002000
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00002C1C File Offset: 0x0000201C
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00002C30 File Offset: 0x00002030
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00002C48 File Offset: 0x00002048
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00002C60 File Offset: 0x00002060
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00002C74 File Offset: 0x00002074
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00002C88 File Offset: 0x00002088
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00002CA0 File Offset: 0x000020A0
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00002CB8 File Offset: 0x000020B8
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00002CD0 File Offset: 0x000020D0
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00002CE8 File Offset: 0x000020E8
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00002D00 File Offset: 0x00002100
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00002D1C File Offset: 0x0000211C
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00002D34 File Offset: 0x00002134
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00002D4C File Offset: 0x0000214C
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00002D64 File Offset: 0x00002164
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00002D7C File Offset: 0x0000217C
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00002D98 File Offset: 0x00002198
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00002DAC File Offset: 0x000021AC
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00002DC4 File Offset: 0x000021C4
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00002DDC File Offset: 0x000021DC
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00002DF8 File Offset: 0x000021F8
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00002E10 File Offset: 0x00002210
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00002E24 File Offset: 0x00002224
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00002E3C File Offset: 0x0000223C
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00002E50 File Offset: 0x00002250
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00002E68 File Offset: 0x00002268
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00002E80 File Offset: 0x00002280
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00002E94 File Offset: 0x00002294
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00002EAC File Offset: 0x000022AC
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00002EC4 File Offset: 0x000022C4
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00002EDC File Offset: 0x000022DC
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00002EF0 File Offset: 0x000022F0
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00002F04 File Offset: 0x00002304
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00002F1C File Offset: 0x0000231C
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00002F30 File Offset: 0x00002330
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002F48 File Offset: 0x00002348
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00002F5C File Offset: 0x0000235C
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00002F74 File Offset: 0x00002374
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00002F88 File Offset: 0x00002388
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002FA0 File Offset: 0x000023A0
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002FB4 File Offset: 0x000023B4
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002FC8 File Offset: 0x000023C8
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00002FEC File Offset: 0x000023EC
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00003004 File Offset: 0x00002404
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00003018 File Offset: 0x00002418
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00003030 File Offset: 0x00002430
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00003044 File Offset: 0x00002444
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000305C File Offset: 0x0000245C
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00003074 File Offset: 0x00002474
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00003088 File Offset: 0x00002488
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000309C File Offset: 0x0000249C
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x000030B8 File Offset: 0x000024B8
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x000030D0 File Offset: 0x000024D0
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x000030F0 File Offset: 0x000024F0
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000310C File Offset: 0x0000250C
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x00003120 File Offset: 0x00002520
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00003134 File Offset: 0x00002534
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00003148 File Offset: 0x00002548
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00003164 File Offset: 0x00002564
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00003188 File Offset: 0x00002588
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x000031A0 File Offset: 0x000025A0
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x000031B8 File Offset: 0x000025B8
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x000031D0 File Offset: 0x000025D0
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x000031E8 File Offset: 0x000025E8
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x00003200 File Offset: 0x00002600
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00003218 File Offset: 0x00002618
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000322C File Offset: 0x0000262C
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00003240 File Offset: 0x00002640
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00003258 File Offset: 0x00002658
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000326C File Offset: 0x0000266C
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00003280 File Offset: 0x00002680
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00003298 File Offset: 0x00002698
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x000032AC File Offset: 0x000026AC
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x000032C0 File Offset: 0x000026C0
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x000032D4 File Offset: 0x000026D4
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000032F4 File Offset: 0x000026F4
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000330C File Offset: 0x0000270C
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x00003320 File Offset: 0x00002720
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x00003334 File Offset: 0x00002734
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x00003348 File Offset: 0x00002748
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000335C File Offset: 0x0000275C
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00003374 File Offset: 0x00002774
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000338C File Offset: 0x0000278C
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x000033A4 File Offset: 0x000027A4
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x000033B8 File Offset: 0x000027B8
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x000033CC File Offset: 0x000027CC
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x000033E0 File Offset: 0x000027E0
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000033F8 File Offset: 0x000027F8
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000340C File Offset: 0x0000280C
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x00003424 File Offset: 0x00002824
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x00003438 File Offset: 0x00002838
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00003450 File Offset: 0x00002850
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003478 File Offset: 0x00002878
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00003494 File Offset: 0x00002894
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x000034BC File Offset: 0x000028BC
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x000034D0 File Offset: 0x000028D0
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x000034E4 File Offset: 0x000028E4
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000034FC File Offset: 0x000028FC
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00003518 File Offset: 0x00002918
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000352C File Offset: 0x0000292C
	internal unsafe static int L_CopyMetaBitmap(_METABITMAP* pDst, _METABITMAP* pSrc)
	{
		return LtDisExports.L_CopyMetaBitmap((void*)pDst, (void*)pSrc);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00003540 File Offset: 0x00002940
	internal unsafe static HMETAFILE__* L_CopyMetafile(HMETAFILE__* hwmf, int bEMF)
	{
		return LtDisExports.L_CopyMetafile((void*)hwmf, bEMF);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00003554 File Offset: 0x00002954
	internal unsafe static void L_DeleteMetaBitmap(_METABITMAP* pMetaBitmap)
	{
		LtDisExports.L_DeleteMetaBitmap((void*)pMetaBitmap);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00003568 File Offset: 0x00002968
	internal unsafe static int L_GetMetafileInfo(HMETAFILE__* hMetafile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_GetMetafileInfo((void*)hMetafile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0000357C File Offset: 0x0000297C
	internal unsafe static int L_PaintMetaBitmap(HDC__* hDC, _METABITMAP* pMetaBitmap, tagRECT* lprc)
	{
		return LtDisExports.L_PaintMetaBitmap((void*)hDC, (void*)pMetaBitmap, (void*)lprc);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00003594 File Offset: 0x00002994
	internal unsafe static int L_AllocateMetaBitmapBits(_METABITMAP* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
	{
		return LtDisExports.L_AllocateMetaBitmapBits((void*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x000035AC File Offset: 0x000029AC
	internal unsafe static int L_LoadMetaBitmap(char* pFile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_LoadMetaBitmap(pFile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x000035C0 File Offset: 0x000029C0
	internal unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, _METABITMAP* pMetaBitmap, int bLoad)
	{
		return LtDisExports.L_ParseMetaBits(pData, dwSize, (void*)pMetaBitmap, bLoad);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x000035D8 File Offset: 0x000029D8
	internal unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
	{
		return LtDisExports.L_CopyLeadRgnPtr(pRgn, pnRet);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000035EC File Offset: 0x000029EC
	internal unsafe static int L_CopyBitmapRgn(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, int nXOffset, int nYOffset)
	{
		return LtDisExports.L_CopyBitmapRgn((void*)pBitmapDst, (void*)pBitmapSrc, nXOffset, nYOffset);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00003604 File Offset: 0x00002A04
	internal unsafe static int L_IntRotateBitmapRgn(_BITMAPHANDLE* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
	{
		return LtDisExports.L_IntRotateBitmapRgn((void*)pBitmap, nOldWidth, nOldHeight, nAngle);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000361C File Offset: 0x00002A1C
	internal unsafe static int L_FlipBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FlipBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00003630 File Offset: 0x00002A30
	internal unsafe static int L_ReverseBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ReverseBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00003644 File Offset: 0x00002A44
	internal unsafe static int L_SizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtDisExports.L_SizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000365C File Offset: 0x00002A5C
	internal unsafe static int L_CopyLeadRgn(_LEADRGN** ppRgnOut, _LEADRGN* pRgn)
	{
		return LtDisExports.L_CopyLeadRgn((void**)ppRgnOut, (void*)pRgn);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00003670 File Offset: 0x00002A70
	internal unsafe static int L_ConvertHandleToRgn(HRGN__* hRgn, _LEADRGN** ppRgn, int bNoClip)
	{
		return LtDisExports.L_ConvertHandleToRgn((void*)hRgn, (void**)ppRgn, bNoClip);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00003688 File Offset: 0x00002A88
	internal unsafe static int L_SetBitmapRgn(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _LEADRGN* pRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgn((void*)pBitmap, (void*)pXForm, (void*)pRgn, uCombineMode);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x000036A0 File Offset: 0x00002AA0
	internal unsafe static int L_OffsetLeadRgn(_LEADRGN* pRgn, int dx, int dy)
	{
		return LtDisExports.L_OffsetLeadRgn((void*)pRgn, dx, dy);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x000036B8 File Offset: 0x00002AB8
	internal unsafe static int L_IntShearBitmapRgn(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtDisExports.L_IntShearBitmapRgn((void*)pBitmap, nAngle);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x000036CC File Offset: 0x00002ACC
	internal unsafe static int L_IntSetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x000036E4 File Offset: 0x00002AE4
	internal unsafe static int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
	{
		return LtDisExports.L_IntSetBitmapRgnMagicWand((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00003704 File Offset: 0x00002B04
	internal unsafe static int L_IntSetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000371C File Offset: 0x00002B1C
	internal unsafe static int L_FlipLeadRgn(_LEADRGN* pRgn, int nHeight)
	{
		return LtDisExports.L_FlipLeadRgn((void*)pRgn, nHeight);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00003730 File Offset: 0x00002B30
	internal unsafe static int L_RotateLeadRgn(_LEADRGN* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
	{
		return LtDisExports.L_RotateLeadRgn((void*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000374C File Offset: 0x00002B4C
	internal unsafe static int L_FrameBitmapRgn2(HDC__* hDC, HRGN__* hRgn, tagRECT* prcRgnBox, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn2((void*)hDC, (void*)hRgn, (void*)prcRgnBox, uType);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00003764 File Offset: 0x00002B64
	internal unsafe static void L_GetDitherFlags(HDC__* hDC, _BITMAPHANDLE* pBitmap, int* pBitsPixel, int* pFlags)
	{
		LtDisExports.L_GetDitherFlags((void*)hDC, (void*)pBitmap, pBitsPixel, pFlags);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000377C File Offset: 0x00002B7C
	internal unsafe static int L_IntGetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_IntGetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00003794 File Offset: 0x00002B94
	internal unsafe static HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ConvertToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x000037A8 File Offset: 0x00002BA8
	internal unsafe static int L_ConvertFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x000037C0 File Offset: 0x00002BC0
	internal unsafe static HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ChangeToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x000037D4 File Offset: 0x00002BD4
	internal unsafe static int L_ChangeFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x000037EC File Offset: 0x00002BEC
	internal unsafe static int L_GetResizedRgnHandle(_BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pDst, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_GetResizedRgnHandle((void*)pBitmap, (void*)pSrc, (void*)pDst, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00003804 File Offset: 0x00002C04
	internal unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
	{
		return LtDisExports.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000381C File Offset: 0x00002C1C
	internal unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
	{
		return LtDisExports.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00003834 File Offset: 0x00002C34
	internal unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
	{
		LtDisExports.L_FreeRegionSegments(ppSegments, ppSegmentType);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00003848 File Offset: 0x00002C48
	internal unsafe static int L_DIBToLead(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtDisExports.L_DIBToLead((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00003860 File Offset: 0x00002C60
	internal unsafe static int L_CheckPaintCallbackData(_PAINTCALLBACKDATA* pSrcCallbackData, _PAINTCALLBACKDATA* pDstCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* prcDestClip)
	{
		return LtDisExports.L_CheckPaintCallbackData((void*)pSrcCallbackData, (void*)pDstCallbackData, (void*)pBitmap, (void*)prcDestClip);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00003878 File Offset: 0x00002C78
	internal unsafe static int L_AppendPlayback(HPLAYBACK__* hPlayback, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_AppendPlayback((void*)hPlayback, (void*)pBitmap);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000388C File Offset: 0x00002C8C
	internal unsafe static int L_CancelPlaybackWait(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_CancelPlaybackWait((void*)hPlayback);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x000038A0 File Offset: 0x00002CA0
	internal unsafe static int L_ChangeFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ChangeFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x000038B8 File Offset: 0x00002CB8
	internal unsafe static HBITMAP__* L_ChangeToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x000038CC File Offset: 0x00002CCC
	internal unsafe static int L_ClearPlaybackUpdateRect(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_ClearPlaybackUpdateRect((void*)hPlayback);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x000038E0 File Offset: 0x00002CE0
	internal static int L_ClipboardReady()
	{
		return LtDisExports.L_ClipboardReady();
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x000038F4 File Offset: 0x00002CF4
	internal unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
	{
		return LtDisExports.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000390C File Offset: 0x00002D0C
	internal unsafe static int L_ConvertFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ConvertFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00003924 File Offset: 0x00002D24
	internal unsafe static HBITMAP__* L_ConvertToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00003938 File Offset: 0x00002D38
	internal unsafe static int L_CopyFromClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtDisExports.L_CopyFromClipboard((void*)hWnd, (void*)pBitmap, uStructSize);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00003950 File Offset: 0x00002D50
	internal unsafe static int L_CopyToClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtDisExports.L_CopyToClipboard((void*)hWnd, (void*)pBitmap, uFlags);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00003968 File Offset: 0x00002D68
	internal unsafe static HPALETTE__* L_CreatePaintPalette(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_CreatePaintPalette((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000397C File Offset: 0x00002D7C
	internal unsafe static int L_CreatePlayback(HPLAYBACK__** phPlayback, _BITMAPHANDLE* pBitmap, HBITMAPLIST__* hList)
	{
		return LtDisExports.L_CreatePlayback((void**)phPlayback, (void*)pBitmap, (void*)hList);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00003994 File Offset: 0x00002D94
	internal unsafe static int L_DestroyPlayback(HPLAYBACK__* hPlayback, HBITMAPLIST__** phList)
	{
		return LtDisExports.L_DestroyPlayback((void*)hPlayback, (void**)phList);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x000039A8 File Offset: 0x00002DA8
	internal static uint L_GetDisplayMode()
	{
		return LtDisExports.L_GetDisplayMode();
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x000039BC File Offset: 0x00002DBC
	internal unsafe static int L_GetPaintContrast(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintContrast((void*)pBitmap);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x000039D0 File Offset: 0x00002DD0
	internal unsafe static uint L_GetPaintGamma(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintGamma((void*)pBitmap);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x000039E4 File Offset: 0x00002DE4
	internal unsafe static int L_GetPaintIntensity(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintIntensity((void*)pBitmap);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x000039F8 File Offset: 0x00002DF8
	internal unsafe static int L_GetPlaybackDelay(HPLAYBACK__* hPlayback, uint* puDelay)
	{
		return LtDisExports.L_GetPlaybackDelay((void*)hPlayback, puDelay);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00003A0C File Offset: 0x00002E0C
	internal unsafe static int L_GetPlaybackIndex(HPLAYBACK__* hPlayback, int* pnIndex)
	{
		return LtDisExports.L_GetPlaybackIndex((void*)hPlayback, pnIndex);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00003A20 File Offset: 0x00002E20
	internal unsafe static int L_GetPlaybackState(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_GetPlaybackState((void*)hPlayback, puState);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x00003A34 File Offset: 0x00002E34
	internal unsafe static int L_GetPlaybackUpdateRect(HPLAYBACK__* hPlayback, tagRECT* prcUpdate, int fClear)
	{
		return LtDisExports.L_GetPlaybackUpdateRect((void*)hPlayback, (void*)prcUpdate, fClear);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00003A4C File Offset: 0x00002E4C
	internal unsafe static int L_PaintDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00003A68 File Offset: 0x00002E68
	internal unsafe static int L_PaintDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00003A8C File Offset: 0x00002E8C
	internal unsafe static int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlayCallback((void*)pCallbackData, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00003AAC File Offset: 0x00002EAC
	internal unsafe static int L_PaintDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
	{
		return LtDisExports.L_PaintDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00003AD0 File Offset: 0x00002ED0
	internal unsafe static int L_PaintDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3)
	{
		return LtDisExports.L_PaintDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00003AEC File Offset: 0x00002EEC
	internal unsafe static int L_PaintRgnDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00003B08 File Offset: 0x00002F08
	internal unsafe static int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00003B2C File Offset: 0x00002F2C
	internal unsafe static int L_ProcessPlayback(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_ProcessPlayback((void*)hPlayback, puState);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00003B40 File Offset: 0x00002F40
	internal unsafe static _HSVREF L_RGBtoHSV(uint crColor)
	{
		_HSVREF result;
		LtDisExports.L_RGBtoHSV(crColor, (void*)(&result));
		return result;
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00003B58 File Offset: 0x00002F58
	internal unsafe static uint L_HSVtoRGB(_HSVREF hsvColor)
	{
		return LtDisExports.L_HSVtoRGB((void*)(&hsvColor));
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00003B6C File Offset: 0x00002F6C
	internal static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
	{
		return LtDisExports.L_SetDisplayMode(uFlagPos, uFlagSet);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00003B80 File Offset: 0x00002F80
	internal unsafe static int L_SetPaintContrast(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintContrast((void*)pBitmap, nValue);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00003B94 File Offset: 0x00002F94
	internal unsafe static int L_SetPaintGamma(_BITMAPHANDLE* pBitmap, uint uValue)
	{
		return LtDisExports.L_SetPaintGamma((void*)pBitmap, uValue);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00003BA8 File Offset: 0x00002FA8
	internal unsafe static int L_SetPaintIntensity(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintIntensity((void*)pBitmap, nValue);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00003BBC File Offset: 0x00002FBC
	internal unsafe static int L_SetPlaybackIndex(HPLAYBACK__* hPlayback, int nIndex)
	{
		return LtDisExports.L_SetPlaybackIndex((void*)hPlayback, nIndex);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00003BD0 File Offset: 0x00002FD0
	internal unsafe static int L_UnderlayBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pUnderlay, uint uFlags)
	{
		return LtDisExports.L_UnderlayBitmap((void*)pBitmapDst, (void*)pUnderlay, uFlags);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00003BE8 File Offset: 0x00002FE8
	internal unsafe static int L_ValidatePlaybackLines(HPLAYBACK__* hPlayback, int nRow, int nLines)
	{
		return LtDisExports.L_ValidatePlaybackLines((void*)hPlayback, nRow, nLines);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00003C00 File Offset: 0x00003000
	internal unsafe static int L_WindowLevel(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevel((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00003C1C File Offset: 0x0000301C
	internal unsafe static int L_WindowLevelExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevelExt((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00003C38 File Offset: 0x00003038
	internal unsafe static int L_WindowLevelFillLUT(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00003C60 File Offset: 0x00003060
	internal unsafe static int L_WindowLevelFillLUT2(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT2((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00003C88 File Offset: 0x00003088
	internal unsafe static int L_WindowLevelFillLUTExt(tagL_RGBQUAD16* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUTExt((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00003CB0 File Offset: 0x000030B0
	internal unsafe static int L_GetBitmapClipSegments(_BITMAPHANDLE* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
	{
		return LtDisExports.L_GetBitmapClipSegments((void*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00003CC8 File Offset: 0x000030C8
	internal unsafe static int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE* pBitmap, uint* puMaxSegments)
	{
		return LtDisExports.L_GetBitmapClipSegmentsMax((void*)pBitmap, puMaxSegments);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00003CDC File Offset: 0x000030DC
	internal unsafe static HDC__* L_PrintBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmap((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00003CF8 File Offset: 0x000030F8
	internal unsafe static HDC__* L_PrintBitmapFast(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmapFast((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00003D14 File Offset: 0x00003114
	internal unsafe static int L_ScreenCaptureBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, tagRECT* pRect)
	{
		return LtDisExports.L_ScreenCaptureBitmap((void*)hDC, (void*)pBitmap, uStructSize, (void*)pRect);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00003D2C File Offset: 0x0000312C
	internal unsafe static int L_BitmapHasRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_BitmapHasRgn((void*)pBitmap);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00003D40 File Offset: 0x00003140
	internal unsafe static int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMask, uint uStructSize)
	{
		return LtDisExports.L_CreateMaskFromBitmapRgn((void*)pBitmap, (void*)pMask, uStructSize);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00003D58 File Offset: 0x00003158
	internal unsafe static int L_CurveToBezier(_CURVE* pCurve, int* pOutPointCount, tagPOINT* OutPoint)
	{
		return LtDisExports.L_CurveToBezier((void*)pCurve, pOutPointCount, (void*)OutPoint);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00003D70 File Offset: 0x00003170
	internal unsafe static int L_FrameBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, uType);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00003D88 File Offset: 0x00003188
	internal unsafe static int L_ColorBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint crRgnColor)
	{
		return LtDisExports.L_ColorBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, crRgnColor);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00003DA0 File Offset: 0x000031A0
	internal unsafe static int L_FreeBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FreeBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00003DB4 File Offset: 0x000031B4
	internal unsafe static int L_GetBitmapRgnArea(_BITMAPHANDLE* pBitmap, ulong* puArea)
	{
		return LtDisExports.L_GetBitmapRgnArea((void*)pBitmap, puArea);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00003DC8 File Offset: 0x000031C8
	internal unsafe static int L_GetBitmapRgnBounds(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBounds((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00003DE0 File Offset: 0x000031E0
	internal unsafe static int L_GetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn)
	{
		return LtDisExports.L_GetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00003DF8 File Offset: 0x000031F8
	internal unsafe static int L_IsPtInBitmapRgn(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtDisExports.L_IsPtInBitmapRgn((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00003E10 File Offset: 0x00003210
	internal unsafe static int L_OffsetBitmapRgn(_BITMAPHANDLE* pBitmap, int nRowOffset, int nColOffset)
	{
		return LtDisExports.L_OffsetBitmapRgn((void*)pBitmap, nRowOffset, nColOffset);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00003E28 File Offset: 0x00003228
	internal unsafe static int L_PaintRgnDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00003E44 File Offset: 0x00003244
	internal unsafe static int L_PaintRgnDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00003E68 File Offset: 0x00003268
	internal unsafe static int L_SetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00003E80 File Offset: 0x00003280
	internal unsafe static int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE* pBitmap, _HSVREF hsvLower, _HSVREF hsvUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorHSVRange((void*)pBitmap, (void*)(&hsvLower), (void*)(&hsvUpper), uCombineMode);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00003E98 File Offset: 0x00003298
	internal unsafe static int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorRGBRange((void*)pBitmap, crLower, crUpper, uCombineMode);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00003EB0 File Offset: 0x000032B0
	internal unsafe static int L_SetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnMagicWand((void*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00003ECC File Offset: 0x000032CC
	internal unsafe static int L_SetBitmapRgnEllipse(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnEllipse((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00003EE4 File Offset: 0x000032E4
	internal unsafe static int L_SetBitmapRgnFromMask(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _BITMAPHANDLE* pMask, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnFromMask((void*)pBitmap, (void*)pXForm, (void*)pMask, uCombineMode);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00003EFC File Offset: 0x000032FC
	internal unsafe static int L_SetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__* hRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void*)hRgn, uCombineMode);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00003F14 File Offset: 0x00003314
	internal unsafe static int L_SetBitmapRgnPolygon(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnPolygon((void*)pBitmap, (void*)pXForm, (void*)pPoints, uPoints, uFillMode, uCombineMode);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00003F30 File Offset: 0x00003330
	internal unsafe static int L_SetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00003F48 File Offset: 0x00003348
	internal unsafe static int L_SetBitmapRgnRoundRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRoundRect((void*)pBitmap, (void*)pXForm, (void*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00003F64 File Offset: 0x00003364
	internal unsafe static int L_SetBitmapRgnCurve(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _CURVE* pCurve, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnCurve((void*)pBitmap, (void*)pXForm, (void*)pCurve, uCombineMode);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00003F7C File Offset: 0x0000337C
	internal unsafe static int L_GetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData)
	{
		return LtDisExports.L_GetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00003F94 File Offset: 0x00003394
	internal unsafe static int L_SetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData, uCombineMode);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00003FAC File Offset: 0x000033AC
	internal unsafe static int L_SetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int bClip)
	{
		return LtDisExports.L_SetBitmapRgnClip((void*)pBitmap, bClip);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00003FC0 File Offset: 0x000033C0
	internal unsafe static int L_GetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int* pbClip)
	{
		return LtDisExports.L_GetBitmapRgnClip((void*)pBitmap, pbClip);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00003FD4 File Offset: 0x000033D4
	internal unsafe static int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBoundsClip((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00003FEC File Offset: 0x000033EC
	internal unsafe static int L_ConvertFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00004004 File Offset: 0x00003404
	internal unsafe static int L_ConvertFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00004020 File Offset: 0x00003420
	internal unsafe static int L_ChangeFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00004038 File Offset: 0x00003438
	internal unsafe static int L_ChangeFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00004054 File Offset: 0x00003454
	internal unsafe static HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToWMF((void*)pBitmap);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00004068 File Offset: 0x00003468
	internal unsafe static HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToWMF((void*)pBitmap);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0000407C File Offset: 0x0000347C
	internal unsafe static int L_ConvertFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00004094 File Offset: 0x00003494
	internal unsafe static int L_ConvertFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x000040B0 File Offset: 0x000034B0
	internal unsafe static int L_ChangeFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x000040C8 File Offset: 0x000034C8
	internal unsafe static int L_ChangeFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x000040E4 File Offset: 0x000034E4
	internal unsafe static HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToEMF((void*)pBitmap);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000040F8 File Offset: 0x000034F8
	internal unsafe static HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToEMF((void*)pBitmap);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0000410C File Offset: 0x0000350C
	internal unsafe static int L_PaintDCOverlay(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlay((void*)hDC, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000412C File Offset: 0x0000352C
	internal unsafe static int L_SetBitmapRgnBorder(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnBorder((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00004148 File Offset: 0x00003548
	internal unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, tagRECT* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
	{
		return LtDisExports.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (void*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00004164 File Offset: 0x00003564
	internal unsafe static int L_PaintDCCMYKArray(HDC__* hDC, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, void* hClrHandle)
	{
		return LtDisExports.L_PaintDCCMYKArray((void*)hDC, (void**)ppBitmapArray, uBitmapArrayCount, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, hClrHandle);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00004184 File Offset: 0x00003584
	internal unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
	{
		return LtDisExports.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00004198 File Offset: 0x00003598
	internal unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x000041AC File Offset: 0x000035AC
	internal unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x000041C0 File Offset: 0x000035C0
	internal unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, HDC__* hDC, int cx, int cy)
	{
		return LtDisExports.L_DoubleBufferBegin(hDoubleBufferHandle, (void*)hDC, cx, cy);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x000041D8 File Offset: 0x000035D8
	internal unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, HDC__* hDC)
	{
		return LtDisExports.L_DoubleBufferEnd(hDoubleBufferHandle, (void*)hDC);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x000041EC File Offset: 0x000035EC
	internal unsafe static int L_StartMagGlass(HWND__* hWnd, _BITMAPHANDLE* pBitmap, tagRECT* prcDst, _MAGGLASSOPTIONS* pMagGlassOptions, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_StartMagGlass((void*)hWnd, (void*)pBitmap, (void*)prcDst, (void*)pMagGlassOptions, pfnCallback, pUserData);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00004208 File Offset: 0x00003608
	internal unsafe static int L_StopMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_StopMagGlass((void*)hWnd);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x0000421C File Offset: 0x0000361C
	internal unsafe static int L_UpdateMagGlassRect(HWND__* hWnd, tagRECT* prcDst)
	{
		return LtDisExports.L_UpdateMagGlassRect((void*)hWnd, (void*)prcDst);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00004230 File Offset: 0x00003630
	internal unsafe static int L_UpdateMagGlassPaintFlags(HWND__* hWnd, uint uPaintFlags)
	{
		return LtDisExports.L_UpdateMagGlassPaintFlags((void*)hWnd, uPaintFlags);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00004244 File Offset: 0x00003644
	internal unsafe static int L_UpdateMagGlass(HWND__* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlass((void*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00004260 File Offset: 0x00003660
	internal unsafe static int L_UpdateMagGlassBitmap(HWND__* hWnd, _BITMAPHANDLE* pBitmap, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlassBitmap((void*)hWnd, (void*)pBitmap, bUpdateBitmap);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00004278 File Offset: 0x00003678
	internal unsafe static int L_WindowHasMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_WindowHasMagGlass((void*)hWnd);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000428C File Offset: 0x0000368C
	internal unsafe static int L_SetMagGlassOwnerDrawCallback(HWND__* hWnd, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_SetMagGlassOwnerDrawCallback((void*)hWnd, pfnCallback, pUserData);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x000042A4 File Offset: 0x000036A4
	internal unsafe static int L_SetMagGlassPaintOptions(HWND__* hWnd, _MAGGLASSPAINTOPTIONS* pMagGlassPaintOptions)
	{
		return LtDisExports.L_SetMagGlassPaintOptions((void*)hWnd, (void*)pMagGlassPaintOptions);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x000042B8 File Offset: 0x000036B8
	internal unsafe static int L_ShowMagGlass(HWND__* hWnd, int bShowMagGlass)
	{
		return LtDisExports.L_ShowMagGlass((void*)hWnd, bShowMagGlass);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x000042CC File Offset: 0x000036CC
	internal unsafe static int L_SetMagGlassPos(HWND__* hWnd, int xPos, int yPos)
	{
		return LtDisExports.L_SetMagGlassPos((void*)hWnd, xPos, yPos);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x000042E4 File Offset: 0x000036E4
	internal unsafe static int L_UpdateMagGlassShape(HWND__* hWnd, uint uMagGlassShape, HRGN__* hMagGlassRgn)
	{
		return LtDisExports.L_UpdateMagGlassShape((void*)hWnd, uMagGlassShape, (void*)hMagGlassRgn);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000042FC File Offset: 0x000036FC
	internal unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00004314 File Offset: 0x00003714
	internal unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00004F28 File Offset: 0x00004328
	internal unsafe static int ManagedFltInfoPresent(int filter)
	{
		return EmbeddedLoaders.g_aLoaders[filter].IsFunctionOk((sbyte*)(&<Module>.??_C@_07HANJJKBO@fltInfo?$AA@));
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00004F48 File Offset: 0x00004348
	internal unsafe static int ManagedFltLoadPresent(int filter)
	{
		return EmbeddedLoaders.g_aLoaders[filter].IsFunctionOk((sbyte*)(&<Module>.??_C@_07OGDOLNEF@fltLoad?$AA@));
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00004F68 File Offset: 0x00004368
	internal unsafe static int ManagedFltSavePresent(int filter)
	{
		return EmbeddedLoaders.g_aLoaders[filter].IsFunctionOk((sbyte*)(&<Module>.??_C@_07OECDEOJB@fltSave?$AA@));
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00004F88 File Offset: 0x00004388
	internal unsafe static int ManagedCallFltInfo(int filter, _INFODISPATCH* pDispatch)
	{
		L_DllLoader<ICodec> l_DllLoader = EmbeddedLoaders.g_aLoaders[filter];
		IntPtr dispatch = new IntPtr((void*)pDispatch);
		return l_DllLoader.TheObject.fltInfo(dispatch);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00004FB0 File Offset: 0x000043B0
	internal unsafe static int ManagedCallFltLoad(int filter, _LOADDISPATCH* pDispatch)
	{
		L_DllLoader<ICodec> l_DllLoader = EmbeddedLoaders.g_aLoaders[filter];
		IntPtr dispatch = new IntPtr((void*)pDispatch);
		return l_DllLoader.TheObject.fltLoad(dispatch);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00004FD8 File Offset: 0x000043D8
	internal unsafe static int ManagedCallFltSave(int filter, _SAVEDISPATCH* pDispatch)
	{
		L_DllLoader<ICodec> l_DllLoader = EmbeddedLoaders.g_aLoaders[filter];
		IntPtr dispatch = new IntPtr((void*)pDispatch);
		return l_DllLoader.TheObject.fltSave(dispatch);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00005000 File Offset: 0x00004400
	internal unsafe static int ManagedCallFltFreeData(int filter, void* pfltData, DATATYPE dataType)
	{
		L_DllLoader<ICodec> l_DllLoader = EmbeddedLoaders.g_aLoaders[filter];
		IntPtr data = new IntPtr(pfltData);
		return l_DllLoader.TheObject.fltFreeData(data, (int)dataType);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00005810 File Offset: 0x00004C10
	internal unsafe static int ManagedDynamicLoadFilter(void* hInstance, tagEMBEDDED_FILTER filter)
	{
		L_DllLoader<ICodec> l_DllLoader = EmbeddedLoaders.g_aLoaders[(int)filter];
		if (l_DllLoader.IsLoaded() != 0)
		{
			return 1;
		}
		_FILTERDISPATCH* ptr = (long)filter * 12L + ref <Module>.aFilters / sizeof(_FILTERDISPATCH);
		ref byte ptr2 = L_DllLoaderTools.BuildCodecObjectName(new string(*(long*)ptr));
		if (ref ptr2 != null)
		{
			ptr2 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr2;
		}
		ref char char_u0020modopt(IsConst)& = ref ptr2;
		char* ptr3 = ref char_u0020modopt(IsConst)&;
		char* ptr4 = *(long*)ptr;
		L_DllLoader<ICodec> l_DllLoader2 = l_DllLoader;
		char* ptr5 = ptr4;
		int num = l_DllLoader2.LoadWithPath((HINSTANCE__*)hInstance, ptr5, ptr5, (char*)ptr3);
		if (num != 0)
		{
			l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_07HANJJKBO@fltInfo?$AA@));
			l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_07OGDOLNEF@fltLoad?$AA@));
			l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_07OECDEOJB@fltSave?$AA@));
			l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0M@CFJEDECL@fltFreeData?$AA@));
		}
		return num;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000058C0 File Offset: 0x00004CC0
	internal static void UnmanagedUnloadLibraries()
	{
		int num = 0;
		do
		{
			L_DllLoader<ICodec> l_DllLoader = EmbeddedLoaders.g_aLoaders[num];
			if (l_DllLoader.IsLoaded() != 0)
			{
				l_DllLoader.Unload();
			}
			num++;
		}
		while (num < 12);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020TIFHEADER>(TIFHEADER* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00005904 File Offset: 0x00004D04
	internal static ref char PtrToStringChars(string s)
	{
		ref byte ptr = s;
		if (ref ptr != null)
		{
			ptr = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr;
		}
		return ref ptr;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00005EA8 File Offset: 0x000052A8
	internal unsafe static int LoadPNGFunctions(HINSTANCE__* hInstance, L_DllLoader<IDecompressZip> loader)
	{
		if (loader.IsLoaded() == 0)
		{
			if (loader.Load((char*)(&<Module>.??_C@_1DE@GBCJHFHN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAn?$AAg?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@GBCJHFHN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAn?$AAg?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@PPDLAONG@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAn?$AAg?$AA?4?$AAP?$AAn?$AAg?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
			{
				return 0;
			}
			if (loader.AddFunction((sbyte*)(&<Module>.??_C@_0BF@OMFBJD@L_StartDecompressZip?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0BA@ILCMEBMD@L_DecompressZip?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0BE@BIPHGHCA@L_StopDecompressZip?$AA@)) == 0)
			{
				loader.Unload();
				return 0;
			}
		}
		return 1;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00005F08 File Offset: 0x00005308
	internal unsafe static int LoadLFPNG(HINSTANCE__* hInstance)
	{
		<Module>.?A0x662ce080.MyEnterCriticalSection();
		L_DllLoader<IDecompressZip> loader = USE_LFPNG_NAMEDecompressZip.lfpngLoaders[0];
		int result = <Module>.LoadPNGFunctions(hInstance, loader);
		<Module>.?A0x662ce080.MyLeaveCriticalSection();
		return result;
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00005F30 File Offset: 0x00005330
	internal static void FreeLFPNG()
	{
		<Module>.?A0x662ce080.MyEnterCriticalSection();
		L_DllLoader<IDecompressZip> l_DllLoader = USE_LFPNG_NAMEDecompressZip.lfpngLoaders[0];
		if (l_DllLoader.IsLoaded() != 0)
		{
			l_DllLoader.Unload();
		}
		<Module>.?A0x662ce080.MyLeaveCriticalSection();
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00005FBC File Offset: 0x000053BC
	internal unsafe static int CallLfpngStartDecompressZip(void** pHandle, byte* pCompressedData, uint uCompressedDataSize)
	{
		return USE_LFPNG_NAMEDecompressZip.lfpngLoaders[0].TheObject.L_StartDecompressZip(pHandle, pCompressedData, uCompressedDataSize);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00005FE0 File Offset: 0x000053E0
	internal unsafe static int CallLfpngDecompressZip(void* hHandle, byte* pUncompressedData, uint uUncompressedDataSize)
	{
		return USE_LFPNG_NAMEDecompressZip.lfpngLoaders[0].TheObject.L_DecompressZip(hHandle, pUncompressedData, uUncompressedDataSize);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00006004 File Offset: 0x00005404
	internal unsafe static int CallLfpngStopDecompressZip(void* hHandle)
	{
		return USE_LFPNG_NAMEDecompressZip.lfpngLoaders[0].TheObject.L_StopDecompressZip(hHandle);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00006064 File Offset: 0x00005464
	internal unsafe static int MyLoadTiledFax(_LOADDISPATCH* pDispatch, L_HFILE__* fd, _LOADINFO* pLoadInfo, _FAXTILEINFO* pTileInfo, _FILEINFO* pFileInfo, _BITMAPHANDLE* pBitmap, method pFunction, int nBitsPerPixel, void* lpUserData, byte* pNegCompression)
	{
		IFaxCodec faxCodec = new FaxCodec();
		IntPtr pFunction2 = new IntPtr(pFunction);
		IntPtr pBitmap2 = new IntPtr((void*)pBitmap);
		IntPtr pFileInfo2 = new IntPtr((void*)pFileInfo);
		IntPtr pTileInfo2 = new IntPtr((void*)pTileInfo);
		IntPtr pLoadInfo2 = new IntPtr((void*)pLoadInfo);
		IntPtr fd2 = new IntPtr((void*)fd);
		IntPtr pDispatch2 = new IntPtr((void*)pDispatch);
		return faxCodec.L_LoadTiledFax(pDispatch2, fd2, pLoadInfo2, pTileInfo2, pFileInfo2, pBitmap2, pFunction2, nBitsPerPixel, lpUserData, pNegCompression);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x000060C8 File Offset: 0x000054C8
	internal unsafe static int MySaveTiledFax(_SAVEDISPATCH* pDispatch, L_HFILE__* fd, _BITMAPHANDLE* pBitmap, _FAXTILEINFO* pTileInfo, byte* pNegCompression, uint uDummyBytes, int nBitsPerPixel, int nFormat, uint uFlags, method pFunction, void* lpUserData, uint* pSize, uint uEngFlags)
	{
		IFaxCodec faxCodec = new FaxCodec();
		IntPtr pFunction2 = new IntPtr(pFunction);
		IntPtr pTileInfo2 = new IntPtr((void*)pTileInfo);
		IntPtr pBitmap2 = new IntPtr((void*)pBitmap);
		IntPtr fd2 = new IntPtr((void*)fd);
		IntPtr pDispatch2 = new IntPtr((void*)pDispatch);
		return faxCodec.L_SaveTiledFax(pDispatch2, fd2, pBitmap2, pTileInfo2, pNegCompression, uDummyBytes, nBitsPerPixel, nFormat, uFlags, pFunction2, lpUserData, pSize, uEngFlags);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00006120 File Offset: 0x00005520
	internal unsafe static int MySaveRawFax(_SAVEDISPATCH* pDispatch, L_HFILE__* fd, _BITMAPHANDLE* pBitmap, int nBitsPerPixel, int nFormat, uint uFlags, method pFunction, void* lpUserData, uint* pSize, uint uEngFlags, method pfnIconCB, void* pIconData)
	{
		IFaxCodec faxCodec = new FaxCodec();
		IntPtr pfnIconCB2 = new IntPtr(pfnIconCB);
		IntPtr pFunction2 = new IntPtr(pFunction);
		IntPtr pBitmap2 = new IntPtr((void*)pBitmap);
		IntPtr fd2 = new IntPtr((void*)fd);
		IntPtr pDispatch2 = new IntPtr((void*)pDispatch);
		return faxCodec.L_SaveRawFax(pDispatch2, fd2, pBitmap2, nBitsPerPixel, nFormat, uFlags, pFunction2, lpUserData, pSize, uEngFlags, pfnIconCB2, pIconData);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<struct\u0020_BITMAPHANDLE,struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, _BITMAPHANDLE* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<struct\u0020tagRGBQUAD,struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, tagRGBQUAD* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020_CONVERSION_PARAMS>(_CONVERSION_PARAMS* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020TIFINFO>(TIFINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020tagL_RGBQUAD16>(tagL_RGBQUAD16* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020LOADDATA>(LOADDATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<float>(float* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<struct\u0020_SAVEDISPATCH,struct\u0020_SAVEDISPATCH>(_SAVEDISPATCH* dest, _SAVEDISPATCH* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020_SAVEFILEOPTION>(_SAVEFILEOPTION* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<struct\u0020TIFHEADER,struct\u0020TIFHEADER>(TIFHEADER* dest, TIFHEADER* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000274 RID: 628 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<struct\u0020_LOADDISPATCH,struct\u0020_LOADDISPATCH>(_LOADDISPATCH* dest, _LOADDISPATCH* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000275 RID: 629 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020_LOADFILEOPTION>(_LOADFILEOPTION* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000276 RID: 630 RVA: 0x000136AC File Offset: 0x00012AAC
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0001B21C File Offset: 0x0001A61C
	internal unsafe static int CallClrInit(void** pClrHandle, int nSrcFormat, int nDstFormat, _CONVERSION_PARAMS* pParams)
	{
		L_DllLoader<IColorConversionInternal> l_DllLoader = USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0];
		IntPtr pParams2 = new IntPtr((void*)pParams);
		return l_DllLoader.TheObject.L_ClrInit(pClrHandle, nSrcFormat, nDstFormat, pParams2);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x0001B248 File Offset: 0x0001A648
	internal unsafe static int CallClrConvert(void* ClrHandle, byte* pSrc, byte* pDst, int nWidth, int nHeight, int nInAlign, int nOutAlign)
	{
		return USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0].TheObject.L_ClrConvert(ClrHandle, pSrc, pDst, nWidth, nHeight, nInAlign, nOutAlign);
	}

	// Token: 0x06000279 RID: 633 RVA: 0x0001B270 File Offset: 0x0001A670
	internal unsafe static int CallClrFree(void* ClrHandle)
	{
		return USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0].TheObject.L_ClrFree(ClrHandle);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x0001B290 File Offset: 0x0001A690
	internal unsafe static int CallClrGetEmbeddedProfile(int nProfileIndex, byte* pProfileData, int* pnProfileSize)
	{
		return USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0].TheObject.L_ClrGetEmbeddedProfile(nProfileIndex, pProfileData, pnProfileSize);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x0002EDDC File Offset: 0x0002E1DC
	internal unsafe static void ??__E?A0x19e394fa@m_nLock@@YMXXZ()
	{
		<Module>.InitializeCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
		*(ref <Module>.?A0x19e394fa.m_nLock + 48) = 1;
		<Module>._atexit_m(ldftn(?A0x19e394fa.??__F?A0x19e394fa@m_nLock@@YMXXZ));
	}

	// Token: 0x0600027C RID: 636 RVA: 0x0002EE98 File Offset: 0x0002E298
	internal unsafe static void ??__F?A0x19e394fa@m_nLock@@YMXXZ()
	{
		<Module>.?A0x19e394fa.m_nLock = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
		*(ref <Module>.?A0x19e394fa.m_nLock + 48) = 0;
	}

	// Token: 0x0600027D RID: 637 RVA: 0x0001B2B4 File Offset: 0x0001A6B4
	internal unsafe static int LoadLTCLR(HINSTANCE__* hInstance)
	{
		int result = 1;
		if (*(ref <Module>.?A0x19e394fa.m_nLock + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
			*(ref <Module>.?A0x19e394fa.m_nLock + 48) = 1;
		}
		<Module>.EnterCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
		try
		{
			L_DllLoader<IColorConversionInternal> l_DllLoader = USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0];
			if (l_DllLoader.IsLoaded() == 0)
			{
				if (l_DllLoader.LoadWithPath(hInstance, (char*)(&<Module>.??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1FC@MMOLHDLM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC@)) == 0)
				{
					result = 0;
				}
				else if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_09BKLJEHAA@L_ClrInit?$AA@)) == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_09NIOFOCIC@L_ClrFree?$AA@)) == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0N@ENCJKBKJ@L_ClrConvert?$AA@)) == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BI@LFPKEDNC@L_ClrGetEmbeddedProfile?$AA@)) == 0)
				{
					l_DllLoader.Unload();
					result = 0;
				}
			}
		}
		finally
		{
			<Module>.LeaveCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
		}
		return result;
	}

	// Token: 0x0600027E RID: 638 RVA: 0x0001B388 File Offset: 0x0001A788
	internal unsafe static void FreeLTCLR()
	{
		if (*(ref <Module>.?A0x19e394fa.m_nLock + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
			*(ref <Module>.?A0x19e394fa.m_nLock + 48) = 1;
		}
		<Module>.EnterCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
		L_DllLoader<IColorConversionInternal> l_DllLoader = USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0];
		if (l_DllLoader.IsLoaded() != 0)
		{
			l_DllLoader.Unload();
		}
		<Module>.LeaveCriticalSection(ref <Module>.?A0x19e394fa.m_nLock + 8);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<void,int>(void* dest, int* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020char,int>(byte* dest, int* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<int,unsigned\u0020char>(int* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<struct\u0020_TIFF_TAG2,struct\u0020_TIFF_TAG2>(_TIFF_TAG2* dest, _TIFF_TAG2* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<int,void>(int* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020char,void>(byte* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<void,void>(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00001308 File Offset: 0x00000708
	internal unsafe static byte* L_ChrMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr((void*)dest, c, count);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00023928 File Offset: 0x00022D28
	internal unsafe static void L_MoveMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020char,char>(byte* dest, sbyte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00004A18 File Offset: 0x00003E18
	internal unsafe static void L_SetMemory<struct\u0020tagPROFILE>(tagPROFILE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000012D8 File Offset: 0x000006D8
	internal unsafe static int L_CompareMemory<unsigned\u0020char,char>(byte* dest, sbyte* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<void,struct\u0020_TIFF_TAG>(void* dest, _TIFF_TAG* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<struct\u0020_IFD,struct\u0020_IFD>(_IFD* dest, _IFD* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020int,void>(uint* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<void,unsigned\u0020char>(void* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00023928 File Offset: 0x00022D28
	internal unsafe static void L_MoveMemory<struct\u0020_TIFF_TAG2,struct\u0020_TIFF_TAG2>(_TIFF_TAG2* dest, _TIFF_TAG2* src, ulong count)
	{
		LtSystemExports.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020short,void>(ushort* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<double,void>(double* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020short,unsigned\u0020short>(ushort* dest, ushort* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00023910 File Offset: 0x00022D10
	internal unsafe static void L_CopyMemory<unsigned\u0020int,unsigned\u0020char>(uint* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00023940 File Offset: 0x00022D40
	internal unsafe static int DeleteFile(char* lpFileName)
	{
		return <Module>.DeleteFileW(lpFileName);
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00023954 File Offset: 0x00022D54
	internal unsafe static void Leave(LTCriticalSection* A_0)
	{
		<Module>.LeaveCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0002396C File Offset: 0x00022D6C
	internal unsafe static void Enter(LTCriticalSection* A_0)
	{
		if (*(A_0 + 48L) == 0)
		{
			<Module>.InitializeCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
			*(A_0 + 48L) = 1;
		}
		<Module>.EnterCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0002399C File Offset: 0x00022D9C
	internal unsafe static void {dtor}(LTCriticalSection* A_0)
	{
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
		*(A_0 + 48L) = 0;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x000239C0 File Offset: 0x00022DC0
	internal unsafe static void* __vecDelDtor(LTCriticalSection* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			LTCriticalSection* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 56UL, *ptr, ldftn(LTCriticalSection.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
		*(A_0 + 48L) = 0;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00023A18 File Offset: 0x00022E18
	internal unsafe static LTCriticalSection* {ctor}(LTCriticalSection* A_0)
	{
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		if (*(A_0 + 48L) == 0)
		{
			<Module>.InitializeCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
			*(A_0 + 48L) = 1;
		}
		return A_0;
	}

	// Token: 0x0600029A RID: 666 RVA: 0x0002C358 File Offset: 0x0002B758
	internal unsafe static int ManagedInfoCheck(_INFODISPATCH* pDispatch, tagEMBEDDED_FILTER filter)
	{
		L_DllLoader<ICodec> l_DllLoader = EmbeddedLoaders.g_aLoaders[(int)filter];
		if (l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_07HANJJKBO@fltInfo?$AA@)) == 0)
		{
			return 0;
		}
		IntPtr dispatch = new IntPtr((void*)pDispatch);
		return l_DllLoader.TheObject.fltInfo(dispatch);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x000012D8 File Offset: 0x000006D8
	internal unsafe static int L_CompareMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0002D9FC File Offset: 0x0002CDFC
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x0600029D RID: 669 RVA: 0x0002D850 File Offset: 0x0002CC50
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x0600029E RID: 670 RVA: 0x0002D864 File Offset: 0x0002CC64
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x0600029F RID: 671 RVA: 0x0002E95C File Offset: 0x0002DD5C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x060002A0 RID: 672 RVA: 0x0002EA10 File Offset: 0x0002DE10
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x060002A1 RID: 673 RVA: 0x0002E9FE File Offset: 0x0002DDFE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x060002A2 RID: 674 RVA: 0x0002EA0A File Offset: 0x0002DE0A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x060002A3 RID: 675 RVA: 0x0002E9F8 File Offset: 0x0002DDF8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x060002A4 RID: 676 RVA: 0x0002EA04 File Offset: 0x0002DE04
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x060002A5 RID: 677 RVA: 0x0002E9F2 File Offset: 0x0002DDF2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x060002A6 RID: 678 RVA: 0x0002E9E6 File Offset: 0x0002DDE6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x060002A7 RID: 679 RVA: 0x0002D918 File Offset: 0x0002CD18
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void terminate();

	// Token: 0x060002A8 RID: 680 RVA: 0x0002D758 File Offset: 0x0002CB58
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x060002A9 RID: 681 RVA: 0x0002D84A File Offset: 0x0002CC4A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x060002AA RID: 682 RVA: 0x0002D844 File Offset: 0x0002CC44
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x060002AB RID: 683 RVA: 0x0002E9EC File Offset: 0x0002DDEC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x060002AC RID: 684 RVA: 0x00005A20 File Offset: 0x00004E20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltCompact(_COMPACTDISPATCH*);

	// Token: 0x060002AD RID: 685 RVA: 0x00005F60 File Offset: 0x00005360
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void MyEnterCriticalSection();

	// Token: 0x060002AE RID: 686 RVA: 0x00005FB0 File Offset: 0x000053B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void MyLeaveCriticalSection();

	// Token: 0x060002AF RID: 687 RVA: 0x0000B2D0 File Offset: 0x0000A6D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoadTIF(_LOADDISPATCH*);

	// Token: 0x060002B0 RID: 688 RVA: 0x0000C620 File Offset: 0x0000BA20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoadCMYKArrayTIF(_LOADCMYKARRAYDISPATCH*);

	// Token: 0x060002B1 RID: 689 RVA: 0x000103D0 File Offset: 0x0000F7D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveTIF(_SAVEDISPATCH*);

	// Token: 0x060002B2 RID: 690 RVA: 0x00010650 File Offset: 0x0000FA50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveCMYKArrayTIF(_SAVECMYKARRAYDISPATCH*);

	// Token: 0x060002B3 RID: 691 RVA: 0x00012D70 File Offset: 0x00012170
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltGetStampTIF(_GETSTAMPDISPATCH*);

	// Token: 0x060002B4 RID: 692 RVA: 0x00012E30 File Offset: 0x00012230
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltStartSaveDataTIF(_SAVEDATADISPATCH*);

	// Token: 0x060002B5 RID: 693 RVA: 0x000130C0 File Offset: 0x000124C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveDataTIF(_SAVEDATADISPATCH*);

	// Token: 0x060002B6 RID: 694 RVA: 0x00013120 File Offset: 0x00012520
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltStopSaveDataTIF(_SAVEDATADISPATCH*);

	// Token: 0x060002B7 RID: 695 RVA: 0x00013220 File Offset: 0x00012620
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSetCommentTIF(_SETCOMMENTDISPATCH*);

	// Token: 0x060002B8 RID: 696 RVA: 0x000132D0 File Offset: 0x000126D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int TifSaveRegion(_SAVEDISPATCH*, TIFHEADER*, _BITMAPHANDLE*, _TIFF_TAG*, uint*);

	// Token: 0x060002B9 RID: 697 RVA: 0x000134F0 File Offset: 0x000128F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int TifLoadRegion(_LOADDISPATCH*, _FILEINFO*, uint);

	// Token: 0x060002BA RID: 698 RVA: 0x0002E980 File Offset: 0x0002DD80
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteColorTransform(void*);

	// Token: 0x060002BB RID: 699 RVA: 0x0002E9C2 File Offset: 0x0002DDC2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetRect(tagRECT*, int, int, int, int);

	// Token: 0x060002BC RID: 700 RVA: 0x000145B0 File Offset: 0x000139B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltDeletePageTIF(_DELETEPAGEDISPATCH*);

	// Token: 0x060002BD RID: 701 RVA: 0x00018C50 File Offset: 0x00018050
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSetTagTIF(_SETTAGDISPATCH*);

	// Token: 0x060002BE RID: 702 RVA: 0x00018D00 File Offset: 0x00018100
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSetGeoKeyTIF(_SETGEOKEYDISPATCH*);

	// Token: 0x060002BF RID: 703 RVA: 0x00023480 File Offset: 0x00022880
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltEnumGeoKeysTIF(_ENUMGEOKEYSDISPATCH*);

	// Token: 0x060002C0 RID: 704 RVA: 0x0002E9BC File Offset: 0x0002DDBC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteFileW(char*);

	// Token: 0x060002C1 RID: 705 RVA: 0x0002E998 File Offset: 0x0002DD98
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int TranslateColors(void*, tagCOLOR*, uint, COLORTYPE, tagCOLOR*, COLORTYPE);

	// Token: 0x060002C2 RID: 706 RVA: 0x0002E992 File Offset: 0x0002DD92
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int CloseColorProfile(void*);

	// Token: 0x060002C3 RID: 707 RVA: 0x0002E98C File Offset: 0x0002DD8C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateMultiProfileTransform(void**, uint, uint*, uint, uint, uint);

	// Token: 0x060002C4 RID: 708 RVA: 0x0002E986 File Offset: 0x0002DD86
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* OpenColorProfileW(tagPROFILE*, uint, uint, uint);

	// Token: 0x060002C5 RID: 709 RVA: 0x0002E9B6 File Offset: 0x0002DDB6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void LeaveCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x060002C6 RID: 710 RVA: 0x0002E9B0 File Offset: 0x0002DDB0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void EnterCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x060002C7 RID: 711 RVA: 0x0002E9CE File Offset: 0x0002DDCE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete[](void*);

	// Token: 0x060002C8 RID: 712 RVA: 0x0002E9AA File Offset: 0x0002DDAA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void DeleteCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x060002C9 RID: 713 RVA: 0x0002D546 File Offset: 0x0002C946
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete(void*);

	// Token: 0x060002CA RID: 714 RVA: 0x0002E9A4 File Offset: 0x0002DDA4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void InitializeCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x060002CB RID: 715 RVA: 0x0002E99E File Offset: 0x0002DD9E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetLastError();

	// Token: 0x060002CC RID: 716 RVA: 0x0002E9C8 File Offset: 0x0002DDC8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void qsort(void*, ulong, ulong, method);

	// Token: 0x060002CD RID: 717 RVA: 0x0002C3E0 File Offset: 0x0002B7E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltInfoTIF(_INFODISPATCH*);

	// Token: 0x060002CE RID: 718 RVA: 0x0002CF60 File Offset: 0x0002C360
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltCommentTIF(_COMMENTDISPATCH*);

	// Token: 0x060002CF RID: 719 RVA: 0x0002D030 File Offset: 0x0002C430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltGetTagTIF(_GETTAGDISPATCH*);

	// Token: 0x060002D0 RID: 720 RVA: 0x0002E9E0 File Offset: 0x0002DDE0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscpy_s(char*, ulong, char*);

	// Token: 0x060002D1 RID: 721 RVA: 0x0002E9DA File Offset: 0x0002DDDA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern ulong strcspn(sbyte*, sbyte*);

	// Token: 0x060002D2 RID: 722 RVA: 0x0002E9D4 File Offset: 0x0002DDD4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _memicmp(void*, void*, ulong);

	// Token: 0x04000001 RID: 1 RVA: 0x000322A0 File Offset: 0x000310A0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x000322A8 File Offset: 0x000310A8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x00032260 File Offset: 0x00031060
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x00032258 File Offset: 0x00031058
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x00032240 File Offset: 0x00031040
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x00032278 File Offset: 0x00031078
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x00032280 File Offset: 0x00031080
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x00032268 File Offset: 0x00031068
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x000322B0 File Offset: 0x000310B0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x00032250 File Offset: 0x00031050
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x00032248 File Offset: 0x00031048
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x0006DA53 File Offset: 0x0006C253
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x0006DA50 File Offset: 0x0006C250
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x0006DA51 File Offset: 0x0006C251
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x0006DA4C File Offset: 0x0006C24C
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x000322DC File Offset: 0x000310DC
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x000322E0 File Offset: 0x000310E0
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x0006803C File Offset: 0x0006683C
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x000322D8 File Offset: 0x000310D8
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x000322E4 File Offset: 0x000310E4
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x000322E8 File Offset: 0x000310E8
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x00068038 File Offset: 0x00066838
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x0006DA52 File Offset: 0x0006C252
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x00032288 File Offset: 0x00031088
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x00032270 File Offset: 0x00031070
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x00068048 File Offset: 0x00066848
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x00068058 File Offset: 0x00066858
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x00068068 File Offset: 0x00066868
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x00068078 File Offset: 0x00066878
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x00068088 File Offset: 0x00066888
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x00068098 File Offset: 0x00066898
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x000680A8 File Offset: 0x000668A8
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x000680B8 File Offset: 0x000668B8
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x000680C8 File Offset: 0x000668C8
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x000680D8 File Offset: 0x000668D8
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x000680E8 File Offset: 0x000668E8
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x00068188 File Offset: 0x00066988
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x00068198 File Offset: 0x00066998
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x000681A8 File Offset: 0x000669A8
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x000681B8 File Offset: 0x000669B8
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x000681C8 File Offset: 0x000669C8
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x000681D8 File Offset: 0x000669D8
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x000681E8 File Offset: 0x000669E8
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x000680F8 File Offset: 0x000668F8
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x00068108 File Offset: 0x00066908
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x00068118 File Offset: 0x00066918
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x00068128 File Offset: 0x00066928
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x00068138 File Offset: 0x00066938
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x000681F8 File Offset: 0x000669F8
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x00068228 File Offset: 0x00066A28
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x00068208 File Offset: 0x00066A08
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x00068218 File Offset: 0x00066A18
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x00068148 File Offset: 0x00066948
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x00068158 File Offset: 0x00066958
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x00068168 File Offset: 0x00066968
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x00068178 File Offset: 0x00066978
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x000322F0 File Offset: 0x000310F0
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x000322F8 File Offset: 0x000310F8
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66 RVA: 0x00068290 File Offset: 0x00066A90
	public static method __m2mep@??_M@$$FYMXPEAX_KHP6MX0@Z@Z;

	// Token: 0x04000043 RID: 67 RVA: 0x00068270 File Offset: 0x00066A70
	public static method __m2mep@?ArrayUnwindFilter@?A0xb1e1c3ea@@$$FYAHPEAU_EXCEPTION_POINTERS@@@Z;

	// Token: 0x04000044 RID: 68 RVA: 0x00068280 File Offset: 0x00066A80
	public static method __m2mep@?__ArrayUnwind@@$$FYMXPEAX_KHP6MX0@Z@Z;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000046 RID: 70
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000047 RID: 71 RVA: 0x0006DC38 File Offset: 0x0006C438
	internal static ulong __exit_list_size;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000049 RID: 73 RVA: 0x0006DC28 File Offset: 0x0006C428
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x0400004A RID: 74 RVA: 0x0006DC30 File Offset: 0x0006C430
	internal unsafe static method* __onexitend_m;

	// Token: 0x0400004B RID: 75
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x0400004C RID: 76
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004D RID: 77 RVA: 0x000682A0 File Offset: 0x00066AA0
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x000683A0 File Offset: 0x00066BA0
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004F RID: 79 RVA: 0x000682B0 File Offset: 0x00066AB0
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x04000050 RID: 80 RVA: 0x000682C0 File Offset: 0x00066AC0
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x04000051 RID: 81 RVA: 0x000682D0 File Offset: 0x00066AD0
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x000682E0 File Offset: 0x00066AE0
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x000683B0 File Offset: 0x00066BB0
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x000682F0 File Offset: 0x00066AF0
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x00068300 File Offset: 0x00066B00
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x00068310 File Offset: 0x00066B10
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x00068320 File Offset: 0x00066B20
	public static method __m2mep@?__global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x00068330 File Offset: 0x00066B30
	public static method __m2mep@?__global_unlock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000059 RID: 89 RVA: 0x000683C0 File Offset: 0x00066BC0
	public static method __m2mep@?__alloc_global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x00068340 File Offset: 0x00066B40
	public static method __m2mep@?__dealloc_global_lock@?A0x27fb6efc@@$$FYAXXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x00068350 File Offset: 0x00066B50
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x00068360 File Offset: 0x00066B60
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005D RID: 93 RVA: 0x000683D0 File Offset: 0x00066BD0
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x000683E0 File Offset: 0x00066BE0
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005F RID: 95 RVA: 0x00068370 File Offset: 0x00066B70
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x000683F0 File Offset: 0x00066BF0
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x04000061 RID: 97 RVA: 0x00068380 File Offset: 0x00066B80
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x04000062 RID: 98 RVA: 0x00068400 File Offset: 0x00066C00
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x00068390 File Offset: 0x00066B90
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000064 RID: 100 RVA: 0x00068410 File Offset: 0x00066C10
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x00068420 File Offset: 0x00066C20
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x00068430 File Offset: 0x00066C30
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000067 RID: 103 RVA: 0x00068450 File Offset: 0x00066C50
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x00068440 File Offset: 0x00066C40
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x00068460 File Offset: 0x00066C60
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x0400006A RID: 106 RVA: 0x00068470 File Offset: 0x00066C70
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x0400006B RID: 107 RVA: 0x00068480 File Offset: 0x00066C80
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x0400006C RID: 108 RVA: 0x00032348 File Offset: 0x00031148
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x0400006D RID: 109 RVA: 0x0006DD58 File Offset: 0x0006C558
	internal static int __@@_PchSym_@00@UovzwBFUwlgmvgUurogvihUgruUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x0400006E RID: 110 RVA: 0x0006E7C8 File Offset: 0x0006CFC8
	internal static double LT_NaN;

	// Token: 0x0400006F RID: 111 RVA: 0x000324B0 File Offset: 0x000312B0
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x04000070 RID: 112 RVA: 0x00032290 File Offset: 0x00031090
	internal static method LT_NaN$initializer$;

	// Token: 0x04000071 RID: 113 RVA: 0x0006AC28 File Offset: 0x00069428
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x04000072 RID: 114 RVA: 0x0006D5F8 File Offset: 0x0006BDF8
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000073 RID: 115 RVA: 0x0006D5E8 File Offset: 0x0006BDE8
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000074 RID: 116 RVA: 0x0006D5D8 File Offset: 0x0006BDD8
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x04000075 RID: 117 RVA: 0x0006D5C8 File Offset: 0x0006BDC8
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x04000076 RID: 118 RVA: 0x0006D5B8 File Offset: 0x0006BDB8
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000077 RID: 119 RVA: 0x0006D5A8 File Offset: 0x0006BDA8
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000078 RID: 120 RVA: 0x0006D598 File Offset: 0x0006BD98
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x04000079 RID: 121 RVA: 0x0006D588 File Offset: 0x0006BD88
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x0006D578 File Offset: 0x0006BD78
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x0006D568 File Offset: 0x0006BD68
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x0006D558 File Offset: 0x0006BD58
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x0006D548 File Offset: 0x0006BD48
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x0006D538 File Offset: 0x0006BD38
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x0006D528 File Offset: 0x0006BD28
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x0006D518 File Offset: 0x0006BD18
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x0006D508 File Offset: 0x0006BD08
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x0006D4F8 File Offset: 0x0006BCF8
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x0006D4E8 File Offset: 0x0006BCE8
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x0006D4D8 File Offset: 0x0006BCD8
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x0006D4C8 File Offset: 0x0006BCC8
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x0006D4B8 File Offset: 0x0006BCB8
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x0006D4A8 File Offset: 0x0006BCA8
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x0006D498 File Offset: 0x0006BC98
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x0006D488 File Offset: 0x0006BC88
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x0006D478 File Offset: 0x0006BC78
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x0006D468 File Offset: 0x0006BC68
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x0006D458 File Offset: 0x0006BC58
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x0006D448 File Offset: 0x0006BC48
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x0006D438 File Offset: 0x0006BC38
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x0006D428 File Offset: 0x0006BC28
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x0006D418 File Offset: 0x0006BC18
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x0006D408 File Offset: 0x0006BC08
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x0006D3F8 File Offset: 0x0006BBF8
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x0006D3E8 File Offset: 0x0006BBE8
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x0006D3D8 File Offset: 0x0006BBD8
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x0006D3C8 File Offset: 0x0006BBC8
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x0006D3B8 File Offset: 0x0006BBB8
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x0006D3A8 File Offset: 0x0006BBA8
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x0006D398 File Offset: 0x0006BB98
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x0006D388 File Offset: 0x0006BB88
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x0006D378 File Offset: 0x0006BB78
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x0006D368 File Offset: 0x0006BB68
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x0006D358 File Offset: 0x0006BB58
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x0006D348 File Offset: 0x0006BB48
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x0006D338 File Offset: 0x0006BB38
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x0006D328 File Offset: 0x0006BB28
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x0006D318 File Offset: 0x0006BB18
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x0006D308 File Offset: 0x0006BB08
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x0006D2F8 File Offset: 0x0006BAF8
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x0006D2E8 File Offset: 0x0006BAE8
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x0006D2D8 File Offset: 0x0006BAD8
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x0006D2C8 File Offset: 0x0006BAC8
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x0006D2B8 File Offset: 0x0006BAB8
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x0006D2A8 File Offset: 0x0006BAA8
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x0006D298 File Offset: 0x0006BA98
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x0006D288 File Offset: 0x0006BA88
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x0006D278 File Offset: 0x0006BA78
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x0006D268 File Offset: 0x0006BA68
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x0006D258 File Offset: 0x0006BA58
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x0006D248 File Offset: 0x0006BA48
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x0006D238 File Offset: 0x0006BA38
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x0006D228 File Offset: 0x0006BA28
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x0006D218 File Offset: 0x0006BA18
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x0006D208 File Offset: 0x0006BA08
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x0006D1F8 File Offset: 0x0006B9F8
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x0006D1E8 File Offset: 0x0006B9E8
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x0006D1D8 File Offset: 0x0006B9D8
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x0006D1C8 File Offset: 0x0006B9C8
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x0006D1B8 File Offset: 0x0006B9B8
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x0006D1A8 File Offset: 0x0006B9A8
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x0006D198 File Offset: 0x0006B998
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x0006D188 File Offset: 0x0006B988
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x0006D178 File Offset: 0x0006B978
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x0006D168 File Offset: 0x0006B968
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x0006D158 File Offset: 0x0006B958
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x0006D148 File Offset: 0x0006B948
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x0006D138 File Offset: 0x0006B938
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x0006D128 File Offset: 0x0006B928
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x0006D118 File Offset: 0x0006B918
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x0006D108 File Offset: 0x0006B908
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x0006D0F8 File Offset: 0x0006B8F8
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x0006D0E8 File Offset: 0x0006B8E8
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x0006D0D8 File Offset: 0x0006B8D8
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x0006D0C8 File Offset: 0x0006B8C8
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x0006D0B8 File Offset: 0x0006B8B8
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x0006D0A8 File Offset: 0x0006B8A8
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x0006D098 File Offset: 0x0006B898
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x0006D088 File Offset: 0x0006B888
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x0006D078 File Offset: 0x0006B878
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x0006D068 File Offset: 0x0006B868
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x0006D058 File Offset: 0x0006B858
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x0006D048 File Offset: 0x0006B848
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x0006D038 File Offset: 0x0006B838
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x0006D028 File Offset: 0x0006B828
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x0006D018 File Offset: 0x0006B818
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x0006D008 File Offset: 0x0006B808
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x0006CFF8 File Offset: 0x0006B7F8
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x0006CFE8 File Offset: 0x0006B7E8
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x0006CFD8 File Offset: 0x0006B7D8
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x0006CFC8 File Offset: 0x0006B7C8
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x0006CFB8 File Offset: 0x0006B7B8
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x0006CFA8 File Offset: 0x0006B7A8
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x0006CF98 File Offset: 0x0006B798
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x0006CF88 File Offset: 0x0006B788
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x0006CF78 File Offset: 0x0006B778
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x0006CF68 File Offset: 0x0006B768
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x0006CF58 File Offset: 0x0006B758
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x0006CF48 File Offset: 0x0006B748
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x0006CF38 File Offset: 0x0006B738
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x0006CF28 File Offset: 0x0006B728
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x0006CF18 File Offset: 0x0006B718
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x0006CF08 File Offset: 0x0006B708
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x0006CEF8 File Offset: 0x0006B6F8
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x0006CEE8 File Offset: 0x0006B6E8
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x0006CED8 File Offset: 0x0006B6D8
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x0006CEC8 File Offset: 0x0006B6C8
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x0006CEB8 File Offset: 0x0006B6B8
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x0006CEA8 File Offset: 0x0006B6A8
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x0006CE98 File Offset: 0x0006B698
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x0006CE88 File Offset: 0x0006B688
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x0006CE78 File Offset: 0x0006B678
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000EB RID: 235 RVA: 0x0006CE68 File Offset: 0x0006B668
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x0006CE58 File Offset: 0x0006B658
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x0006CE48 File Offset: 0x0006B648
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EE RID: 238 RVA: 0x0006CE38 File Offset: 0x0006B638
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x0006CE28 File Offset: 0x0006B628
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x0006CE18 File Offset: 0x0006B618
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x0006CE08 File Offset: 0x0006B608
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x0006CDF8 File Offset: 0x0006B5F8
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x0006CDE8 File Offset: 0x0006B5E8
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F4 RID: 244 RVA: 0x0006CDD8 File Offset: 0x0006B5D8
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x0006CDC8 File Offset: 0x0006B5C8
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x0006CDB8 File Offset: 0x0006B5B8
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F7 RID: 247 RVA: 0x0006CDA8 File Offset: 0x0006B5A8
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F8 RID: 248 RVA: 0x0006CD98 File Offset: 0x0006B598
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F9 RID: 249 RVA: 0x0006CD88 File Offset: 0x0006B588
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x0006CD78 File Offset: 0x0006B578
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000FB RID: 251 RVA: 0x0006CD68 File Offset: 0x0006B568
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000FC RID: 252 RVA: 0x0006CD58 File Offset: 0x0006B558
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x0006CD48 File Offset: 0x0006B548
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x0006CD38 File Offset: 0x0006B538
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x0006CD28 File Offset: 0x0006B528
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x0006CD18 File Offset: 0x0006B518
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x0006CD08 File Offset: 0x0006B508
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x0006CCF8 File Offset: 0x0006B4F8
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000103 RID: 259 RVA: 0x0006CCE8 File Offset: 0x0006B4E8
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x0006CCD8 File Offset: 0x0006B4D8
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x0006CCC8 File Offset: 0x0006B4C8
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000106 RID: 262 RVA: 0x0006CCB8 File Offset: 0x0006B4B8
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x0006CCA8 File Offset: 0x0006B4A8
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x0006CC98 File Offset: 0x0006B498
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x0006CC88 File Offset: 0x0006B488
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x0006CC78 File Offset: 0x0006B478
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x0006CC68 File Offset: 0x0006B468
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x0006CC58 File Offset: 0x0006B458
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x0006CC48 File Offset: 0x0006B448
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x0006CC38 File Offset: 0x0006B438
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x0006CC28 File Offset: 0x0006B428
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x0006CC18 File Offset: 0x0006B418
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x0006CC08 File Offset: 0x0006B408
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x0006CBF8 File Offset: 0x0006B3F8
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x0006CBE8 File Offset: 0x0006B3E8
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x0006CBD8 File Offset: 0x0006B3D8
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x0006CBC8 File Offset: 0x0006B3C8
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x0006CBB8 File Offset: 0x0006B3B8
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x0006CBA8 File Offset: 0x0006B3A8
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x0006CB98 File Offset: 0x0006B398
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x0006CB88 File Offset: 0x0006B388
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x0006CB78 File Offset: 0x0006B378
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x0006CB68 File Offset: 0x0006B368
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x0006CB58 File Offset: 0x0006B358
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x0006CB48 File Offset: 0x0006B348
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x0006CB38 File Offset: 0x0006B338
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x0006CB28 File Offset: 0x0006B328
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x0006CB18 File Offset: 0x0006B318
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x0006CB08 File Offset: 0x0006B308
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x0006CAF8 File Offset: 0x0006B2F8
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x0006CAE8 File Offset: 0x0006B2E8
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x0006CAD8 File Offset: 0x0006B2D8
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x0006CAC8 File Offset: 0x0006B2C8
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x0006CAB8 File Offset: 0x0006B2B8
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x0006CAA8 File Offset: 0x0006B2A8
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x0006CA98 File Offset: 0x0006B298
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x0006CA88 File Offset: 0x0006B288
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x0006CA78 File Offset: 0x0006B278
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x0006CA68 File Offset: 0x0006B268
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x0006CA58 File Offset: 0x0006B258
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x0006CA48 File Offset: 0x0006B248
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x0006CA38 File Offset: 0x0006B238
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x0006CA28 File Offset: 0x0006B228
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x0006CA18 File Offset: 0x0006B218
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x0006CA08 File Offset: 0x0006B208
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x04000132 RID: 306 RVA: 0x0006C9F8 File Offset: 0x0006B1F8
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x0006C9E8 File Offset: 0x0006B1E8
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x0006C9D8 File Offset: 0x0006B1D8
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000135 RID: 309 RVA: 0x0006C9C8 File Offset: 0x0006B1C8
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x0006C9B8 File Offset: 0x0006B1B8
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000137 RID: 311 RVA: 0x0006C9A8 File Offset: 0x0006B1A8
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x0006C998 File Offset: 0x0006B198
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x0006C988 File Offset: 0x0006B188
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x0400013A RID: 314 RVA: 0x0006C978 File Offset: 0x0006B178
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x0006C968 File Offset: 0x0006B168
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x0006C958 File Offset: 0x0006B158
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x0006C948 File Offset: 0x0006B148
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x0006C938 File Offset: 0x0006B138
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013F RID: 319 RVA: 0x0006C928 File Offset: 0x0006B128
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x0006C918 File Offset: 0x0006B118
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x0006C908 File Offset: 0x0006B108
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x04000142 RID: 322 RVA: 0x0006C8F8 File Offset: 0x0006B0F8
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x0006C8E8 File Offset: 0x0006B0E8
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x0006C8D8 File Offset: 0x0006B0D8
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x0006C8C8 File Offset: 0x0006B0C8
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x0006C8B8 File Offset: 0x0006B0B8
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x0006C8A8 File Offset: 0x0006B0A8
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x0006C898 File Offset: 0x0006B098
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x0006C888 File Offset: 0x0006B088
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x0006C878 File Offset: 0x0006B078
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x0006C868 File Offset: 0x0006B068
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x0006C858 File Offset: 0x0006B058
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x0006C848 File Offset: 0x0006B048
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x0006C838 File Offset: 0x0006B038
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x0006C828 File Offset: 0x0006B028
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x0006C818 File Offset: 0x0006B018
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x0006C808 File Offset: 0x0006B008
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x0006C7F8 File Offset: 0x0006AFF8
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x0006C7E8 File Offset: 0x0006AFE8
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x0006C7D8 File Offset: 0x0006AFD8
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x0006C7C8 File Offset: 0x0006AFC8
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x0006C7B8 File Offset: 0x0006AFB8
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x0006C7A8 File Offset: 0x0006AFA8
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x0006C798 File Offset: 0x0006AF98
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x0006C788 File Offset: 0x0006AF88
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x0006C778 File Offset: 0x0006AF78
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x0006C768 File Offset: 0x0006AF68
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x0006C758 File Offset: 0x0006AF58
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x0006C748 File Offset: 0x0006AF48
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x0006C738 File Offset: 0x0006AF38
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x0006C728 File Offset: 0x0006AF28
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x0006C718 File Offset: 0x0006AF18
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x0006C708 File Offset: 0x0006AF08
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x0006C6F8 File Offset: 0x0006AEF8
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x0006C6E8 File Offset: 0x0006AEE8
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x0006C6D8 File Offset: 0x0006AED8
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x0006C6C8 File Offset: 0x0006AEC8
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x0006C6B8 File Offset: 0x0006AEB8
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x0006C6A8 File Offset: 0x0006AEA8
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x0006C698 File Offset: 0x0006AE98
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x0006C688 File Offset: 0x0006AE88
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x0006C678 File Offset: 0x0006AE78
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x0006C668 File Offset: 0x0006AE68
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x0006C658 File Offset: 0x0006AE58
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x0006C648 File Offset: 0x0006AE48
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x0006C638 File Offset: 0x0006AE38
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x0006C628 File Offset: 0x0006AE28
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x0006C618 File Offset: 0x0006AE18
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x0006C608 File Offset: 0x0006AE08
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x0006C5F8 File Offset: 0x0006ADF8
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x0006C5E8 File Offset: 0x0006ADE8
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x0006C5D8 File Offset: 0x0006ADD8
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x0006C5C8 File Offset: 0x0006ADC8
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x0006C5B8 File Offset: 0x0006ADB8
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x0006C5A8 File Offset: 0x0006ADA8
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x0006C598 File Offset: 0x0006AD98
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x0006C588 File Offset: 0x0006AD88
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x0006C578 File Offset: 0x0006AD78
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x0006C568 File Offset: 0x0006AD68
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x0006C558 File Offset: 0x0006AD58
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x0006C548 File Offset: 0x0006AD48
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x0006C538 File Offset: 0x0006AD38
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x0006C528 File Offset: 0x0006AD28
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x0006C518 File Offset: 0x0006AD18
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x0006C508 File Offset: 0x0006AD08
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x0006C4F8 File Offset: 0x0006ACF8
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x0006C4E8 File Offset: 0x0006ACE8
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x0006C4D8 File Offset: 0x0006ACD8
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x0006C4C8 File Offset: 0x0006ACC8
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x0006C4B8 File Offset: 0x0006ACB8
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x0006C4A8 File Offset: 0x0006ACA8
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x0006C498 File Offset: 0x0006AC98
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x0006C488 File Offset: 0x0006AC88
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x0006C478 File Offset: 0x0006AC78
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x0006C468 File Offset: 0x0006AC68
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x0006C458 File Offset: 0x0006AC58
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x0006C448 File Offset: 0x0006AC48
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x0006C438 File Offset: 0x0006AC38
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x0006C428 File Offset: 0x0006AC28
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x0006C418 File Offset: 0x0006AC18
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x0006C408 File Offset: 0x0006AC08
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x0006C3F8 File Offset: 0x0006ABF8
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x0006C3E8 File Offset: 0x0006ABE8
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x0006C3D8 File Offset: 0x0006ABD8
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x0006C3C8 File Offset: 0x0006ABC8
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x0006C3B8 File Offset: 0x0006ABB8
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x0006C3A8 File Offset: 0x0006ABA8
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x0006C398 File Offset: 0x0006AB98
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x0006C388 File Offset: 0x0006AB88
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x0006C378 File Offset: 0x0006AB78
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x0006C368 File Offset: 0x0006AB68
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x0006C358 File Offset: 0x0006AB58
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x0006C348 File Offset: 0x0006AB48
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x0006C338 File Offset: 0x0006AB38
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x0006C328 File Offset: 0x0006AB28
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x0006C318 File Offset: 0x0006AB18
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x0006C308 File Offset: 0x0006AB08
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x0006C2F8 File Offset: 0x0006AAF8
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x0006C2E8 File Offset: 0x0006AAE8
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A4 RID: 420 RVA: 0x0006C2D8 File Offset: 0x0006AAD8
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x0006C2C8 File Offset: 0x0006AAC8
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x0006C2B8 File Offset: 0x0006AAB8
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A7 RID: 423 RVA: 0x0006C2A8 File Offset: 0x0006AAA8
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x0006C298 File Offset: 0x0006AA98
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x0006C288 File Offset: 0x0006AA88
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x0006C278 File Offset: 0x0006AA78
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x0006C268 File Offset: 0x0006AA68
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x0006C258 File Offset: 0x0006AA58
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x0006C248 File Offset: 0x0006AA48
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x0006C238 File Offset: 0x0006AA38
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x0006C228 File Offset: 0x0006AA28
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x0006C218 File Offset: 0x0006AA18
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x0006C208 File Offset: 0x0006AA08
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x0006C1F8 File Offset: 0x0006A9F8
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x0006C1E8 File Offset: 0x0006A9E8
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x0006C1D8 File Offset: 0x0006A9D8
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x0006C1C8 File Offset: 0x0006A9C8
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x0006C1B8 File Offset: 0x0006A9B8
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x0006C1A8 File Offset: 0x0006A9A8
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x0006C198 File Offset: 0x0006A998
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x0006C188 File Offset: 0x0006A988
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x0006C178 File Offset: 0x0006A978
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x0006C168 File Offset: 0x0006A968
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x0006C158 File Offset: 0x0006A958
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x0006C148 File Offset: 0x0006A948
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x0006C138 File Offset: 0x0006A938
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x0006C128 File Offset: 0x0006A928
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x0006C118 File Offset: 0x0006A918
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x0006C108 File Offset: 0x0006A908
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x0006C0F8 File Offset: 0x0006A8F8
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x0006C0E8 File Offset: 0x0006A8E8
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x0006C0D8 File Offset: 0x0006A8D8
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x0006C0C8 File Offset: 0x0006A8C8
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C6 RID: 454 RVA: 0x0006C0B8 File Offset: 0x0006A8B8
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x0006C0A8 File Offset: 0x0006A8A8
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x0006C098 File Offset: 0x0006A898
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C9 RID: 457 RVA: 0x0006C088 File Offset: 0x0006A888
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x0006C078 File Offset: 0x0006A878
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001CB RID: 459 RVA: 0x0006C068 File Offset: 0x0006A868
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x0006C058 File Offset: 0x0006A858
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x0006C048 File Offset: 0x0006A848
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CE RID: 462 RVA: 0x0006C038 File Offset: 0x0006A838
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x0006C028 File Offset: 0x0006A828
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x0006C018 File Offset: 0x0006A818
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x0006C008 File Offset: 0x0006A808
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x0006BFF8 File Offset: 0x0006A7F8
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x0006BFE8 File Offset: 0x0006A7E8
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x0006BFD8 File Offset: 0x0006A7D8
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x0006BFC8 File Offset: 0x0006A7C8
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x0006BFB8 File Offset: 0x0006A7B8
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x0006BFA8 File Offset: 0x0006A7A8
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x0006BF98 File Offset: 0x0006A798
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x0006BF88 File Offset: 0x0006A788
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x0006BF78 File Offset: 0x0006A778
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x0006BF68 File Offset: 0x0006A768
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x0006BF58 File Offset: 0x0006A758
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x0006BF48 File Offset: 0x0006A748
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x0006BF38 File Offset: 0x0006A738
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x0006BF28 File Offset: 0x0006A728
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x0006BF18 File Offset: 0x0006A718
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x0006BF08 File Offset: 0x0006A708
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x0006BEF8 File Offset: 0x0006A6F8
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x0006BEE8 File Offset: 0x0006A6E8
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x0006BED8 File Offset: 0x0006A6D8
	public static method __m2mep@?L_CopyMetaBitmap@@$$J0YAHPEAU_METABITMAP@@0@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x0006BEC8 File Offset: 0x0006A6C8
	public static method __m2mep@?L_CopyMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU1@H@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x0006BEB8 File Offset: 0x0006A6B8
	public static method __m2mep@?L_DeleteMetaBitmap@@$$J0YAXPEAU_METABITMAP@@@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x0006BEA8 File Offset: 0x0006A6A8
	public static method __m2mep@?L_GetMetafileInfo@@$$J0YAHPEAUHMETAFILE__@@PEAU_METABITMAP@@@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x0006BE98 File Offset: 0x0006A698
	public static method __m2mep@?L_PaintMetaBitmap@@$$J0YAHPEAUHDC__@@PEAU_METABITMAP@@PEAUtagRECT@@@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x0006BE88 File Offset: 0x0006A688
	public static method __m2mep@?L_AllocateMetaBitmapBits@@$$J0YAHPEAU_METABITMAP@@PEAPEAXPEAI@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x0006BE78 File Offset: 0x0006A678
	public static method __m2mep@?L_LoadMetaBitmap@@$$J0YAHPEA_WPEAU_METABITMAP@@@Z;

	// Token: 0x040001EB RID: 491 RVA: 0x0006BE68 File Offset: 0x0006A668
	public static method __m2mep@?L_ParseMetaBits@@$$J0YAHPEAEIPEAU_METABITMAP@@H@Z;

	// Token: 0x040001EC RID: 492 RVA: 0x0006BE58 File Offset: 0x0006A658
	public static method __m2mep@?L_CopyLeadRgnPtr@@$$J0YAPEAXPEAXPEAH@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x0006BE48 File Offset: 0x0006A648
	public static method __m2mep@?L_CopyBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0HH@Z;

	// Token: 0x040001EE RID: 494 RVA: 0x0006BE38 File Offset: 0x0006A638
	public static method __m2mep@?L_IntRotateBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x0006BE28 File Offset: 0x0006A628
	public static method __m2mep@?L_FlipBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001F0 RID: 496 RVA: 0x0006BE18 File Offset: 0x0006A618
	public static method __m2mep@?L_ReverseBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x0006BE08 File Offset: 0x0006A608
	public static method __m2mep@?L_SizeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x0006BDF8 File Offset: 0x0006A5F8
	public static method __m2mep@?L_CopyLeadRgn@@$$J0YAHPEAPEAU_LEADRGN@@PEAU1@@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x0006BDE8 File Offset: 0x0006A5E8
	public static method __m2mep@?L_ConvertHandleToRgn@@$$J0YAHPEAUHRGN__@@PEAPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x0006BDD8 File Offset: 0x0006A5D8
	public static method __m2mep@?L_SetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_LEADRGN@@I@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x0006BDC8 File Offset: 0x0006A5C8
	public static method __m2mep@?L_OffsetLeadRgn@@$$J0YAHPEAU_LEADRGN@@HH@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x0006BDB8 File Offset: 0x0006A5B8
	public static method __m2mep@?L_IntShearBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x0006BDA8 File Offset: 0x0006A5A8
	public static method __m2mep@?L_IntSetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x0006BD98 File Offset: 0x0006A598
	public static method __m2mep@?L_IntSetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKIH@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x0006BD88 File Offset: 0x0006A588
	public static method __m2mep@?L_IntSetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x0006BD78 File Offset: 0x0006A578
	public static method __m2mep@?L_FlipLeadRgn@@$$J0YAHPEAU_LEADRGN@@H@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x0006BD68 File Offset: 0x0006A568
	public static method __m2mep@?L_RotateLeadRgn@@$$J0YAHPEAU_LEADRGN@@HHHHH@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x0006BD58 File Offset: 0x0006A558
	public static method __m2mep@?L_FrameBitmapRgn2@@$$J0YAHPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x0006BD48 File Offset: 0x0006A548
	public static method __m2mep@?L_GetDitherFlags@@$$J0YAXPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAH2@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x0006BD38 File Offset: 0x0006A538
	public static method __m2mep@?L_IntGetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x0006BD28 File Offset: 0x0006A528
	public static method __m2mep@?L_ConvertToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x0006BD18 File Offset: 0x0006A518
	public static method __m2mep@?L_ConvertFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x0006BD08 File Offset: 0x0006A508
	public static method __m2mep@?L_ChangeToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x0006BCF8 File Offset: 0x0006A4F8
	public static method __m2mep@?L_ChangeFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x0006BCE8 File Offset: 0x0006A4E8
	public static method __m2mep@?L_GetResizedRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@1PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x04000204 RID: 516 RVA: 0x0006BCD8 File Offset: 0x0006A4D8
	public static method __m2mep@?L_SegmentsToRegion@@$$J0YAHPEAPEAU_LEADRGN@@PEBUtagPOINT@@PEBW4tagL_SEGMENTTYPE@@II@Z;

	// Token: 0x04000205 RID: 517 RVA: 0x0006BCC8 File Offset: 0x0006A4C8
	public static method __m2mep@?L_RegionToSegments@@$$J0YAHPEAU_LEADRGN@@PEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@PEAI@Z;

	// Token: 0x04000206 RID: 518 RVA: 0x0006BCB8 File Offset: 0x0006A4B8
	public static method __m2mep@?L_FreeRegionSegments@@$$J0YAXPEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@@Z;

	// Token: 0x04000207 RID: 519 RVA: 0x0006BCA8 File Offset: 0x0006A4A8
	public static method __m2mep@?L_DIBToLead@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x0006BC98 File Offset: 0x0006A498
	public static method __m2mep@?L_CheckPaintCallbackData@@$$J0YAHPEAU_PAINTCALLBACKDATA@@0PEAU_BITMAPHANDLE@@PEAUtagRECT@@@Z;

	// Token: 0x04000209 RID: 521 RVA: 0x0006BC88 File Offset: 0x0006A488
	public static method __m2mep@?L_AppendPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x0006BC78 File Offset: 0x0006A478
	public static method __m2mep@?L_CancelPlaybackWait@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020B RID: 523 RVA: 0x0006BC68 File Offset: 0x0006A468
	public static method __m2mep@?L_ChangeFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x0400020C RID: 524 RVA: 0x0006BC58 File Offset: 0x0006A458
	public static method __m2mep@?L_ChangeToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020D RID: 525 RVA: 0x0006BC48 File Offset: 0x0006A448
	public static method __m2mep@?L_ClearPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x0006BC38 File Offset: 0x0006A438
	public static method __m2mep@?L_ClipboardReady@@$$J0YAHXZ;

	// Token: 0x0400020F RID: 527 RVA: 0x0006BC28 File Offset: 0x0006A428
	public static method __m2mep@?L_ConvertColorSpace@@$$J0YAHPEAE0HHH@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x0006BC18 File Offset: 0x0006A418
	public static method __m2mep@?L_ConvertFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x0006BC08 File Offset: 0x0006A408
	public static method __m2mep@?L_ConvertToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x0006BBF8 File Offset: 0x0006A3F8
	public static method __m2mep@?L_CopyFromClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000213 RID: 531 RVA: 0x0006BBE8 File Offset: 0x0006A3E8
	public static method __m2mep@?L_CopyToClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x0006BBD8 File Offset: 0x0006A3D8
	public static method __m2mep@?L_CreatePaintPalette@@$$J0YAPEAUHPALETTE__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000215 RID: 533 RVA: 0x0006BBC8 File Offset: 0x0006A3C8
	public static method __m2mep@?L_CreatePlayback@@$$J0YAHPEAPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x0006BBB8 File Offset: 0x0006A3B8
	public static method __m2mep@?L_DestroyPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x0006BBA8 File Offset: 0x0006A3A8
	public static method __m2mep@?L_GetDisplayMode@@$$J0YAIXZ;

	// Token: 0x04000218 RID: 536 RVA: 0x0006BB98 File Offset: 0x0006A398
	public static method __m2mep@?L_GetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x0006BB88 File Offset: 0x0006A388
	public static method __m2mep@?L_GetPaintGamma@@$$J0YAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x0006BB78 File Offset: 0x0006A378
	public static method __m2mep@?L_GetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x0006BB68 File Offset: 0x0006A368
	public static method __m2mep@?L_GetPlaybackDelay@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x0006BB58 File Offset: 0x0006A358
	public static method __m2mep@?L_GetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@PEAH@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x0006BB48 File Offset: 0x0006A348
	public static method __m2mep@?L_GetPlaybackState@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x0006BB38 File Offset: 0x0006A338
	public static method __m2mep@?L_GetPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@PEAUtagRECT@@H@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x0006BB28 File Offset: 0x0006A328
	public static method __m2mep@?L_PaintDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x0006BB18 File Offset: 0x0006A318
	public static method __m2mep@?L_PaintDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x0006BB08 File Offset: 0x0006A308
	public static method __m2mep@?L_PaintDCOverlayCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x0006BAF8 File Offset: 0x0006A2F8
	public static method __m2mep@?L_PaintDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x0006BAE8 File Offset: 0x0006A2E8
	public static method __m2mep@?L_PaintDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x0006BAD8 File Offset: 0x0006A2D8
	public static method __m2mep@?L_PaintRgnDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x0006BAC8 File Offset: 0x0006A2C8
	public static method __m2mep@?L_PaintRgnDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x0006BAB8 File Offset: 0x0006A2B8
	public static method __m2mep@?L_ProcessPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x0006BAA8 File Offset: 0x0006A2A8
	public static method __m2mep@?L_RGBtoHSV@@$$J0YA?AU_HSVREF@@K@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x0006BA98 File Offset: 0x0006A298
	public static method __m2mep@?L_HSVtoRGB@@$$J0YAKU_HSVREF@@@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x0006BA88 File Offset: 0x0006A288
	public static method __m2mep@?L_SetDisplayMode@@$$J0YAIII@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x0006BA78 File Offset: 0x0006A278
	public static method __m2mep@?L_SetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x0006BA68 File Offset: 0x0006A268
	public static method __m2mep@?L_SetPaintGamma@@$$J0YAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x0006BA58 File Offset: 0x0006A258
	public static method __m2mep@?L_SetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x0006BA48 File Offset: 0x0006A248
	public static method __m2mep@?L_SetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@H@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x0006BA38 File Offset: 0x0006A238
	public static method __m2mep@?L_UnderlayBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x0006BA28 File Offset: 0x0006A228
	public static method __m2mep@?L_ValidatePlaybackLines@@$$J0YAHPEAUHPLAYBACK__@@HH@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x0006BA18 File Offset: 0x0006A218
	public static method __m2mep@?L_WindowLevel@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@II@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x0006BA08 File Offset: 0x0006A208
	public static method __m2mep@?L_WindowLevelExt@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@II@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x0006B9F8 File Offset: 0x0006A1F8
	public static method __m2mep@?L_WindowLevelFillLUT@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x0006B9E8 File Offset: 0x0006A1E8
	public static method __m2mep@?L_WindowLevelFillLUT2@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x0006B9D8 File Offset: 0x0006A1D8
	public static method __m2mep@?L_WindowLevelFillLUTExt@@$$J0YAHPEAUtagL_RGBQUAD16@@IU1@1HHIIHHHI@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x0006B9C8 File Offset: 0x0006A1C8
	public static method __m2mep@?L_GetBitmapClipSegments@@$$J0YAHPEAU_BITMAPHANDLE@@HPEAI1@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x0006B9B8 File Offset: 0x0006A1B8
	public static method __m2mep@?L_GetBitmapClipSegmentsMax@@$$J0YAHPEAU_BITMAPHANDLE@@PEAI@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x0006B9A8 File Offset: 0x0006A1A8
	public static method __m2mep@?L_PrintBitmap@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x0006B998 File Offset: 0x0006A198
	public static method __m2mep@?L_PrintBitmapFast@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x0006B988 File Offset: 0x0006A188
	public static method __m2mep@?L_ScreenCaptureBitmap@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUtagRECT@@@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x0006B978 File Offset: 0x0006A178
	public static method __m2mep@?L_BitmapHasRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x0006B968 File Offset: 0x0006A168
	public static method __m2mep@?L_CreateMaskFromBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400023C RID: 572 RVA: 0x0006B958 File Offset: 0x0006A158
	public static method __m2mep@?L_CurveToBezier@@$$J0YAHPEAU_CURVE@@PEAHPEAUtagPOINT@@@Z;

	// Token: 0x0400023D RID: 573 RVA: 0x0006B948 File Offset: 0x0006A148
	public static method __m2mep@?L_FrameBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@I@Z;

	// Token: 0x0400023E RID: 574 RVA: 0x0006B938 File Offset: 0x0006A138
	public static method __m2mep@?L_ColorBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@K@Z;

	// Token: 0x0400023F RID: 575 RVA: 0x0006B928 File Offset: 0x0006A128
	public static method __m2mep@?L_FreeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x0006B918 File Offset: 0x0006A118
	public static method __m2mep@?L_GetBitmapRgnArea@@$$J0YAHPEAU_BITMAPHANDLE@@PEA_K@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x0006B908 File Offset: 0x0006A108
	public static method __m2mep@?L_GetBitmapRgnBounds@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x0006B8F8 File Offset: 0x0006A0F8
	public static method __m2mep@?L_GetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x0006B8E8 File Offset: 0x0006A0E8
	public static method __m2mep@?L_IsPtInBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x0006B8D8 File Offset: 0x0006A0D8
	public static method __m2mep@?L_OffsetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x0006B8C8 File Offset: 0x0006A0C8
	public static method __m2mep@?L_PaintRgnDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x0006B8B8 File Offset: 0x0006A0B8
	public static method __m2mep@?L_PaintRgnDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x0006B8A8 File Offset: 0x0006A0A8
	public static method __m2mep@?L_SetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x0006B898 File Offset: 0x0006A098
	public static method __m2mep@?L_SetBitmapRgnColorHSVRange@@$$J0YAHPEAU_BITMAPHANDLE@@U_HSVREF@@1I@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x0006B888 File Offset: 0x0006A088
	public static method __m2mep@?L_SetBitmapRgnColorRGBRange@@$$J0YAHPEAU_BITMAPHANDLE@@KKI@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x0006B878 File Offset: 0x0006A078
	public static method __m2mep@?L_SetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKI@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x0006B868 File Offset: 0x0006A068
	public static method __m2mep@?L_SetBitmapRgnEllipse@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x0006B858 File Offset: 0x0006A058
	public static method __m2mep@?L_SetBitmapRgnFromMask@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@0I@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x0006B848 File Offset: 0x0006A048
	public static method __m2mep@?L_SetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUHRGN__@@I@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x0006B838 File Offset: 0x0006A038
	public static method __m2mep@?L_SetBitmapRgnPolygon@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagPOINT@@III@Z;

	// Token: 0x0400024F RID: 591 RVA: 0x0006B828 File Offset: 0x0006A028
	public static method __m2mep@?L_SetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x0006B818 File Offset: 0x0006A018
	public static method __m2mep@?L_SetBitmapRgnRoundRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@HHI@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x0006B808 File Offset: 0x0006A008
	public static method __m2mep@?L_SetBitmapRgnCurve@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_CURVE@@I@Z;

	// Token: 0x04000252 RID: 594 RVA: 0x0006B7F8 File Offset: 0x00069FF8
	public static method __m2mep@?L_GetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAX@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x0006B7E8 File Offset: 0x00069FE8
	public static method __m2mep@?L_SetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAXI@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x0006B7D8 File Offset: 0x00069FD8
	public static method __m2mep@?L_SetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x0006B7C8 File Offset: 0x00069FC8
	public static method __m2mep@?L_GetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x0006B7B8 File Offset: 0x00069FB8
	public static method __m2mep@?L_GetBitmapRgnBoundsClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x0006B7A8 File Offset: 0x00069FA8
	public static method __m2mep@?L_ConvertFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x0006B798 File Offset: 0x00069F98
	public static method __m2mep@?L_ConvertFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x0006B788 File Offset: 0x00069F88
	public static method __m2mep@?L_ChangeFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x0006B778 File Offset: 0x00069F78
	public static method __m2mep@?L_ChangeFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x0006B768 File Offset: 0x00069F68
	public static method __m2mep@?L_ConvertToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x0006B758 File Offset: 0x00069F58
	public static method __m2mep@?L_ChangeToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x0006B748 File Offset: 0x00069F48
	public static method __m2mep@?L_ConvertFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x0006B738 File Offset: 0x00069F38
	public static method __m2mep@?L_ConvertFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x0006B728 File Offset: 0x00069F28
	public static method __m2mep@?L_ChangeFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x0006B718 File Offset: 0x00069F18
	public static method __m2mep@?L_ChangeFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x04000261 RID: 609 RVA: 0x0006B708 File Offset: 0x00069F08
	public static method __m2mep@?L_ConvertToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x0006B6F8 File Offset: 0x00069EF8
	public static method __m2mep@?L_ChangeToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000263 RID: 611 RVA: 0x0006B6E8 File Offset: 0x00069EE8
	public static method __m2mep@?L_PaintDCOverlay@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000264 RID: 612 RVA: 0x0006B6D8 File Offset: 0x00069ED8
	public static method __m2mep@?L_SetBitmapRgnBorder@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKI@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x0006B6C8 File Offset: 0x00069EC8
	public static method __m2mep@?L_CalculatePaintModeRectangle@@$$J0YAHIIPEAUtagRECT@@III@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x0006B6B8 File Offset: 0x00069EB8
	public static method __m2mep@?L_PaintDCCMYKArray@@$$J0YAHPEAUHDC__@@PEAPEAU_BITMAPHANDLE@@IPEAUtagRECT@@222IPEAX@Z;

	// Token: 0x04000267 RID: 615 RVA: 0x0006B6A8 File Offset: 0x00069EA8
	public static method __m2mep@?L_DoubleBufferEnable@@$$J0YAHPEAXH@Z;

	// Token: 0x04000268 RID: 616 RVA: 0x0006B698 File Offset: 0x00069E98
	public static method __m2mep@?L_DoubleBufferCreateHandle@@$$J0YAHPEAPEAX@Z;

	// Token: 0x04000269 RID: 617 RVA: 0x0006B688 File Offset: 0x00069E88
	public static method __m2mep@?L_DoubleBufferDestroyHandle@@$$J0YAHPEAX@Z;

	// Token: 0x0400026A RID: 618 RVA: 0x0006B678 File Offset: 0x00069E78
	public static method __m2mep@?L_DoubleBufferBegin@@$$J0YAPEAUHDC__@@PEAXPEAU1@HH@Z;

	// Token: 0x0400026B RID: 619 RVA: 0x0006B668 File Offset: 0x00069E68
	public static method __m2mep@?L_DoubleBufferEnd@@$$J0YAHPEAXPEAUHDC__@@@Z;

	// Token: 0x0400026C RID: 620 RVA: 0x0006B658 File Offset: 0x00069E58
	public static method __m2mep@?L_StartMagGlass@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@PEAU_MAGGLASSOPTIONS@@P6AH0HHPEAE_KPEAX@Z6@Z;

	// Token: 0x0400026D RID: 621 RVA: 0x0006B648 File Offset: 0x00069E48
	public static method __m2mep@?L_StopMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x0400026E RID: 622 RVA: 0x0006B638 File Offset: 0x00069E38
	public static method __m2mep@?L_UpdateMagGlassRect@@$$J0YAHPEAUHWND__@@PEAUtagRECT@@@Z;

	// Token: 0x0400026F RID: 623 RVA: 0x0006B628 File Offset: 0x00069E28
	public static method __m2mep@?L_UpdateMagGlassPaintFlags@@$$J0YAHPEAUHWND__@@I@Z;

	// Token: 0x04000270 RID: 624 RVA: 0x0006B618 File Offset: 0x00069E18
	public static method __m2mep@?L_UpdateMagGlass@@$$J0YAHPEAUHWND__@@PEAKPEAEHHH@Z;

	// Token: 0x04000271 RID: 625 RVA: 0x0006B608 File Offset: 0x00069E08
	public static method __m2mep@?L_UpdateMagGlassBitmap@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000272 RID: 626 RVA: 0x0006B5F8 File Offset: 0x00069DF8
	public static method __m2mep@?L_WindowHasMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x04000273 RID: 627 RVA: 0x0006B5E8 File Offset: 0x00069DE8
	public static method __m2mep@?L_SetMagGlassOwnerDrawCallback@@$$J0YAHPEAUHWND__@@P6AH0PEAUHDC__@@HHPEAUtagRECT@@PEAX@Z3@Z;

	// Token: 0x04000274 RID: 628 RVA: 0x0006B5D8 File Offset: 0x00069DD8
	public static method __m2mep@?L_SetMagGlassPaintOptions@@$$J0YAHPEAUHWND__@@PEAU_MAGGLASSPAINTOPTIONS@@@Z;

	// Token: 0x04000275 RID: 629 RVA: 0x0006B5C8 File Offset: 0x00069DC8
	public static method __m2mep@?L_ShowMagGlass@@$$J0YAHPEAUHWND__@@H@Z;

	// Token: 0x04000276 RID: 630 RVA: 0x0006B5B8 File Offset: 0x00069DB8
	public static method __m2mep@?L_SetMagGlassPos@@$$J0YAHPEAUHWND__@@HH@Z;

	// Token: 0x04000277 RID: 631 RVA: 0x0006B5A8 File Offset: 0x00069DA8
	public static method __m2mep@?L_UpdateMagGlassShape@@$$J0YAHPEAUHWND__@@IPEAUHRGN__@@@Z;

	// Token: 0x04000278 RID: 632 RVA: 0x0006B598 File Offset: 0x00069D98
	public static method __m2mep@?L_CreateGdiPlusPaintCallbacks@@$$J0YAHQEAU_GDIPLUSPAINTCALLBACKOPTIONS@@PEAU_BITMAPHANDLE@@PEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000279 RID: 633 RVA: 0x0006B588 File Offset: 0x00069D88
	public static method __m2mep@?L_FreeGdiPlusPaintCallbacks@@$$J0YAHPEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x0400027A RID: 634 RVA: 0x000324C0 File Offset: 0x000312C0
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@GNHJGJGD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAT?$AAi?$AAf?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400027B RID: 635 RVA: 0x0006B230 File Offset: 0x00069A30
	internal static $ArrayType$$$BY0CM@I bRunTable;

	// Token: 0x0400027C RID: 636 RVA: 0x0006B180 File Offset: 0x00069980
	internal static $ArrayType$$$BY0CM@I wRunTable;

	// Token: 0x0400027D RID: 637 RVA: 0x0006B080 File Offset: 0x00069880
	internal static $ArrayType$$$BY0BAA@E oneruns;

	// Token: 0x0400027E RID: 638 RVA: 0x0006AF80 File Offset: 0x00069780
	internal static $ArrayType$$$BY0BAA@E zeroruns;

	// Token: 0x0400027F RID: 639 RVA: 0x0006B318 File Offset: 0x00069B18
	internal static $ArrayType$$$BY08H ?mask@?1??putbits@@YAXPEAUtagDATA1BIT@@II@Z@4PAHA;

	// Token: 0x04000280 RID: 640 RVA: 0x0006AE80 File Offset: 0x00069680
	internal static $ArrayType$$$BY0BAA@E TIFFNoBitRevTable;

	// Token: 0x04000281 RID: 641 RVA: 0x0006AD80 File Offset: 0x00069580
	internal static $ArrayType$$$BY0BAA@E TIFFBitRevTable;

	// Token: 0x04000282 RID: 642 RVA: 0x0006AD10 File Offset: 0x00069510
	internal static $ArrayType$$$BY0GI@E blen;

	// Token: 0x04000283 RID: 643 RVA: 0x0006ACA0 File Offset: 0x000694A0
	internal static $ArrayType$$$BY0GI@E wlen;

	// Token: 0x04000284 RID: 644 RVA: 0x0006AC30 File Offset: 0x00069430
	internal static $ArrayType$$$BY0GI@E bstr;

	// Token: 0x04000285 RID: 645 RVA: 0x0006ABC0 File Offset: 0x000693C0
	internal static $ArrayType$$$BY0GI@E wstr;

	// Token: 0x04000286 RID: 646 RVA: 0x0006D888 File Offset: 0x0006C088
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x04000287 RID: 647 RVA: 0x00032518 File Offset: 0x00031318
	internal static $ArrayType$$$BY07$$CBD ??_C@_07HANJJKBO@fltInfo?$AA@;

	// Token: 0x04000288 RID: 648 RVA: 0x00032520 File Offset: 0x00031320
	internal static $ArrayType$$$BY07$$CBD ??_C@_07OGDOLNEF@fltLoad?$AA@;

	// Token: 0x04000289 RID: 649 RVA: 0x00032528 File Offset: 0x00031328
	internal static $ArrayType$$$BY07$$CBD ??_C@_07OECDEOJB@fltSave?$AA@;

	// Token: 0x0400028A RID: 650 RVA: 0x00032530 File Offset: 0x00031330
	internal static $ArrayType$$$BY0M@$$CBD ??_C@_0M@CFJEDECL@fltFreeData?$AA@;

	// Token: 0x0400028B RID: 651 RVA: 0x0006B578 File Offset: 0x00069D78
	public static method __m2mep@?ManagedFltInfoPresent@?A0xff25d79f@@$$FYAHH@Z;

	// Token: 0x0400028C RID: 652 RVA: 0x0006B568 File Offset: 0x00069D68
	public static method __m2mep@?ManagedFltLoadPresent@?A0xff25d79f@@$$FYAHH@Z;

	// Token: 0x0400028D RID: 653 RVA: 0x0006B558 File Offset: 0x00069D58
	public static method __m2mep@?ManagedFltSavePresent@?A0xff25d79f@@$$FYAHH@Z;

	// Token: 0x0400028E RID: 654 RVA: 0x0006B548 File Offset: 0x00069D48
	public static method __m2mep@?ManagedCallFltInfo@?A0xff25d79f@@$$FYAHHPEAU_INFODISPATCH@@@Z;

	// Token: 0x0400028F RID: 655 RVA: 0x0006B538 File Offset: 0x00069D38
	public static method __m2mep@?ManagedCallFltLoad@?A0xff25d79f@@$$FYAHHPEAU_LOADDISPATCH@@@Z;

	// Token: 0x04000290 RID: 656 RVA: 0x0006B528 File Offset: 0x00069D28
	public static method __m2mep@?ManagedCallFltSave@?A0xff25d79f@@$$FYAHHPEAU_SAVEDISPATCH@@@Z;

	// Token: 0x04000291 RID: 657 RVA: 0x0006B518 File Offset: 0x00069D18
	public static method __m2mep@?ManagedCallFltFreeData@?A0xff25d79f@@$$FYAHHPEAXW4DATATYPE@@@Z;

	// Token: 0x04000292 RID: 658 RVA: 0x0006B508 File Offset: 0x00069D08
	public static method __m2mep@?ManagedDynamicLoadFilter@?A0xff25d79f@@$$FYAHPEAXW4tagEMBEDDED_FILTER@@@Z;

	// Token: 0x04000293 RID: 659 RVA: 0x0006B4F8 File Offset: 0x00069CF8
	public static method __m2mep@?UnmanagedUnloadLibraries@?A0xff25d79f@@$$FYAXXZ;

	// Token: 0x04000294 RID: 660 RVA: 0x0006D878 File Offset: 0x0006C078
	public static method __m2mep@??$L_SetMemory@UTIFHEADER@@@LT_Namespace@@$$FYAXPEAUTIFHEADER@@H_K@Z;

	// Token: 0x04000295 RID: 661 RVA: 0x0006B4E8 File Offset: 0x00069CE8
	public static method __m2mep@?PtrToStringChars@@$$FYMPE$CB_WPE$ABVString@System@@@Z;

	// Token: 0x04000296 RID: 662 RVA: 0x00032540 File Offset: 0x00031340
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@GBCJHFHN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAn?$AAg?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000297 RID: 663 RVA: 0x00032578 File Offset: 0x00031378
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@PPDLAONG@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAn?$AAg?$AA?4?$AAP?$AAn?$AAg?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000298 RID: 664 RVA: 0x000325B8 File Offset: 0x000313B8
	internal static $ArrayType$$$BY0BF@$$CBD ??_C@_0BF@OMFBJD@L_StartDecompressZip?$AA@;

	// Token: 0x04000299 RID: 665 RVA: 0x000325D0 File Offset: 0x000313D0
	internal static $ArrayType$$$BY0BA@$$CBD ??_C@_0BA@ILCMEBMD@L_DecompressZip?$AA@;

	// Token: 0x0400029A RID: 666 RVA: 0x000325E0 File Offset: 0x000313E0
	internal static $ArrayType$$$BY0BE@$$CBD ??_C@_0BE@BIPHGHCA@L_StopDecompressZip?$AA@;

	// Token: 0x0400029B RID: 667 RVA: 0x0006E314 File Offset: 0x0006CB14
	internal static int m_nLock;

	// Token: 0x0400029C RID: 668 RVA: 0x0006B4D8 File Offset: 0x00069CD8
	public static method __m2mep@?LoadPNGFunctions@@$$FYMHPEAUHINSTANCE__@@PE$AAV?$L_DllLoader@PE$AAUIDecompressZip@Internal@Leadtools@@@Internal@Leadtools@@@Z;

	// Token: 0x0400029D RID: 669 RVA: 0x0006D868 File Offset: 0x0006C068
	public static method __m2mep@?LoadLFPNG@@$$FYAHPEAUHINSTANCE__@@@Z;

	// Token: 0x0400029E RID: 670 RVA: 0x0006B4C8 File Offset: 0x00069CC8
	public static method __m2mep@?FreeLFPNG@@$$FYAXXZ;

	// Token: 0x0400029F RID: 671 RVA: 0x0006B4B8 File Offset: 0x00069CB8
	public static method __m2mep@?CallLfpngStartDecompressZip@@$$FYAHPEAPEAXPEAEI@Z;

	// Token: 0x040002A0 RID: 672 RVA: 0x0006B4A8 File Offset: 0x00069CA8
	public static method __m2mep@?CallLfpngDecompressZip@@$$FYAHPEAXPEAEI@Z;

	// Token: 0x040002A1 RID: 673 RVA: 0x0006B498 File Offset: 0x00069C98
	public static method __m2mep@?CallLfpngStopDecompressZip@@$$FYAHPEAX@Z;

	// Token: 0x040002A2 RID: 674 RVA: 0x0006E350 File Offset: 0x0006CB50
	internal static _DISDISPATCH g_tif_ltdis;

	// Token: 0x040002A3 RID: 675 RVA: 0x0006E3F0 File Offset: 0x0006CBF0
	internal unsafe static HINSTANCE__* ghInstance;

	// Token: 0x040002A4 RID: 676 RVA: 0x00032600 File Offset: 0x00031400
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@CFCKIOBL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAT?$AAi?$AAf?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002A5 RID: 677 RVA: 0x0006A3C0 File Offset: 0x00068BC0
	internal static $ArrayType$$$BY0CAA@H aBCb;

	// Token: 0x040002A6 RID: 678 RVA: 0x00069BC0 File Offset: 0x000683C0
	internal static $ArrayType$$$BY0CAA@H aRCr;

	// Token: 0x040002A7 RID: 679 RVA: 0x000697C0 File Offset: 0x00067FC0
	internal static $ArrayType$$$BY0BAA@H aBY;

	// Token: 0x040002A8 RID: 680 RVA: 0x000693C0 File Offset: 0x00067BC0
	internal static $ArrayType$$$BY0BAA@H aGY;

	// Token: 0x040002A9 RID: 681 RVA: 0x00068FC0 File Offset: 0x000677C0
	internal static $ArrayType$$$BY0BAA@H aRY;

	// Token: 0x040002AA RID: 682 RVA: 0x0006B488 File Offset: 0x00069C88
	public static method __m2mep@?MyLoadTiledFax@?A0x9092d0a8@@$$FYAHPEAU_LOADDISPATCH@@PEAUL_HFILE__@@PEAU_LOADINFO@@PEAU_FAXTILEINFO@@PEAU_FILEINFO@@PEAU_BITMAPHANDLE@@P6AH45PEAEIHHPEAX@ZH76@Z;

	// Token: 0x040002AB RID: 683 RVA: 0x0006B478 File Offset: 0x00069C78
	public static method __m2mep@?MySaveTiledFax@?A0x9092d0a8@@$$FYAHPEAU_SAVEDISPATCH@@PEAUL_HFILE__@@PEAU_BITMAPHANDLE@@PEAU_FAXTILEINFO@@PEAEIHHIP6AH24IIPEAX@Z5PEAII@Z;

	// Token: 0x040002AC RID: 684 RVA: 0x0006B468 File Offset: 0x00069C68
	public static method __m2mep@?MySaveRawFax@?A0x9092d0a8@@$$FYAHPEAU_SAVEDISPATCH@@PEAUL_HFILE__@@PEAU_BITMAPHANDLE@@HHIP6AH2PEAEIIPEAX@Z4PEAIIP6AH234@Z4@Z;

	// Token: 0x040002AD RID: 685 RVA: 0x0006D858 File Offset: 0x0006C058
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x040002AE RID: 686 RVA: 0x0006D848 File Offset: 0x0006C048
	public static method __m2mep@??$L_CopyMemory@U_BITMAPHANDLE@@U1@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@PEBU1@_K@Z;

	// Token: 0x040002AF RID: 687 RVA: 0x0006D838 File Offset: 0x0006C038
	public static method __m2mep@??$L_CopyMemory@UtagRGBQUAD@@U1@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@PEBU1@_K@Z;

	// Token: 0x040002B0 RID: 688 RVA: 0x0006D828 File Offset: 0x0006C028
	public static method __m2mep@??$L_SetMemory@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@H_K@Z;

	// Token: 0x040002B1 RID: 689 RVA: 0x0006D818 File Offset: 0x0006C018
	public static method __m2mep@??$L_SetMemory@U_CONVERSION_PARAMS@@@LT_Namespace@@$$FYAXPEAU_CONVERSION_PARAMS@@H_K@Z;

	// Token: 0x040002B2 RID: 690 RVA: 0x0006D808 File Offset: 0x0006C008
	public static method __m2mep@??$L_SetMemory@UTIFINFO@@@LT_Namespace@@$$FYAXPEAUTIFINFO@@H_K@Z;

	// Token: 0x040002B3 RID: 691 RVA: 0x0006D7F8 File Offset: 0x0006BFF8
	public static method __m2mep@??$L_SetMemory@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@H_K@Z;

	// Token: 0x040002B4 RID: 692 RVA: 0x0006D7E8 File Offset: 0x0006BFE8
	public static method __m2mep@??$L_SetMemory@UtagL_RGBQUAD16@@@LT_Namespace@@$$FYAXPEAUtagL_RGBQUAD16@@H_K@Z;

	// Token: 0x040002B5 RID: 693 RVA: 0x0006D7D8 File Offset: 0x0006BFD8
	public static method __m2mep@??$L_SetMemory@ULOADDATA@@@LT_Namespace@@$$FYAXPEAULOADDATA@@H_K@Z;

	// Token: 0x040002B6 RID: 694 RVA: 0x0006D7C8 File Offset: 0x0006BFC8
	public static method __m2mep@??$L_SetMemory@M@LT_Namespace@@$$FYAXPEAMH_K@Z;

	// Token: 0x040002B7 RID: 695 RVA: 0x0006D7B8 File Offset: 0x0006BFB8
	public static method __m2mep@??$L_CopyMemory@U_SAVEDISPATCH@@U1@@LT_Namespace@@$$FYAXPEAU_SAVEDISPATCH@@PEBU1@_K@Z;

	// Token: 0x040002B8 RID: 696 RVA: 0x0006D7A8 File Offset: 0x0006BFA8
	public static method __m2mep@??$L_SetMemory@U_SAVEFILEOPTION@@@LT_Namespace@@$$FYAXPEAU_SAVEFILEOPTION@@H_K@Z;

	// Token: 0x040002B9 RID: 697 RVA: 0x0006D798 File Offset: 0x0006BF98
	public static method __m2mep@??$L_CopyMemory@UTIFHEADER@@U1@@LT_Namespace@@$$FYAXPEAUTIFHEADER@@PEBU1@_K@Z;

	// Token: 0x040002BA RID: 698 RVA: 0x0006D788 File Offset: 0x0006BF88
	public static method __m2mep@??$L_CopyMemory@U_LOADDISPATCH@@U1@@LT_Namespace@@$$FYAXPEAU_LOADDISPATCH@@PEBU1@_K@Z;

	// Token: 0x040002BB RID: 699 RVA: 0x0006D778 File Offset: 0x0006BF78
	public static method __m2mep@??$L_SetMemory@U_LOADFILEOPTION@@@LT_Namespace@@$$FYAXPEAU_LOADFILEOPTION@@H_K@Z;

	// Token: 0x040002BC RID: 700 RVA: 0x0006B458 File Offset: 0x00069C58
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x9092d0a8@@$$J0YAHXZ;

	// Token: 0x040002BD RID: 701 RVA: 0x000328A8 File Offset: 0x000316A8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@PKCNDPCC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAJ?$AAb?$AAg?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002BE RID: 702 RVA: 0x00032870 File Offset: 0x00031670
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@FJIFJKNC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAJ?$AAb?$AA2?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002BF RID: 703 RVA: 0x00032838 File Offset: 0x00031638
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@GMJLEIGP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAx?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C0 RID: 704 RVA: 0x00032800 File Offset: 0x00031600
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@BIIBGGGL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAJ?$AA2?$AAk?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C1 RID: 705 RVA: 0x000327C8 File Offset: 0x000315C8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@OKHGHMJJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAw?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C2 RID: 706 RVA: 0x00032790 File Offset: 0x00031590
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@KPHJOODL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAc?$AAr?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C3 RID: 707 RVA: 0x00032758 File Offset: 0x00031558
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@FPECGPDM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAK?$AAd?$AAc?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C4 RID: 708 RVA: 0x00032720 File Offset: 0x00031520
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@DCHGAPEN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAc?$AAs?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C5 RID: 709 RVA: 0x000326F8 File Offset: 0x000314F8
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@BOFMOJAO@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAM?$AAr?$AAc?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C6 RID: 710 RVA: 0x000326C0 File Offset: 0x000314C0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@BOFGMDFH@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAc?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C7 RID: 711 RVA: 0x00032688 File Offset: 0x00031488
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@MMGBBJMM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C8 RID: 712 RVA: 0x00032650 File Offset: 0x00031450
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@NAGHFNEM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAc?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C9 RID: 713 RVA: 0x000328E0 File Offset: 0x000316E0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@EDHOLLML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAT?$AAi?$AAf?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002CA RID: 714 RVA: 0x00032938 File Offset: 0x00031738
	internal static $ArrayType$$$BY04$$CBD ??_C@_04KMPCFHIA@?$AB?$AC?$AD?$AA?$AA@;

	// Token: 0x040002CB RID: 715 RVA: 0x00032940 File Offset: 0x00031740
	internal static $ArrayType$$$BY01$$CBD ??_C@_01LOCGONAA@?$AA?$AA@;

	// Token: 0x040002CC RID: 716 RVA: 0x00032948 File Offset: 0x00031748
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@BLFIJJOC@Photoshop?53?40?$AA@;

	// Token: 0x040002CD RID: 717 RVA: 0x00032960 File Offset: 0x00031760
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@MMOLHDLM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC@;

	// Token: 0x040002CE RID: 718 RVA: 0x000329B8 File Offset: 0x000317B8
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002CF RID: 719 RVA: 0x000329F8 File Offset: 0x000317F8
	internal static $ArrayType$$$BY09$$CBD ??_C@_09BKLJEHAA@L_ClrInit?$AA@;

	// Token: 0x040002D0 RID: 720 RVA: 0x00032A08 File Offset: 0x00031808
	internal static $ArrayType$$$BY09$$CBD ??_C@_09NIOFOCIC@L_ClrFree?$AA@;

	// Token: 0x040002D1 RID: 721 RVA: 0x00032A18 File Offset: 0x00031818
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@ENCJKBKJ@L_ClrConvert?$AA@;

	// Token: 0x040002D2 RID: 722 RVA: 0x00032A28 File Offset: 0x00031828
	internal static $ArrayType$$$BY0BI@$$CBD ??_C@_0BI@LFPKEDNC@L_ClrGetEmbeddedProfile?$AA@;

	// Token: 0x040002D3 RID: 723 RVA: 0x00032A40 File Offset: 0x00031840
	internal static $ArrayType$$$BY04$$CBD ??_C@_04HDOEGLCG@Exif?$AA@;

	// Token: 0x040002D4 RID: 724 RVA: 0x00032A48 File Offset: 0x00031848
	internal static $ArrayType$$$BY05$$CBD ??_C@_05NCHOGBJG@Exif?$AA?$AA@;

	// Token: 0x040002D5 RID: 725 RVA: 0x00032A50 File Offset: 0x00031850
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@FPCJHGLF@?$AAD?$AAU?$AAM?$AAM?$AAY?$AA?$AA@;

	// Token: 0x040002D6 RID: 726 RVA: 0x0006B2E0 File Offset: 0x00069AE0
	internal static LTCriticalSection m_nLock;

	// Token: 0x040002D7 RID: 727 RVA: 0x00032298 File Offset: 0x00031098
	internal static method m_nLock$initializer$;

	// Token: 0x040002D8 RID: 728 RVA: 0x0006B340 File Offset: 0x00069B40
	internal static $_TypeDescriptor$_extraBytes_24 ??_R0?AVLTCriticalSection@@@8;

	// Token: 0x040002D9 RID: 729 RVA: 0x000641F0 File Offset: 0x00062FF0
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@LTCriticalSection@@8;

	// Token: 0x040002DA RID: 730 RVA: 0x000641E0 File Offset: 0x00062FE0
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2LTCriticalSection@@8;

	// Token: 0x040002DB RID: 731 RVA: 0x000641C8 File Offset: 0x00062FC8
	internal static _s__RTTIClassHierarchyDescriptor ??_R3LTCriticalSection@@8;

	// Token: 0x040002DC RID: 732 RVA: 0x000641A0 File Offset: 0x00062FA0
	internal static _s__RTTICompleteObjectLocator2 ??_R4LTCriticalSection@@6B@;

	// Token: 0x040002DD RID: 733 RVA: 0x0006B378 File Offset: 0x00069B78
	internal static $ArrayType$$$BY01Q6AXXZ ??_7LTCriticalSection@@6B@;

	// Token: 0x040002DE RID: 734 RVA: 0x0006B368 File Offset: 0x00069B68
	internal static $ArrayType$$$BY01E ?a02@?8??WriteIPTCCommentsToBuffer@@YAHPEAU_FILECOMMENTSTRINGS@@PEAPEAEPEAIH@Z@4PAEA;

	// Token: 0x040002DF RID: 735 RVA: 0x00068B70 File Offset: 0x00067370
	internal static $ArrayType$$$BY0CO@UtagIPTCCOMMENT@@ IptcComments;

	// Token: 0x040002E0 RID: 736 RVA: 0x00068B58 File Offset: 0x00067358
	internal static $ArrayType$$$BY09G TIFFComments;

	// Token: 0x040002E1 RID: 737 RVA: 0x00068B50 File Offset: 0x00067350
	internal static $ArrayType$$$BY04E FlashPixVersion;

	// Token: 0x040002E2 RID: 738 RVA: 0x00068B48 File Offset: 0x00067348
	internal static $ArrayType$$$BY04E GPSVersion;

	// Token: 0x040002E3 RID: 739 RVA: 0x00068B40 File Offset: 0x00067340
	internal static $ArrayType$$$BY04E ExifVersion;

	// Token: 0x040002E4 RID: 740 RVA: 0x00068950 File Offset: 0x00067150
	internal static $ArrayType$$$BY0BP@UtagEXIFCOMMENT@@ GPSComments;

	// Token: 0x040002E5 RID: 741 RVA: 0x00068600 File Offset: 0x00066E00
	internal static $ArrayType$$$BY0DF@UtagEXIFCOMMENT@@ ExifComments;

	// Token: 0x040002E6 RID: 742 RVA: 0x00068570 File Offset: 0x00066D70
	internal static $ArrayType$$$BY0M@U_FILTERDISPATCH@@ aFilters;

	// Token: 0x040002E7 RID: 743 RVA: 0x0006B448 File Offset: 0x00069C48
	public static method __m2mep@?CallClrInit@@$$FYAHPEAPEAXHHPEAU_CONVERSION_PARAMS@@@Z;

	// Token: 0x040002E8 RID: 744 RVA: 0x0006B438 File Offset: 0x00069C38
	public static method __m2mep@?CallClrConvert@@$$FYAHPEAXPEAE1HHHH@Z;

	// Token: 0x040002E9 RID: 745 RVA: 0x0006B428 File Offset: 0x00069C28
	public static method __m2mep@?CallClrFree@@$$FYAHPEAX@Z;

	// Token: 0x040002EA RID: 746 RVA: 0x0006B418 File Offset: 0x00069C18
	public static method __m2mep@?CallClrGetEmbeddedProfile@@$$FYAHHPEAEPEAH@Z;

	// Token: 0x040002EB RID: 747 RVA: 0x0006B408 File Offset: 0x00069C08
	public static method __m2mep@?LoadLTCLR@@$$FYAHPEAUHINSTANCE__@@@Z;

	// Token: 0x040002EC RID: 748 RVA: 0x0006B3F8 File Offset: 0x00069BF8
	public static method __m2mep@?FreeLTCLR@@$$FYAXXZ;

	// Token: 0x040002ED RID: 749 RVA: 0x0006D768 File Offset: 0x0006BF68
	public static method __m2mep@??$L_CopyMemory@XH@LT_Namespace@@$$FYAXPEAXPEBH_K@Z;

	// Token: 0x040002EE RID: 750 RVA: 0x0006D758 File Offset: 0x0006BF58
	public static method __m2mep@??$L_CopyMemory@EH@LT_Namespace@@$$FYAXPEAEPEBH_K@Z;

	// Token: 0x040002EF RID: 751 RVA: 0x0006D748 File Offset: 0x0006BF48
	public static method __m2mep@??$L_CopyMemory@HE@LT_Namespace@@$$FYAXPEAHPEBE_K@Z;

	// Token: 0x040002F0 RID: 752 RVA: 0x0006D738 File Offset: 0x0006BF38
	public static method __m2mep@??$L_CopyMemory@U_TIFF_TAG2@@U1@@LT_Namespace@@$$FYAXPEAU_TIFF_TAG2@@PEBU1@_K@Z;

	// Token: 0x040002F1 RID: 753 RVA: 0x0006D728 File Offset: 0x0006BF28
	public static method __m2mep@??$L_CopyMemory@HX@LT_Namespace@@$$FYAXPEAHPEBX_K@Z;

	// Token: 0x040002F2 RID: 754 RVA: 0x0006D718 File Offset: 0x0006BF18
	public static method __m2mep@??$L_CopyMemory@EX@LT_Namespace@@$$FYAXPEAEPEBX_K@Z;

	// Token: 0x040002F3 RID: 755 RVA: 0x0006D708 File Offset: 0x0006BF08
	public static method __m2mep@??$L_CopyMemory@XX@LT_Namespace@@$$FYAXPEAXPEBX_K@Z;

	// Token: 0x040002F4 RID: 756 RVA: 0x0006D6F8 File Offset: 0x0006BEF8
	public static method __m2mep@??$L_ChrMemory@E@LT_Namespace@@$$FYAPEBEPEBEH_K@Z;

	// Token: 0x040002F5 RID: 757 RVA: 0x0006D6E8 File Offset: 0x0006BEE8
	public static method __m2mep@??$L_MoveMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x040002F6 RID: 758 RVA: 0x0006D6D8 File Offset: 0x0006BED8
	public static method __m2mep@??$L_CopyMemory@ED@LT_Namespace@@$$FYAXPEAEPEBD_K@Z;

	// Token: 0x040002F7 RID: 759 RVA: 0x0006D6C8 File Offset: 0x0006BEC8
	public static method __m2mep@??$L_SetMemory@UtagPROFILE@@@LT_Namespace@@$$FYAXPEAUtagPROFILE@@H_K@Z;

	// Token: 0x040002F8 RID: 760 RVA: 0x0006D6B8 File Offset: 0x0006BEB8
	public static method __m2mep@??$L_CompareMemory@ED@LT_Namespace@@$$FYAHPEBEPEBD_K@Z;

	// Token: 0x040002F9 RID: 761 RVA: 0x0006D6A8 File Offset: 0x0006BEA8
	public static method __m2mep@??$L_CopyMemory@XU_TIFF_TAG@@@LT_Namespace@@$$FYAXPEAXPEBU_TIFF_TAG@@_K@Z;

	// Token: 0x040002FA RID: 762 RVA: 0x0006D698 File Offset: 0x0006BE98
	public static method __m2mep@??$L_CopyMemory@U_IFD@@U1@@LT_Namespace@@$$FYAXPEAU_IFD@@PEBU1@_K@Z;

	// Token: 0x040002FB RID: 763 RVA: 0x0006D688 File Offset: 0x0006BE88
	public static method __m2mep@??$L_CopyMemory@IX@LT_Namespace@@$$FYAXPEAIPEBX_K@Z;

	// Token: 0x040002FC RID: 764 RVA: 0x0006D678 File Offset: 0x0006BE78
	public static method __m2mep@??$L_CopyMemory@XE@LT_Namespace@@$$FYAXPEAXPEBE_K@Z;

	// Token: 0x040002FD RID: 765 RVA: 0x0006D668 File Offset: 0x0006BE68
	public static method __m2mep@??$L_MoveMemory@U_TIFF_TAG2@@U1@@LT_Namespace@@$$FYAXPEAU_TIFF_TAG2@@PEBU1@_K@Z;

	// Token: 0x040002FE RID: 766 RVA: 0x0006D658 File Offset: 0x0006BE58
	public static method __m2mep@??$L_CopyMemory@GX@LT_Namespace@@$$FYAXPEAGPEBX_K@Z;

	// Token: 0x040002FF RID: 767 RVA: 0x0006D648 File Offset: 0x0006BE48
	public static method __m2mep@??$L_CopyMemory@NX@LT_Namespace@@$$FYAXPEANPEBX_K@Z;

	// Token: 0x04000300 RID: 768 RVA: 0x0006D638 File Offset: 0x0006BE38
	public static method __m2mep@??$L_CopyMemory@GG@LT_Namespace@@$$FYAXPEAGPEBG_K@Z;

	// Token: 0x04000301 RID: 769 RVA: 0x0006D628 File Offset: 0x0006BE28
	public static method __m2mep@??$L_CopyMemory@IE@LT_Namespace@@$$FYAXPEAIPEBE_K@Z;

	// Token: 0x04000302 RID: 770 RVA: 0x0006B3E8 File Offset: 0x00069BE8
	public static method __m2mep@?DeleteFile@@$$J0YAHPEB_W@Z;

	// Token: 0x04000303 RID: 771 RVA: 0x0006B3D8 File Offset: 0x00069BD8
	public static method __m2mep@?Leave@LTCriticalSection@@$$FQEAAXXZ;

	// Token: 0x04000304 RID: 772 RVA: 0x0006B3C8 File Offset: 0x00069BC8
	public static method __m2mep@?Enter@LTCriticalSection@@$$FQEAAXXZ;

	// Token: 0x04000305 RID: 773 RVA: 0x0006B3B8 File Offset: 0x00069BB8
	public static method __m2mep@??1LTCriticalSection@@$$FUEAA@XZ;

	// Token: 0x04000306 RID: 774 RVA: 0x0006D618 File Offset: 0x0006BE18
	public static method __m2mep@??_ELTCriticalSection@@$$FUEAAPEAXI@Z;

	// Token: 0x04000307 RID: 775 RVA: 0x0006B3A8 File Offset: 0x00069BA8
	public static method __m2mep@??0LTCriticalSection@@$$FQEAA@XZ;

	// Token: 0x04000308 RID: 776 RVA: 0x00032A60 File Offset: 0x00031860
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@DHHMHFBH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAT?$AAi?$AAf?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000309 RID: 777 RVA: 0x0006B380 File Offset: 0x00069B80
	internal static $ArrayType$$$BY09E ?module@?1??LZWEncode@@YAHPEAUTIFINFO@@PEAEHIPEAU_LZWState@@@Z@4PAEA;

	// Token: 0x0400030A RID: 778 RVA: 0x00068560 File Offset: 0x00066D60
	internal static $ArrayType$$$BY08E lmask;

	// Token: 0x0400030B RID: 779 RVA: 0x00068550 File Offset: 0x00066D50
	internal static $ArrayType$$$BY08E rmask;

	// Token: 0x0400030C RID: 780 RVA: 0x00032AC0 File Offset: 0x000318C0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@KEGEBEEC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAT?$AAi?$AAf?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030D RID: 781 RVA: 0x00032B20 File Offset: 0x00031920
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@IKNCPJDM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAT?$AAi?$AAf?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030E RID: 782 RVA: 0x00032B78 File Offset: 0x00031978
	internal static $ArrayType$$$BY02$$CBD ??_C@_02FHLBJEOC@kK?$AA@;

	// Token: 0x0400030F RID: 783 RVA: 0x00032B80 File Offset: 0x00031980
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@FMCNOIIM@?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?5?$AAG?$AAr?$AAo?$AAu?$AAp?$AA?5?$AA4?$AA?5?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x04000310 RID: 784 RVA: 0x00032BA8 File Offset: 0x000319A8
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@FDPIOLOB@?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?$AA@;

	// Token: 0x04000311 RID: 785 RVA: 0x00032BB8 File Offset: 0x000319B8
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@CILFABAD@?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?5?$AAG?$AAr?$AAo?$AAu?$AAp?$AA?5?$AA3?$AA?5?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x04000312 RID: 786 RVA: 0x00032BE0 File Offset: 0x000319E0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BPCAOLLO@?$AAL?$AAZ?$AAW?$AA?$AA@;

	// Token: 0x04000313 RID: 787 RVA: 0x00032BE8 File Offset: 0x000319E8
	internal static $ArrayType$$$BY0L@$$CB_W ??_C@_1BG@LHDCLEAE@?$AAR?$AAu?$AAn?$AA?5?$AAL?$AAe?$AAn?$AAg?$AAt?$AAh?$AA?$AA@;

	// Token: 0x04000314 RID: 788 RVA: 0x00032C00 File Offset: 0x00031A00
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19NAMBPOFA@?$AAJ?$AAB?$AAI?$AAG?$AA?$AA@;

	// Token: 0x04000315 RID: 789 RVA: 0x00032C10 File Offset: 0x00031A10
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@LKJMGCKE@?$AAJ?$AAB?$AAI?$AAG?$AA2?$AA?$AA@;

	// Token: 0x04000316 RID: 790 RVA: 0x00032C20 File Offset: 0x00031A20
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@PGFBELJ@?$AAL?$AAE?$AAA?$AAD?$AA?5?$AAP?$AAr?$AAo?$AAp?$AAr?$AAi?$AAe?$AAt?$AAa?$AAr?$AAy?$AA?$AA@;

	// Token: 0x04000317 RID: 791 RVA: 0x00032C48 File Offset: 0x00031A48
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@PAKPBNBC@?$AAW?$AAa?$AAv?$AAe?$AAl?$AAe?$AAt?$AA?$AA@;

	// Token: 0x04000318 RID: 792 RVA: 0x00032C58 File Offset: 0x00031A58
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@KIIPCPIE@?$AAC?$AAu?$AAs?$AAt?$AAo?$AAm?$AA?5?$AAC?$AAo?$AAm?$AAp?$AAr?$AAe?$AAs?$AAs?$AAi?$AAo?$AAn?$AA?$AA@;

	// Token: 0x04000319 RID: 793 RVA: 0x00032C80 File Offset: 0x00031A80
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OAKCKJIF@?$AAM?$AAR?$AAC?$AA?$AA@;

	// Token: 0x0400031A RID: 794 RVA: 0x00032C88 File Offset: 0x00031A88
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19KHEDJCPA@?$AAA?$AAB?$AAI?$AAC?$AA?$AA@;

	// Token: 0x0400031B RID: 795 RVA: 0x00032C98 File Offset: 0x00031A98
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LNGBJLJO@?$AAZ?$AAI?$AAP?$AA?$AA@;

	// Token: 0x0400031C RID: 796 RVA: 0x00032CA0 File Offset: 0x00031AA0
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@LEPJIIOK@?$AAU?$AAn?$AAk?$AAn?$AAo?$AAw?$AAn?$AA?$AA@;

	// Token: 0x0400031D RID: 797 RVA: 0x00068548 File Offset: 0x00066D48
	internal static $ArrayType$$$BY03F aDefaultGeoKeyDirectory;

	// Token: 0x0400031E RID: 798 RVA: 0x00068538 File Offset: 0x00066D38
	internal static $ArrayType$$$BY0M@E TIFFPrinter_SIG;

	// Token: 0x0400031F RID: 799 RVA: 0x0006852C File Offset: 0x00066D2C
	internal static $ArrayType$$$BY04E Page_SIG;

	// Token: 0x04000320 RID: 800 RVA: 0x00068520 File Offset: 0x00066D20
	internal static $ArrayType$$$BY08E FUJIFILM_SIG;

	// Token: 0x04000321 RID: 801 RVA: 0x00068510 File Offset: 0x00066D10
	internal static $ArrayType$$$BY09E PANASONIC_SIG;

	// Token: 0x04000322 RID: 802 RVA: 0x00068508 File Offset: 0x00066D08
	internal static $ArrayType$$$BY07E OLYMPUS_SIG;

	// Token: 0x04000323 RID: 803 RVA: 0x00068500 File Offset: 0x00066D00
	internal static $ArrayType$$$BY05E RICOH_SIG;

	// Token: 0x04000324 RID: 804 RVA: 0x000684F8 File Offset: 0x00066CF8
	internal static $ArrayType$$$BY06E PENTAX_SIG;

	// Token: 0x04000325 RID: 805 RVA: 0x000684F0 File Offset: 0x00066CF0
	internal static $ArrayType$$$BY05E CASIO_SIG;

	// Token: 0x04000326 RID: 806 RVA: 0x000684E8 File Offset: 0x00066CE8
	internal static $ArrayType$$$BY05E NIKON_SIG;

	// Token: 0x04000327 RID: 807 RVA: 0x000684E0 File Offset: 0x00066CE0
	internal static $ArrayType$$$BY05E CANON_SIG;

	// Token: 0x04000328 RID: 808 RVA: 0x000684D8 File Offset: 0x00066CD8
	internal static $ArrayType$$$BY04E SONY_SIG;

	// Token: 0x04000329 RID: 809 RVA: 0x000684D0 File Offset: 0x00066CD0
	internal static $ArrayType$$$BY04E ODAK_SIG;

	// Token: 0x0400032A RID: 810 RVA: 0x000684C8 File Offset: 0x00066CC8
	internal static $ArrayType$$$BY04E Micr_SIG;

	// Token: 0x0400032B RID: 811 RVA: 0x000684C0 File Offset: 0x00066CC0
	internal static $ArrayType$$$BY04E WANG_SIG;

	// Token: 0x0400032C RID: 812 RVA: 0x00068490 File Offset: 0x00066C90
	internal static $ArrayType$$$BY0M@I aYCbCrRefBlackWhite;

	// Token: 0x0400032D RID: 813 RVA: 0x0006B398 File Offset: 0x00069B98
	public static method __m2mep@?ManagedInfoCheck@?A0xd0ce426a@@$$FYAHPEAU_INFODISPATCH@@W4tagEMBEDDED_FILTER@@@Z;

	// Token: 0x0400032E RID: 814 RVA: 0x0006D608 File Offset: 0x0006BE08
	public static method __m2mep@??$L_CompareMemory@EE@LT_Namespace@@$$FYAHPEBE0_K@Z;

	// Token: 0x0400032F RID: 815 RVA: 0x00032220 File Offset: 0x00031020
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x04000330 RID: 816 RVA: 0x00068024 File Offset: 0x00066824
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x04000331 RID: 817 RVA: 0x00032218 File Offset: 0x00031018
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x04000332 RID: 818 RVA: 0x00032228 File Offset: 0x00031028
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000333 RID: 819 RVA: 0x0006ED40 File Offset: 0x0006D540
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000334 RID: 820 RVA: 0x00032238 File Offset: 0x00031038
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x04000335 RID: 821 RVA: 0x0006ED48 File Offset: 0x0006D548
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x04000336 RID: 822 RVA: 0x00068020 File Offset: 0x00066820
	public static volatile uint __native_dllmain_reason;

	// Token: 0x04000337 RID: 823 RVA: 0x000322C8 File Offset: 0x000310C8
	public static $ArrayType$$$BY01Q6AXXZ ??_7type_info@@6B@;
}
