using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x02000019 RID: 25
	public class CreateCommand : CoreCommand
	{
		// Token: 0x06000043 RID: 67 RVA: 0x000028D3 File Offset: 0x00000AD3
		public CreateCommand(string name, string instanceDir) : this(name, instanceDir, null, null, null)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000028E4 File Offset: 0x00000AE4
		public CreateCommand(string name, string instanceDir, string configFile, string schemaFile, string dataDir)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException("Core Name must be specified.", "name");
			}
			if (string.IsNullOrEmpty(instanceDir))
			{
				throw new ArgumentException("The Solr instance directory must be specified.", "instanceDir");
			}
			base.AddParameter("action", "CREATE");
			base.AddParameter("name", name);
			base.AddParameter("instanceDir", instanceDir);
			if (configFile != null)
			{
				base.AddParameter("config", configFile);
			}
			if (schemaFile != null)
			{
				base.AddParameter("schema", schemaFile);
			}
			if (dataDir != null)
			{
				base.AddParameter("dataDir", dataDir);
			}
		}
	}
}
