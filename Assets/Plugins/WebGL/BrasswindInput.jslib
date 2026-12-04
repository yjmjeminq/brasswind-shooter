mergeInto(LibraryManager.library, {
    BrasswindPrimaryTouch: function () {
        // 주 입력이 터치인 브라우저에서만 가상 조종간을 표시한다.
        return navigator.maxTouchPoints > 0 && window.matchMedia("(pointer: coarse)").matches ? 1 : 0;
    }
});
