// (2026-12-25 #WEB-START2) Start of any gamepad, as the browser gives it: Unity numbers the buttons its own way on the web.
mergeInto(LibraryManager.library, {
  GameGamepadStart: function () {
    var all = navigator.getGamepads ? navigator.getGamepads() : [];
    for (var i = 0; i < all.length; i++)
      if (all[i] && all[i].connected && all[i].buttons[9] && all[i].buttons[9].pressed) return 1;
    return 0;
  }
});
