// (2026-12-25 #WEB-START2) Start of any gamepad, as the browser gives it: Unity numbers the buttons its own way on the web.
// (2026-12-30 #REVIEW-PHONE1) A frame that is not allowed to ask for gamepads gives none, and no error goes into the game.
mergeInto(LibraryManager.library, {
  GameGamepadStart: function () {
    var all = (function () { try { return (navigator.getGamepads && navigator.getGamepads()) || []; } catch (refused) { return []; } })();
    for (var i = 0; i < all.length; i++)
      if (all[i] && all[i].connected && all[i].buttons[9] && all[i].buttons[9].pressed) return 1;
    return 0;
  }
});
