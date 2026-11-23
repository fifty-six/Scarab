using Avalonia.Controls.Presenters;
using Avalonia.Dialogs.Internal;

namespace Scarab.Util;

public class ListBoxButBetter : ListBox
{
    // Otherwise it gets looked up by name and then it's just empty :/
    protected override Type StyleKeyOverride => typeof(ListBox);

    protected override void ClearContainerForItemOverride(Control element)
    {
        element.ClearValue(ListBoxItem.IsSelectedProperty);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        // container.SetCurrentValue(ContentControl.ContentProperty, item);
    }
    /*{
        if (container is ListBoxItem lbi)
        {
            if (item is not null)
            {
                if (lbi.Content == null)
                {
                    base.PrepareContainerForItemOverride(container, item, index);
                    return;
                }
                
                // item = ModItem
                // item.SetCurrentValue(ContentControl.ContentTemplateProperty, lbi.ContentTemplate);
                container.SetCurrentValue(ContentControl.DataContextProperty, item);
            }
            else
            {
                Log.Debug("null moment");
                base.PrepareContainerForItemOverride(container, item, index);
            }
        }
        else
        {
            Log.Debug($"among us :(, {container.GetType()}");
            base.PrepareContainerForItemOverride(container, item, index);
        }
        // SetCurrentValue(ContentControl.ContentProperty, item);
    }*/
}