using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HLTStudio.Commons;
using HLTStudio.Modules;
using HLTStudio.Operations;

namespace HLTStudio
{
	public static class OperationServer
	{
		public static void TryPerform(CodexService service)
		{
			var operations = GetOperations();

			ProcMain.WriteLog("実行可能なオペレーション数：" + operations.Length);

			if (operations.Length == 0)
				throw new Exception("実行可能なオペレーションがありません！");

			var targetOperation = SCommon.CRandom.ChooseOne(operations);

			ProcMain.WriteLog("オペレーション開始");

			targetOperation(service);

			ProcMain.WriteLog("オペレーション終了");
		}

		private static Action<CodexService>[] GetOperations()
		{
			return new Action<CodexService>[]
			{
				//service => new Operation_Test().Run(service),
				//service => new Operation_Test().Run(service),
				//service => new Operation_Test().Run(service),
			};
		}
	}
}
