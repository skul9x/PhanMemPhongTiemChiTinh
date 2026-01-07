using System;
using System.Reflection;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x0200001B RID: 27
	public interface IRepositorySelector
	{
		// Token: 0x060000A1 RID: 161
		ILoggerRepository GetRepository(Assembly assembly);

		// Token: 0x060000A2 RID: 162
		ILoggerRepository GetRepository(string repositoryName);

		// Token: 0x060000A3 RID: 163
		ILoggerRepository CreateRepository(Assembly assembly, Type repositoryType);

		// Token: 0x060000A4 RID: 164
		ILoggerRepository CreateRepository(string repositoryName, Type repositoryType);

		// Token: 0x060000A5 RID: 165
		bool ExistsRepository(string repositoryName);

		// Token: 0x060000A6 RID: 166
		ILoggerRepository[] GetAllRepositories();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000A7 RID: 167
		// (remove) Token: 0x060000A8 RID: 168
		event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent;
	}
}
