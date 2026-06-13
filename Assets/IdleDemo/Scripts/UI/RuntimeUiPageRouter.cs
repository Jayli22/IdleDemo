using System;
using System.Collections.Generic;

namespace IdleDemo.UI
{
    internal sealed class RuntimeUiPageRouter
    {
        private readonly Dictionary<RuntimeGameController.Page, Action> contentBuilders =
            new Dictionary<RuntimeGameController.Page, Action>();

        public void Register(RuntimeGameController.Page page, Action buildContent)
        {
            contentBuilders[page] = buildContent;
        }

        public void Build(RuntimeGameController.Page page)
        {
            if (!contentBuilders.TryGetValue(page, out var buildContent))
            {
                throw new InvalidOperationException("No UGUI content builder registered for page: " + page);
            }

            buildContent();
        }
    }
}
