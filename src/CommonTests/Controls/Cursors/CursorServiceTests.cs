using Common.Controls.Cursors.Services;
using Common.DiskModels.Controls;
using Engine.Core.Initialization.Services;
using Engine.Graphics.Services.Contracts;
using Moq;

namespace CommonTests.Controls.Cursors
{
	public class CursorServiceTests
	{
		[Fact]
		public void GetCursorFromModel_Throws_WhenTheCursorUpdaterIsNotRegistered()
		{
			var functionService = new FunctionService();
			var service = new CursorService(new Mock<IGraphicService>().Object, functionService);
			var cursorModel = new CursorModel
			{
				CursorName = "Cursor",
				CursorUpdaterName = "MISSPELLED_UPDATER",
			};

			var exception = Assert.Throws<InvalidOperationException>(() => service.GetCursorFromModel(cursorModel));

			Assert.Contains("MISSPELLED_UPDATER", exception.Message);
		}
	}
}
