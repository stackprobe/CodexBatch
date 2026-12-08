using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HLTStudio.Modules;

namespace HLTStudio.Tests
{
	public class Test0001
	{
		public void Test01()
		{
			var service = new CodexService();

			service.Execute("テストとだけ出力して指示を終えてください。");

			using (var s = new CodexService.Session())
			{
				s.Execute("現在地を尋ねられたら「東京」と答えてください。");
				s.Execute("ここは何処ですか？");
			}
		}
	}
}
