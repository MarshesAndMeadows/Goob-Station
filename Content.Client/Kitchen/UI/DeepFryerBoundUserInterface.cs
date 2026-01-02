using Content.Shared.Kitchen.UI;
using JetBrains.Annotations;
using Robust.Client.GameObjects;

namespace Content.Client.Kitchen.UI
{
    [UsedImplicitly]
    public sealed class DeepFryerBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
    {
        [ViewVariables]
        private DeepFryerMenu? _menu;
        private NetEntity[] _entities = default!;

        protected override void Open()
        {
            base.Open();
            _menu = new DeepFryerMenu();
            _menu.OnClose += Close;
            _menu.ItemList.OnItemSelected += args =>
            {
                SendMessage(new DeepFryerRemoveItemMessage(_entities[args.ItemIndex]));
            };
            _menu.InsertItem.OnPressed += _ =>
            {
                SendMessage(new DeepFryerInsertItemMessage());
            };
            _menu.ScoopVat.OnPressed += _ =>
            {
                SendMessage(new DeepFryerScoopVatMessage());
            };
            _menu.ClearSlag.OnPressed += args =>
            {
                SendMessage(new DeepFryerClearSlagMessage());
            };
            _menu.RemoveAllItems.OnPressed += _ =>
            {
                SendMessage(new DeepFryerRemoveAllItemsMessage());
            };
            _menu.OpenCentered();
        }

        protected override void UpdateState(BoundUserInterfaceState state)
        {
            base.UpdateState(state);

            if (_menu == null)
                return;

            if (state is not DeepFryerBoundUserInterfaceState cast)
                return;

            _entities = cast.ContainedEntities;
            _menu.UpdateState(cast);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (!disposing)
                return;

            _menu?.Dispose();
        }
    }
}
