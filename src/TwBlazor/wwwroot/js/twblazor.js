// Direction: whether an element is laid out right to left. The nearest explicit dir attribute wins, as it
// does for the theme's rtl: styles; without one the computed direction is used.
globalThis.twDirection = {
    isRtl: function (el) {
        if (!el || typeof el.closest !== 'function') return false;
        const dir = el.closest('[dir]')?.getAttribute('dir')?.toLowerCase();
        if (dir === 'rtl' || dir === 'ltr') return dir === 'rtl';
        return typeof getComputedStyle === 'function' && getComputedStyle(el).direction === 'rtl';
    }
};

// Generic picker (used by datepicker, timepicker, etc.)
globalThis.twPicker = {
    // Marks root as already closing (or not) so this and twPicker.registerScrollReposition's
    // close-on-scroll path - two entirely independent listeners that can both decide to close the
    // same picker around the same moment (e.g. a scroll gesture that also ends in a pointerup
    // outside the panel) - never both invoke Close() for the same open. The second call, whichever
    // it is, would invoke it on a dotnetRef the first call already disposed server-side, throwing
    // "no tracked object" - checking/setting this first makes sure only one of them ever does.
    _setClosing: function (root) {
        if (!root || root.__twPickerClosing) return false;
        root.__twPickerClosing = true;
        return true;
    },

    // Calls back into .NET without letting a stale reference surface as an unhandled rejection. The
    // server may already have disposed the DotNetObjectReference (the panel closed by another path
    // while this listener was still queued), in which case invokeMethodAsync rejects asynchronously
    // and a surrounding try/catch would never see it.
    _invokeSafely: function (dotnetRef, method, ...args) {
        try {
            return Promise.resolve(dotnetRef.invokeMethodAsync(method, ...args)).catch(function (err) {
                console.debug('twPicker .NET callback skipped (reference already released)', method, err);
            });
        } catch (err) {
            console.error('twPicker .NET callback error', err);
            return Promise.resolve();
        }
    },

    // Max pointer travel (px) between down/up to still count as a tap, not a scroll/drag.
    // Reacting on pointerdown alone would close the panel as soon as a touch-scroll begins
    // outside it (breaks scrolling TwDateRangePicker's tall mobile panel), so we wait for
    // pointerup and check distance travelled instead.
    // Registrations by owner key. A picker destroyed while its panel is open (the page navigated, or a
    // dialog around it closed) can no longer pass its root element, so the key is what lets its document
    // listeners and its claim on Escape be removed.
    _registrations: new Map(),

    registerOutsideClick: function (root, dotnetRef, ownerKey) {
        if (!root) return;

        root.__twPickerClosing = false;

        const MOVE_THRESHOLD_PX = 10;
        let downTarget = null;
        let downX = 0;
        let downY = 0;

        const onPointerDown = function (e) {
            downTarget = e.target;
            downX = e.clientX ?? 0;
            downY = e.clientY ?? 0;
        };

        const onPointerUp = function (e) {
            if (downTarget === null) return;
            const target = downTarget;
            const dx = Math.abs((e.clientX ?? downX) - downX);
            const dy = Math.abs((e.clientY ?? downY) - downY);
            downTarget = null;

            if (dx > MOVE_THRESHOLD_PX || dy > MOVE_THRESHOLD_PX) return;

            try {
                if (!root.contains(target) && globalThis.twPicker._setClosing(root)) {
                    const closing = globalThis.twPicker._invokeSafely(dotnetRef, 'Close');
                    // While a panel is open everything outside it is inert, so the browser hit-tests
                    // this tap onto a non-inert ancestor and the control actually under the pointer
                    // (e.g. a dialog's Save button) never receives the click: the first tap would
                    // only close the panel. Once Close has lifted the inert state, replay the tap
                    // on whatever is really there.
                    const upX = e.clientX ?? downX;
                    const upY = e.clientY ?? downY;
                    void Promise.resolve(closing).finally(() => {
                        if (typeof document.elementFromPoint !== 'function') return;
                        const intended = document.elementFromPoint(upX, upY);
                        if (intended && intended !== target && target.isConnected && target.contains(intended)) {
                            intended.click();
                        }
                    });
                }
            } catch (err) {
                console.error('twPicker handler error', err);
            }
        };

        const onPointerCancel = function () {
            downTarget = null;
        };

        root.__twPickerPointerDown = onPointerDown;
        root.__twPickerPointerUp = onPointerUp;
        root.__twPickerPointerCancel = onPointerCancel;
        document.addEventListener('pointerdown', onPointerDown);
        document.addEventListener('pointerup', onPointerUp);
        document.addEventListener('pointercancel', onPointerCancel);

        if (ownerKey) {
            globalThis.twPicker._registrations.set(ownerKey, root);
        }

        // While its panel is open the picker owns Escape, wherever focus is: in the field, in the panel,
        // on the icon button beside the field, or nowhere at all.
        globalThis.twDialog._pushEscape({
            surface: root,
            dotnetRef: dotnetRef,
            method: 'Close',
            isOpen: function () { return root.querySelector('[data-tw-popover]') !== null; }
        });
    },

    unregisterOutsideClick: function (root, ownerKey) {
        if (!root && ownerKey) {
            root = globalThis.twPicker._registrations.get(ownerKey) ?? null;
        }
        if (ownerKey) {
            globalThis.twPicker._registrations.delete(ownerKey);
        }
        if (!root) return;
        globalThis.twDialog.unregisterEscape(root);
        const onPointerDown = root.__twPickerPointerDown;
        const onPointerUp = root.__twPickerPointerUp;
        const onPointerCancel = root.__twPickerPointerCancel;
        if (onPointerDown) document.removeEventListener('pointerdown', onPointerDown);
        if (onPointerUp) document.removeEventListener('pointerup', onPointerUp);
        if (onPointerCancel) document.removeEventListener('pointercancel', onPointerCancel);
        try {
            delete root.__twPickerPointerDown;
            delete root.__twPickerPointerUp;
            delete root.__twPickerPointerCancel;
        } catch {
            root.__twPickerPointerDown = undefined;
            root.__twPickerPointerUp = undefined;
            root.__twPickerPointerCancel = undefined;
        }
    },

    // Whether a scroll event came from the panel or something inside it. Resize events target the window,
    // which is not a Node, so they are never "within" the panel.
    _isScrollWithinPanel: function (panel, e) {
        const target = e?.target;
        return target instanceof Node && panel.contains(target);
    },

    // Gap (px) kept between a clamped panel edge and the viewport edge - mirrors the 0.5rem
    // margin already used below.
    _panelEdgeGapPx: 8,

    // Flips a just-opened popover panel away from whichever viewport edge it would overflow,
    // instead of clipping off-screen. Only overrides the panel's default "top-full start-0" style
    // on the axis that actually overflows, so panels that already fit are untouched. A panel grows
    // rightwards from its trigger in a left to right layout and leftwards in a right to left one, so
    // either side can be the one that overflows. Re-run on
    // every reopen since available space may have changed (scroll, trigger move, resize).
    positionPanel: function (panel) {
        if (!panel) return;

        panel.style.left = '';
        panel.style.right = '';
        panel.style.top = '';
        panel.style.bottom = '';
        panel.style.marginTop = '';
        panel.style.marginBottom = '';
        panel.style.maxHeight = '';

        const rect = panel.getBoundingClientRect();
        const viewportWidth = document.documentElement.clientWidth;
        // Prefer visualViewport.height: clientHeight doesn't shrink when a mobile keyboard opens,
        // which would wrongly report room that's actually covered. Falls back where unavailable
        // (jsdom, older browsers).
        const viewportHeight = (typeof window !== 'undefined' && window.visualViewport)
            ? window.visualViewport.height
            : document.documentElement.clientHeight;

        if (rect.right > viewportWidth) {
            panel.style.left = 'auto';
            panel.style.right = '0';
        } else if (rect.left < 0) {
            panel.style.left = '0';
            panel.style.right = 'auto';
        }

        // Both measured from the panel's un-flipped top edge (rect.top) so they're comparable.
        // Using rect.bottom for spaceBelow was a past bug: it grows with panel height, so a tall
        // panel could make it deeply negative and wrongly flip upward even with little room above.
        const spaceAbove = rect.top;
        const spaceBelow = viewportHeight - rect.top;

        // Only flip upward if that actually fits better, else flipping just clips the other edge.
        const flipUp = rect.bottom > viewportHeight && spaceAbove > spaceBelow;

        if (flipUp) {
            panel.style.top = 'auto';
            panel.style.bottom = '100%';
            panel.style.marginTop = '0';
            panel.style.marginBottom = '0.5rem';
        }

        // Clamp height to whichever direction was picked, since a static CSS max-height can't know
        // that in advance and mobile "100vh" doesn't shrink for the on-screen keyboard. Only
        // applied when it would actually constrain the panel.
        const availableSpace = (flipUp ? spaceAbove : spaceBelow) - globalThis.twPicker._panelEdgeGapPx;
        if (availableSpace > 0 && rect.height > availableSpace) {
            panel.style.maxHeight = availableSpace + 'px';
        }
    },

    // A computed margin in pixels, or 0 when it isn't a number (e.g. "auto").
    _marginPx: function (value) {
        return Number.parseFloat(value) || 0;
    },

    // Edges of a fixed panel's containing block, in viewport coordinates. That is normally the
    // viewport itself, but an ancestor with a transform, translate, filter or similar (e.g.
    // TwSidebar's open drawer, which keeps translate-x-0) becomes the containing block instead, and
    // the panel then also moves with that ancestor's scroll position. Rather than hunting for such an
    // ancestor, the panel is pinned to each pair of edges in turn and measured where it lands.
    _fixedContainingBlock: function (panel) {
        const style = getComputedStyle(panel);
        const margin = globalThis.twPicker._marginPx;

        panel.style.left = '0px';
        panel.style.top = '0px';
        panel.style.right = 'auto';
        panel.style.bottom = 'auto';
        const start = panel.getBoundingClientRect();

        panel.style.left = 'auto';
        panel.style.top = 'auto';
        panel.style.right = '0px';
        panel.style.bottom = '0px';
        const end = panel.getBoundingClientRect();

        panel.style.right = '';
        panel.style.bottom = '';

        return {
            left: start.left - margin(style.marginLeft),
            top: start.top - margin(style.marginTop),
            right: end.right + margin(style.marginRight),
            bottom: end.bottom + margin(style.marginBottom)
        };
    },

    // Same flip/clamp job as positionPanel, but for `position: fixed` panels (used by every
    // popover-style picker). Unlike absolute, fixed has no inherent relationship to its trigger,
    // so this takes the trigger ("anchor") explicitly and computes coordinates from scratch. Payoff:
    // a fixed panel isn't clipped by an ancestor's overflow (e.g. TwDialog's scrollable body).
    // Coordinates are worked out against the viewport, then converted into the panel's actual
    // containing block (see _fixedContainingBlock) as they are applied.
    //
    // matchAnchorWidth (TwSelect only) sets the panel's width in px, since `w-full` would resolve
    // to 100% of the viewport instead of the trigger once the panel is fixed.
    positionPanelFixed: function (anchor, panel, matchAnchorWidth) {
        if (!anchor || !panel) return;

        panel.style.position = 'fixed';
        panel.style.left = '';
        panel.style.right = '';
        panel.style.top = '';
        panel.style.bottom = '';
        panel.style.maxHeight = '';

        const anchorRect = anchor.getBoundingClientRect();
        const viewportWidth = document.documentElement.clientWidth;
        const viewportHeight = (typeof window !== 'undefined' && window.visualViewport)
            ? window.visualViewport.height
            : document.documentElement.clientHeight;

        if (matchAnchorWidth) {
            panel.style.width = anchorRect.width + 'px';
        }

        const block = globalThis.twPicker._fixedContainingBlock(panel);

        // Place provisionally below the anchor's starting edge (its left edge, or its right edge in a
        // right to left layout), then measure natural size - a fixed element has no rendered position
        // to read until one is set.
        const setLeft = function (x) {
            panel.style.left = (x - block.left) + 'px';
            panel.style.right = 'auto';
        };
        const setRight = function (x) {
            panel.style.left = 'auto';
            panel.style.right = (block.right - x) + 'px';
        };
        const rtl = globalThis.twDirection.isRtl(anchor);

        panel.style.top = (anchorRect.bottom - block.top) + 'px';
        panel.style.bottom = 'auto';
        if (rtl) {
            setRight(Math.min(anchorRect.right, viewportWidth));
        } else {
            setLeft(anchorRect.left);
        }

        const rect = panel.getBoundingClientRect();

        if (rtl) {
            if (rect.left < 0) setLeft(Math.max(anchorRect.left, 0));
        } else if (rect.right > viewportWidth) {
            setRight(Math.min(anchorRect.right, viewportWidth));
        }

        // Measured from the anchor's edges, not the panel's, so a tall panel can't skew which
        // direction looks like it has more room (same reasoning as positionPanel).
        const spaceAbove = anchorRect.top;
        const spaceBelow = viewportHeight - anchorRect.bottom;
        const flipUp = rect.bottom > viewportHeight && spaceAbove > spaceBelow;

        if (flipUp) {
            panel.style.top = 'auto';
            panel.style.bottom = (block.bottom - anchorRect.top) + 'px';
        }

        const availableSpace = (flipUp ? spaceAbove : spaceBelow) - globalThis.twPicker._panelEdgeGapPx;
        if (availableSpace > 0 && rect.height > availableSpace) {
            panel.style.maxHeight = availableSpace + 'px';
        }
    },

    // Positions the panel itself (see positionPanelFixed), then keeps it correct for as long as it
    // stays open - the specifics of "correct" depend on platform, via the optional dotnetRef:
    //
    // - Desktop (dotnetRef supplied, non-touch platform): a page scroll or window resize closes the
    //   panel instead of chasing the trigger around the viewport. Scrolling the page away from the
    //   field being edited reads as the user moving on, not as "please keep the panel glued to it".
    // - Mobile, or no dotnetRef supplied: keeps repositioning the panel on every scroll/resize so it
    //   stays glued to its trigger - there, a page scroll is how touch users reveal more of a tall
    //   panel that doesn't fit the viewport (e.g. TwDateRangePicker's two-month day view), not a
    //   "moved on" signal. Also self-heals if the inline position ever gets cleared out from under
    //   it (see the MutationObserver below).
    //
    // Capture-phase on the scroll listener to catch scrolls on any scrollable ancestor, not just
    // ones that bubble to window.
    //
    // The initial positioning call happens here, as this function's own first action, rather than
    // as a separate call immediately before it: two distinct JS interop round trips left a gap
    // between "position it" and "start watching for it being lost" - a Blazor re-render patching
    // this element in that gap (it doesn't know about a style this module set outside its own
    // render tree) could wipe the position right back to the panel's unpositioned default, with
    // nothing yet watching to catch it. Doing it here too closes that gap.
    registerScrollReposition: function (anchor, panel, matchAnchorWidth, dotnetRef) {
        if (!anchor || !panel || panel.__twPickerScrollHandler) return;

        globalThis.twPicker.positionPanelFixed(anchor, panel, matchAnchorWidth);

        const closeOnScroll = !!dotnetRef && !globalThis.twDevice.prefersNativePicker();

        if (closeOnScroll) {
            // A single scroll gesture fires many scroll events in a row, not just one. Removing
            // both listeners synchronously, before calling into .NET, means only the very first of
            // those events can ever trigger a close from *this* listener - without this, every
            // event after the first but before the (also async) unregisterScrollReposition round
            // trip lands would invoke Close() again on a dotnetRef the first call has already
            // disposed server-side, throwing "no tracked object" for each one.
            //
            // _setClosing(anchor) additionally guards against registerOutsideClick's entirely
            // separate pointerup listener deciding to close the same picker around the same moment
            // (e.g. a scroll gesture that also ends in a pointerup outside the panel) - see its
            // remarks for why both listeners need to share that check.
            const handler = function (e) {
                // A scroll inside the panel itself (a long list or a tall day view) is the user working
                // with it, not the page moving away from the field, so it must neither close the panel
                // nor drop this listener.
                if (panel.isConnected && globalThis.twPicker._isScrollWithinPanel(panel, e)) return;
                document.removeEventListener('scroll', handler, true);
                window.removeEventListener('resize', handler);
                delete panel.__twPickerScrollHandler;
                // A panel that is already gone was closed by another path, which has released the
                // .NET reference, so there is nothing left to close.
                if (!panel.isConnected) return;
                if (!globalThis.twPicker._setClosing(anchor)) return;
                void globalThis.twPicker._invokeSafely(dotnetRef, 'Close');
            };
            panel.__twPickerScrollHandler = handler;
            document.addEventListener('scroll', handler, true);
            window.addEventListener('resize', handler);
            return;
        }

        const handler = function (e) {
            if (globalThis.twPicker._isScrollWithinPanel(panel, e)) return;
            globalThis.twPicker.positionPanelFixed(anchor, panel, matchAnchorWidth);
        };

        panel.__twPickerScrollHandler = handler;
        document.addEventListener('scroll', handler, true);
        window.addEventListener('resize', handler);

        const styleObserver = new MutationObserver(function () {
            if (!panel.style.position) {
                handler();
            }
        });
        styleObserver.observe(panel, { attributes: true, attributeFilter: ['style'] });
        panel.__twPickerStyleObserver = styleObserver;
    },

    unregisterScrollReposition: function (panel) {
        if (!panel?.__twPickerScrollHandler) return;

        document.removeEventListener('scroll', panel.__twPickerScrollHandler, true);
        window.removeEventListener('resize', panel.__twPickerScrollHandler);
        delete panel.__twPickerScrollHandler;

        panel.__twPickerStyleObserver?.disconnect();
        delete panel.__twPickerStyleObserver;
    }
};

// code block
globalThis.twCodeBlock = {
    highlightElement: function (el) {
        hljs.highlightElement(el);
        // highlightElement bails out before adding this class when the language is unknown, which
        // would drop the theme's default code padding and background.
        el.classList.add('hljs');
    }
};

// Dialog accessibility helpers: initial focus, a Tab focus trap scoped to the dialog surface,
// background inert-ing while a dialog is open, and restoring focus to the triggering element on close.
globalThis.twDialog = {
    _focusMap: new Map(),

    _focusableSelector: 'a[href], area[href], input:not([disabled]):not([type="hidden"]), ' +
        'select:not([disabled]), textarea:not([disabled]), button:not([disabled]), ' +
        'iframe, object, embed, [contenteditable="true"], [tabindex]:not([tabindex="-1"])',

    getFocusableElements: function (container) {
        if (!container) return [];
        try {
            return Array.from(container.querySelectorAll(globalThis.twDialog._focusableSelector))
                .filter(function (el) {
                    // tabindex="-1" (every day of a date grid but one, every tab but the selected one) can be
                    // focused by script but is skipped by Tab, so it is not an edge of the Tab order.
                    return !el.hasAttribute('inert')
                        && el.getAttribute('tabindex') !== '-1'
                        && el.getClientRects().length > 0;
                });
        } catch (err) {
            console.error('twDialog.getFocusableElements error', err);
            return [];
        }
    },

    // Focuses the first focusable element in the dialog, falling back to the surface itself
    // (which carries tabindex="-1" for programmatic focus).
    focusSurface: function (surface) {
        if (!surface) return;
        const focusable = globalThis.twDialog.getFocusableElements(surface);
        if (focusable.length > 0) {
            focusable[0].focus();
        } else if (typeof surface.focus === 'function') {
            surface.focus();
        }
    },

    // Traps Tab/Shift+Tab within the dialog surface so focus can't leave it while open.
    //
    // Controls in a container marked data-tw-inert-exempt (the toast region) are kept reachable: Tab from the
    // last control of the surface goes on to them, and from the last of them back to the surface. A toast
    // raised while a dialog is open can then be read and closed from the keyboard.
    _trapStack: [],

    // The dialog host is left usable too, so a dialog opened from inside a modal drawer (a "discard changes?"
    // confirmation) can take focus. While no dialog is open the host is empty, so this exposes nothing.
    _exemptSelector: '[data-tw-inert-exempt], [data-tw-dialog-host], #components-reconnect-modal, #blazor-error-ui',

    _exemptFocusable: function () {
        const found = [];
        document.querySelectorAll('[data-tw-inert-exempt]').forEach(function (container) {
            if (!container.__twTrapReturnHandler) {
                container.__twTrapReturnHandler = globalThis.twDialog._onExemptKeyDown;
                container.addEventListener('keydown', globalThis.twDialog._onExemptKeyDown);
            }
            found.push(...globalThis.twDialog.getFocusableElements(container));
        });
        return found;
    },

    // Tab out of the toast region, in either direction, returns to the trapped surface on top.
    _onExemptKeyDown: function (e) {
        if (e.key !== 'Tab') return;
        const surface = globalThis.twDialog._trapStack.at(-1);
        if (!surface?.isConnected) return;

        const exempt = globalThis.twDialog._exemptFocusable();
        const inSurface = globalThis.twDialog.getFocusableElements(surface);
        const active = document.activeElement;
        if (inSurface.length === 0) return;

        if (!e.shiftKey && active === exempt.at(-1)) {
            e.preventDefault();
            inSurface[0].focus();
        } else if (e.shiftKey && active === exempt[0]) {
            e.preventDefault();
            inSurface.at(-1).focus();
        }
    },

    trapFocus: function (surface) {
        if (!surface || surface.__twDialogTrapHandler) return;
        const handler = function (e) {
            if (e.key !== 'Tab') return;

            const focusable = globalThis.twDialog.getFocusableElements(surface);
            if (focusable.length === 0) {
                e.preventDefault();
                if (typeof surface.focus === 'function') surface.focus();
                return;
            }

            const exempt = globalThis.twDialog._exemptFocusable();
            const first = focusable[0];
            const last = focusable.at(-1);
            const active = document.activeElement;

            if (e.shiftKey) {
                if (active === first || !surface.contains(active)) {
                    e.preventDefault();
                    (exempt.at(-1) ?? last).focus();
                }
            } else if (active === last || !surface.contains(active)) {
                e.preventDefault();
                (exempt[0] ?? first).focus();
            }
        };
        surface.__twDialogTrapHandler = handler;
        surface.addEventListener('keydown', handler);
        globalThis.twDialog._trapStack.push(surface);
    },

    releaseFocusTrap: function (surface) {
        if (!surface?.__twDialogTrapHandler) return;
        surface.removeEventListener('keydown', surface.__twDialogTrapHandler);
        delete surface.__twDialogTrapHandler;
        const stack = globalThis.twDialog._trapStack;
        const index = stack.indexOf(surface);
        if (index >= 0) stack.splice(index, 1);
    },

    // Marks everything outside `exceptEl` inert so it can't be reached while a dialog is open.
    // Walks up from exceptEl to <body>, inert-ing siblings at every level - needed because most
    // app hosts wrap everything in one root div, so only checking body's direct children would
    // find nothing to inert. Tags what it touched so clearBackgroundInert can undo precisely that.
    //
    // `owner` names whoever asked (the dialog provider, or one picker). An element stays inert until
    // every owner that marked it has cleared, so a picker closing inside a dialog can't lift the
    // dialog's own inert-ing of the page behind it. Elements marked data-tw-inert-exempt (the toast
    // container) are never made inert: a toast raised while a dialog is open must still be announced
    // and dismissable.
    _defaultInertOwner: 'default',

    _inertOwners: function (el) {
        const raw = el.dataset.twDialogInertOwners;
        return raw ? raw.split(' ').filter(Boolean) : [];
    },

    setBackgroundInert: function (exceptEl, owner) {
        if (!exceptEl || !document.body) return;
        const ownerKey = owner || globalThis.twDialog._defaultInertOwner;
        let current = exceptEl;
        while (current && current !== document.body && current.parentElement) {
            const parent = current.parentElement;
            Array.from(parent.children).forEach(function (sibling) {
                if (sibling === current) return;
                if (sibling.matches(globalThis.twDialog._exemptSelector)) return;
                const ours = sibling.dataset.twDialogInert === 'true';
                if (sibling.hasAttribute('inert') && !ours) return;
                const owners = globalThis.twDialog._inertOwners(sibling);
                if (!owners.includes(ownerKey)) owners.push(ownerKey);
                sibling.setAttribute('inert', '');
                sibling.dataset.twDialogInert = 'true';
                sibling.dataset.twDialogInertOwners = owners.join(' ');
            });
            current = parent;
        }
    },

    // Lifts the inert-ing `owner` asked for. Called with no owner it lifts everything, which is what a
    // host tearing the whole page down wants.
    clearBackgroundInert: function (owner) {
        if (!document.body) return;
        document.body.querySelectorAll('[data-tw-dialog-inert="true"]').forEach(function (el) {
            const remaining = owner
                ? globalThis.twDialog._inertOwners(el).filter(function (o) { return o !== owner; })
                : [];
            if (remaining.length > 0) {
                el.dataset.twDialogInertOwners = remaining.join(' ');
                return;
            }
            el.removeAttribute('inert');
            delete el.dataset.twDialogInert;
            delete el.dataset.twDialogInertOwners;
        });
    },

    // Escape closes the topmost dialog wherever focus happens to be. A handler on the dialog element
    // alone misses the key whenever focus is not inside it: after the focused control was removed by a
    // re-render, or while a screen reader's reading cursor is elsewhere. Listening on the document
    // makes one press enough.
    //
    // Dialogs and open popovers (picker panels, select lists) share one stack, most recently opened
    // last. Escape goes to the last entry that is still on the page and still open, so a popover opened
    // from inside a dialog takes the first press and the dialog takes the next. Which one owns the key
    // is decided by what is open, never by where focus is: with a popover open, focus can be on the icon
    // button beside the field, or lost altogether, and the press must still close the popover and not
    // the dialog around it.
    _escapeStack: [],

    _pushEscape: function (entry) {
        const stack = globalThis.twDialog._escapeStack;
        const existing = stack.findIndex(function (other) { return other.surface === entry.surface; });
        if (existing >= 0) stack.splice(existing, 1);
        stack.push(entry);
        if (stack.length === 1) {
            document.addEventListener('keydown', globalThis.twDialog._onDocumentKeyDown);
        }
    },

    // A tooltip that is showing is dismissed by Escape (its component handles that). The same press must
    // not also close the dialog or popover the tooltip's control sits in.
    _tooltipOwnsEscape: function (target) {
        const wrapper = target instanceof Element ? target.closest('[data-tw-tooltip]') : null;
        if (!wrapper) return false;
        const bubble = Array.from(wrapper.children).find(function (child) { return child.getAttribute('role') === 'tooltip'; });
        return !!bubble && getComputedStyle(bubble).display !== 'none';
    },

    _onDocumentKeyDown: function (e) {
        if (e.key !== 'Escape' || e.defaultPrevented) return;
        if (globalThis.twDialog._tooltipOwnsEscape(e.target)) return;
        const stack = globalThis.twDialog._escapeStack;

        // Entries whose element has left the page were never unregistered (their component was destroyed
        // while open), so they are dropped here.
        for (let i = stack.length - 1; i >= 0; i--) {
            if (!stack[i].surface.isConnected) stack.splice(i, 1);
        }

        for (let i = stack.length - 1; i >= 0; i--) {
            const entry = stack[i];
            if (entry.isOpen && !entry.isOpen()) continue;
            if (entry.declines?.(e)) return;
            void globalThis.twPicker._invokeSafely(entry.dotnetRef, entry.method);
            return;
        }
    },

    registerEscape: function (surface, dotnetRef) {
        if (!surface || !dotnetRef) return;
        const stack = globalThis.twDialog._escapeStack;
        if (stack.some(function (entry) { return entry.surface === surface; })) return;
        globalThis.twDialog._pushEscape({ surface: surface, dotnetRef: dotnetRef, method: 'CloseFromEscape' });
    },

    unregisterEscape: function (surface) {
        const stack = globalThis.twDialog._escapeStack;
        const index = stack.findIndex(function (entry) { return entry.surface === surface; });
        if (index < 0) return;
        stack.splice(index, 1);
        if (stack.length === 0) {
            document.removeEventListener('keydown', globalThis.twDialog._onDocumentKeyDown);
        }
    },

    // Moves focus into a just-opened popover panel: onto the element the panel marks as its starting
    // point (the selected day of a date grid, whose roving tabindex is 0), otherwise the first
    // focusable element, otherwise the panel itself.
    focusPanel: function (panel) {
        if (!panel) return;
        const preferred = panel.querySelector('[data-tw-autofocus]')
            ?? panel.querySelector('[role="grid"] [tabindex="0"]');
        if (preferred && typeof preferred.focus === 'function') {
            preferred.focus();
            return;
        }
        globalThis.twDialog.focusSurface(panel);
    },

    // Records the focused element under an opaque token for later refocus (.NET can't hold a
    // raw DOM element reference).
    captureFocus: function () {
        const active = document.activeElement;
        if (!active || active === document.body) return null;

        const randomPart = crypto.getRandomValues(new Uint32Array(2)).join('');
        const token = 'tw-focus-' + Date.now().toString(36) + '-' + randomPart;
        active.dataset.twFocusToken = token;
        globalThis.twDialog._focusMap.set(token, active);
        return token;
    },

    restoreFocus: function (token) {
        if (!token) return;
        let el = globalThis.twDialog._focusMap.get(token);
        if (!el || !document.body.contains(el)) {
            el = document.querySelector('[data-tw-focus-token="' + token + '"]');
        }

        globalThis.twDialog._focusMap.delete(token);

        if (el) {
            delete el.dataset.twFocusToken;
            // preventScroll: true - closing on scroll (see twPicker.registerScrollReposition's
            // desktop close-on-scroll path) restores focus to a trigger the user just deliberately
            // scrolled away from; a default .focus() would scroll the page right back to it,
            // undoing the very scroll that closed the panel.
            if (typeof el.focus === 'function') el.focus({ preventScroll: true });
        }
    }
};

// Custom role="slider" elements (e.g. TwColorPicker's strips) need Arrow/Home/End to change value
// without triggering native scroll. A blanket @onkeydown:preventDefault in Razor would also block
// Tab, trapping focus. This listener only preventDefaults the specific keys the slider handles,
// and doesn't stop propagation, so Blazor's own keydown handling still runs normally.
globalThis.twSlider = {
    _scrollKeys: ['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Home', 'End'],

    _scrollKeyHandler: function (e) {
        if (globalThis.twSlider._scrollKeys.includes(e.key)) {
            e.preventDefault();
        }
    },

    preventScrollKeys: function (el) {
        if (!el || el.__twSliderScrollHandler) return;
        el.__twSliderScrollHandler = globalThis.twSlider._scrollKeyHandler;
        el.addEventListener('keydown', globalThis.twSlider._scrollKeyHandler);
    }
};

// Numeric field: the stepping itself runs in C#, this only does what C# can't do per keystroke.
// - Arrow Up/Down and Page Up/Down would move the caret or scroll the page, so their default is prevented.
// - The wheel would scroll the page while it steps a focused field, so its default is prevented too.
// - Before a step, a "change" is raised so Blazor commits any typed but uncommitted text first and the
//   step starts from what the user sees, not from the last committed value.
// - A printable key that the allowed pattern rejects is blocked. Pasted text is not, C# parses it instead.
globalThis.twNumeric = {
    _stepKeys: ['ArrowUp', 'ArrowDown', 'PageUp', 'PageDown'],

    _commit: function (el) {
        el.dispatchEvent(new Event('change', { bubbles: true }));
    },

    _canStep: function (el) {
        return !el.readOnly && !el.disabled;
    },

    attach: function (el, allowedPattern, wheelDisabled) {
        if (!el) return;
        globalThis.twNumeric.update(el, allowedPattern, wheelDisabled);
        if (el.__twNumeric) return;

        const keydown = function (e) {
            if (e.ctrlKey || e.metaKey || e.altKey) return;

            if (globalThis.twNumeric._stepKeys.includes(e.key)) {
                e.preventDefault();
                if (globalThis.twNumeric._canStep(el)) {
                    globalThis.twNumeric._commit(el);
                }
                return;
            }

            const allowed = el.__twNumericAllowed;
            if (allowed && e.key.length === 1 && !allowed.test(e.key)) {
                e.preventDefault();
            }
        };

        const wheel = function (e) {
            if (document.activeElement !== el || !globalThis.twNumeric._canStep(el) || el.__twNumericWheelDisabled) return;
            e.preventDefault();
            globalThis.twNumeric._commit(el);
        };

        // Pressing a button keeps focus in the field, so the keys and wheel carry on working after a click.
        const root = el.closest('[data-tw-numeric]');
        const mousedown = function (e) {
            if (!e.target.closest?.('[data-tw-field-button]')) return;
            e.preventDefault();
            if (document.activeElement === el) {
                globalThis.twNumeric._commit(el);
            }
        };

        el.__twNumeric = { keydown, wheel, root, mousedown };
        el.addEventListener('keydown', keydown);
        el.addEventListener('wheel', wheel, { passive: false });
        root?.addEventListener('mousedown', mousedown);
    },

    update: function (el, allowedPattern, wheelDisabled) {
        if (!el) return;
        try {
            el.__twNumericAllowed = allowedPattern ? new RegExp('^(?:' + allowedPattern + ')$', 'u') : null;
        } catch {
            el.__twNumericAllowed = null;
        }
        el.__twNumericWheelDisabled = !!wheelDisabled;
    },

    detach: function (el) {
        if (!el?.__twNumeric) return;
        el.removeEventListener('keydown', el.__twNumeric.keydown);
        el.removeEventListener('wheel', el.__twNumeric.wheel);
        el.__twNumeric.root?.removeEventListener('mousedown', el.__twNumeric.mousedown);
        delete el.__twNumeric;
        delete el.__twNumericAllowed;
        delete el.__twNumericWheelDisabled;
    }
};

// Masked input: keeps the field's text in the shape of a mask as the user types, pastes or deletes.
// - The mask tokens are '9' (digit), 'A' (letter) and '*' (letter or digit); any other character is a literal.
// - On every input the current text is stripped back to its raw characters and re-formatted through the mask,
//   so paste, IME, Backspace and Delete all resolve to the same, well-formed result.
// - The caret is restored to the first unfilled position, so typing carries on in place.
globalThis.twMaskedInput = {
    _tokenType: function (character) {
        if (character === '9') return 'digit';
        if (character === 'A') return 'letter';
        if (character === '*') return 'alphanumeric';
        return null;
    },

    _matches: function (type, character) {
        if (type === 'digit') return /\d/.test(character);
        if (type === 'letter') return /[A-Za-z]/.test(character);
        if (type === 'alphanumeric') return /[\dA-Za-z]/.test(character);
        return false;
    },

    _strip: function (mask, value, placeholderChar) {
        let raw = '';
        let tokenIndex = 0;
        for (const character of value) {
            // Skip the mask's literal separators to the next fillable token.
            while (tokenIndex < mask.length && !globalThis.twMaskedInput._tokenType(mask[tokenIndex])) {
                tokenIndex++;
            }
            if (tokenIndex >= mask.length) break;

            const type = globalThis.twMaskedInput._tokenType(mask[tokenIndex]);
            if (character !== placeholderChar && globalThis.twMaskedInput._matches(type, character)) {
                raw += character;
                tokenIndex++;
            }
        }
        return raw;
    },

    _format: function (mask, raw, placeholderChar, showMask) {
        let full = '';
        let rawIndex = 0;
        let lastFilled = -1;

        for (const token of mask) {
            const type = globalThis.twMaskedInput._tokenType(token);
            if (type) {
                // Fill from raw only while the next character matches this token. The first character that does not
                // (wrong type, non-ASCII, or past the end of the mask) stops filling, and every later token stays a
                // placeholder. This keeps _strip(_format(v)) === v for every token-valid v.
                if (rawIndex < raw.length && globalThis.twMaskedInput._matches(type, raw[rawIndex])) {
                    full += raw[rawIndex];
                    rawIndex++;
                    lastFilled = full.length - 1;
                } else {
                    full += placeholderChar;
                }
            } else {
                full += token;
            }
        }

        if (showMask) return full;
        return lastFilled < 0 ? '' : full.substring(0, lastFilled + 1);
    },

    _caret: function (mask, rawLength) {
        let filled = 0;
        for (let i = 0; i < mask.length; i++) {
            if (!globalThis.twMaskedInput._tokenType(mask[i])) continue;
            if (filled === rawLength) return i;
            filled++;
        }
        return mask.length;
    },

    attach: function (el, mask, placeholderChar, showMask) {
        if (!el) return;
        globalThis.twMaskedInput.update(el, mask, placeholderChar, showMask);
        if (el.__twMaskedInput) return;

        const input = function (e) {
            if (e.isComposing) return;

            const state = el.__twMaskedInputState;
            if (!state) return;

            const value = el.value || '';
            const raw = globalThis.twMaskedInput._strip(state.mask, value, state.placeholderChar);
            const formatted = globalThis.twMaskedInput._format(state.mask, raw, state.placeholderChar, state.showMask);

            if (value !== formatted) {
                const caret = globalThis.twMaskedInput._caret(state.mask, raw.length);
                el.value = formatted;
                el.setSelectionRange(caret, caret);
            }
        };

        el.__twMaskedInput = input;
        el.addEventListener('input', input);
    },

    update: function (el, mask, placeholderChar, showMask) {
        if (!el) return;
        el.__twMaskedInputState = {
            mask: mask || '',
            placeholderChar: placeholderChar || '_',
            showMask: !!showMask
        };
    },

    detach: function (el) {
        if (!el?.__twMaskedInput) return;
        el.removeEventListener('input', el.__twMaskedInput);
        delete el.__twMaskedInput;
        delete el.__twMaskedInputState;
    }
};

// One-time code input: a single native <input> laid over a row of decorative slots ([data-otp-slot]).
// - Every input and paste is filtered to the allowed characters and cut to the code's length, so pasting
//   "123 456" fills a six-digit code. Digits from other scripts (Arabic-Indic, Devanagari, ...) become 0-9.
// - The slot being typed into is marked data-active="caret" (empty, shows the caret) or data-active="char"
//   (its character is selected, so typing replaces it). This runs on the client, so it keeps up with fast typing.
// - Clicking a slot, the arrow keys, Home and End move between slots instead of the caret moving through
//   the hidden text; Backspace and Delete keep their native behaviour.
// - A read-only code marks no slot: nothing can be typed, so a caret would mislead. Its keyboard focus ring is
//   drawn around the whole field by the theme instead.
globalThis.twOtp = {
    // Turns a digit of any script into '0'-'9': Unicode lays every script's digits out as consecutive runs of ten,
    // starting at zero, so the digit is its distance from the start of its run, modulo ten.
    _digit: function (character) {
        if (!/\p{Nd}/u.test(character)) return null;
        const codePoint = character.codePointAt(0);
        let offset = 0;
        while (/\p{Nd}/u.test(String.fromCodePoint(codePoint - offset - 1))) offset++;
        return String(offset % 10);
    },

    _filter: function (value, characters, length) {
        let code = '';
        for (const character of value || '') {
            if (code.length >= length) break;

            if (characters !== 'letters') {
                const digit = globalThis.twOtp._digit(character);
                if (digit !== null) {
                    code += digit;
                    continue;
                }
            }

            if (characters !== 'digits' && /^[A-Za-z]$/.test(character)) code += character;
        }
        return code;
    },

    // Selects the character in slot `index` so typing replaces it, or puts the caret in the first empty slot.
    // A full code with the caret past its end selects the last character instead, since nothing can be added.
    _place: function (el, index) {
        const length = el.__twOtpState.length;
        const filled = el.value.length;
        const target = Math.max(0, Math.min(index, filled));

        if (target < filled) {
            el.setSelectionRange(target, target + 1);
        } else if (filled >= length) {
            el.setSelectionRange(length - 1, length);
        } else {
            el.setSelectionRange(filled, filled);
        }
    },

    // The slot range to mark, as [from, to, caret]; from is -1 when no slot is marked.
    _active: function (filled, length, start, end, focused) {
        if (!focused || length < 1) return [-1, -1, false];

        if (start === end) {
            const index = Math.min(start, length - 1);
            return [index, index, start >= filled && filled < length];
        }

        return [start, Math.min(end, length) - 1, false];
    },

    render: function (el) {
        const state = el?.__twOtpState;
        if (!state) return;

        const root = el.closest('[data-tw-otp]');
        if (!root) return;

        // While a pointer is pressed the browser's own caret is where it landed, not where the click will put it,
        // so marking it would flash the wrong slot.
        if (el.__twOtpPointer) return;

        const focused = document.activeElement === el && !el.disabled && !el.readOnly;
        const filled = el.value.length;
        const start = el.selectionStart ?? filled;
        const end = el.selectionEnd ?? filled;
        const [from, to, caret] = globalThis.twOtp._active(filled, state.length, start, end, focused);
        const mode = caret ? 'caret' : 'char';

        root.querySelectorAll('[data-otp-slot]').forEach((slot, i) => {
            if (i >= from && i <= to) {
                slot.setAttribute('data-active', mode);
            } else {
                slot.removeAttribute('data-active');
            }
        });
    },

    // The slot under a pointer: the one it is over, or else the nearest.
    _slotAt: function (el, clientX) {
        const root = el.closest('[data-tw-otp]');
        const slots = root ? Array.from(root.querySelectorAll('[data-otp-slot]')) : [];
        let nearest = 0;
        let nearestDistance = Infinity;

        slots.forEach((slot, i) => {
            const rect = slot.getBoundingClientRect();
            const distance = clientX < rect.left ? rect.left - clientX : clientX > rect.right ? clientX - rect.right : 0;
            if (distance < nearestDistance) {
                nearest = i;
                nearestDistance = distance;
            }
        });

        return nearest;
    },

    // Writes a filtered value, keeping the caret after the characters that were already before it.
    _apply: function (el, raw, caret) {
        const state = el.__twOtpState;
        const value = globalThis.twOtp._filter(raw, state.characters, state.length);
        const position = globalThis.twOtp._filter(raw.slice(0, caret), state.characters, state.length).length;
        if (el.value !== value) el.value = value;
        el.setSelectionRange(position, position);
        return position;
    },

    attach: function (el, characters, length) {
        if (!el) return;
        globalThis.twOtp.update(el, characters, length);
        if (el.__twOtp) return;

        const twOtp = globalThis.twOtp;
        const render = () => twOtp.render(el);
        const releasePointer = function () {
            el.__twOtpPointer = false;
        };

        const handlers = {
            input: function (e) {
                if (e.isComposing) return;
                const position = twOtp._apply(el, el.value, el.selectionStart ?? el.value.length);

                // Typing over a filled slot moves on to select the next character, so a code can be corrected
                // by typing straight over it. Deleting leaves the caret where it is.
                if (e.inputType?.startsWith('insert') && position < el.value.length) {
                    el.setSelectionRange(position, position + 1);
                }
                render();
            },

            paste: function (e) {
                const pasted = e.clipboardData?.getData('text') ?? '';
                const state = el.__twOtpState;
                const code = twOtp._filter(pasted, state.characters, state.length);
                e.preventDefault();
                if (el.readOnly || !code) return;

                // A whole code replaces what is there; a part of one goes in at the selection.
                const start = el.selectionStart ?? el.value.length;
                const end = el.selectionEnd ?? el.value.length;
                const raw = code.length >= state.length ? code : el.value.slice(0, start) + code + el.value.slice(end);
                const caret = code.length >= state.length ? code.length : start + code.length;

                twOtp._apply(el, raw, caret);
                el.dispatchEvent(new Event('input', { bubbles: true }));
            },

            keydown: function (e) {
                if (e.altKey || e.ctrlKey || e.metaKey || e.shiftKey || el.readOnly) return;

                const start = el.selectionStart ?? el.value.length;
                let target;

                if (e.key === 'ArrowLeft') target = start - 1;
                else if (e.key === 'ArrowRight') target = start + 1;
                else if (e.key === 'Home') target = 0;
                else if (e.key === 'End') target = el.value.length;
                else return;

                e.preventDefault();
                twOtp._place(el, Math.max(target, 0));
                render();
            },

            pointerdown: function () {
                el.__twOtpPointer = true;
            },

            // A press that never becomes a click, such as a drag off the field, still has to let go.
            pointerup: function () {
                setTimeout(function () {
                    if (!el.__twOtpPointer) return;
                    releasePointer();
                    render();
                }, 0);
            },

            pointercancel: function () {
                releasePointer();
                render();
            },

            click: function (e) {
                releasePointer();
                if (!el.readOnly) twOtp._place(el, twOtp._slotAt(el, e.clientX));
                render();
            },

            focus: function () {
                // Focus from the keyboard carries on where the code ends; a click places the caret itself.
                if (el.__twOtpPointer || el.readOnly) return render();

                twOtp._place(el, el.value.length);
                render();

                // Some browsers select all of a field's text once keyboard focus has landed; undo that.
                setTimeout(function () {
                    const all = el.selectionStart === 0 && el.selectionEnd === el.value.length && el.value.length > 1;
                    if (document.activeElement === el && all) {
                        twOtp._place(el, el.value.length);
                        render();
                    }
                }, 0);
            },

            blur: render,
            select: render,
            selectionchange: render,
            keyup: render
        };

        // Not every browser fires selectionchange on the input itself, so the document's is watched too.
        const documentSelection = function () {
            if (document.activeElement === el) render();
        };

        for (const [type, handler] of Object.entries(handlers)) el.addEventListener(type, handler);
        document.addEventListener('selectionchange', documentSelection);
        el.__twOtp = handlers;
        el.__twOtpDocumentSelection = documentSelection;
        render();
    },

    update: function (el, characters, length) {
        if (!el) return;
        el.__twOtpState = {
            characters: characters || 'digits',
            length: Math.max(1, Math.trunc(length) || 0)
        };
        if (el.__twOtp) globalThis.twOtp.render(el);
    },

    // Re-marks the active slot after the value was changed from .NET rather than by the user.
    sync: function (el) {
        globalThis.twOtp.render(el);
    },

    detach: function (el) {
        if (!el?.__twOtp) return;
        for (const [type, handler] of Object.entries(el.__twOtp)) el.removeEventListener(type, handler);
        document.removeEventListener('selectionchange', el.__twOtpDocumentSelection);
        delete el.__twOtp;
        delete el.__twOtpDocumentSelection;
        delete el.__twOtpPointer;
        delete el.__twOtpState;
    }
};

// Tabs: prevents native scroll for the WAI-ARIA APG tablist navigation keys (arrows, Home, End)
// without ever preventDefault-ing Tab, whose default action (moving focus out) must stay intact.
// Runs alongside Blazor's own keydown binding (which does the actual tab-switching in C#); a
// static `@onkeydown:preventDefault="true"` can't express this selectivity since it'd hit every key.
globalThis.twTabs = {
    _navigationKeys: new Set(['ArrowRight', 'ArrowLeft', 'ArrowUp', 'ArrowDown', 'Home', 'End']),

    _tabsKeydownHandler: function (e) {
        if (globalThis.twTabs._navigationKeys.has(e.key)) {
            e.preventDefault();
        }
    },

    // A date grid also uses Page Up and Page Down (previous and next month), which would otherwise
    // scroll the page behind the picker.
    _gridKeydownHandler: function (e) {
        if (globalThis.twTabs._navigationKeys.has(e.key) || e.key === 'PageUp' || e.key === 'PageDown') {
            e.preventDefault();
        }
    },

    registerKeydownGuard: function (tablist, includePagingKeys) {
        if (!tablist || tablist.__twTabsKeydownHandler) return;
        const handler = includePagingKeys ? globalThis.twTabs._gridKeydownHandler : globalThis.twTabs._tabsKeydownHandler;
        tablist.__twTabsKeydownHandler = handler;
        tablist.addEventListener('keydown', handler);
    },

    unregisterKeydownGuard: function (tablist) {
        if (!tablist?.__twTabsKeydownHandler) return;
        tablist.removeEventListener('keydown', tablist.__twTabsKeydownHandler);
        delete tablist.__twTabsKeydownHandler;
    },

    // A scrollable tablist: shows the button at each end only while tabs are hidden on that side, and scrolls
    // most of a tablist's width per press. In a right to left layout scrollLeft runs from 0 to negative values,
    // so positions are measured from the start whichever way the text runs.
    registerScroll: function (container) {
        if (!container || container.__twTabsScroll) return;
        const list = container.querySelector('[role="tablist"]');
        if (!list) return;
        const start = container.querySelector('[data-tw-tabs-scroll="start"]');
        const end = container.querySelector('[data-tw-tabs-scroll="end"]');

        const update = function () {
            const max = list.scrollWidth - list.clientWidth;
            const position = Math.abs(list.scrollLeft);
            if (start) start.hidden = !(max > 1 && position > 1);
            if (end) end.hidden = !(max > 1 && position < max - 1);
        };

        const scroll = function (towardEnd) {
            const rtl = globalThis.getComputedStyle(list).direction === 'rtl';
            const distance = Math.max(list.clientWidth * 0.75, 80) * (towardEnd ? 1 : -1) * (rtl ? -1 : 1);
            const reduce = globalThis.matchMedia?.('(prefers-reduced-motion: reduce)').matches;
            list.scrollBy({ left: distance, behavior: reduce ? 'auto' : 'smooth' });
        };
        const onStart = function () { scroll(false); };
        const onEnd = function () { scroll(true); };

        start?.addEventListener('click', onStart);
        end?.addEventListener('click', onEnd);
        list.addEventListener('scroll', update, { passive: true });

        // The tablist's box can stay the same while its tabs change width (a label or font loading), so each
        // tab is watched as well.
        const observer = typeof ResizeObserver === 'undefined' ? null : new ResizeObserver(update);
        if (observer) {
            observer.observe(list);
            Array.from(list.children).forEach(function (tab) { observer.observe(tab); });
        }

        container.__twTabsScroll = { list: list, start: start, end: end, onStart: onStart, onEnd: onEnd, update: update, observer: observer };
        update();
    },

    unregisterScroll: function (container) {
        const state = container?.__twTabsScroll;
        if (!state) return;
        state.start?.removeEventListener('click', state.onStart);
        state.end?.removeEventListener('click', state.onEnd);
        state.list.removeEventListener('scroll', state.update);
        state.observer?.disconnect();
        delete container.__twTabsScroll;
    }
};

// Calendar: scrolls the Day/Week time grid to a starting position (e.g. 8am) once on mount.
// Expressed as a fraction of scrollHeight, not a fixed offset, so it stays correct regardless of
// slot height (TwCalendarTheme.SlotRow can be overridden) or root font size.
globalThis.twCalendar = {
    scrollToFraction: function (container, fraction) {
        if (!container) return;
        container.scrollTop = container.scrollHeight * fraction;
    }
};

// Device detection (used by pickers to defer to the platform's native input UI on mobile).
globalThis.twDevice = {
    getPlatform: function () {
        const nav = typeof navigator !== 'undefined' ? navigator : {};
        const userAgent = nav.userAgent || '';
        const platform = nav.platform || '';
        const maxTouchPoints = nav.maxTouchPoints || 0;

        // iPadOS 13+ reports a desktop Mac UA, so touch-capable "MacIntel" is treated as iOS.
        const isIPadOS = platform === 'MacIntel' && maxTouchPoints > 1;

        if (isIPadOS || /iPhone|iPad|iPod/.test(userAgent)) {
            return 'ios';
        }

        if (/Android/.test(userAgent)) {
            return 'android';
        }

        return 'other';
    },

    prefersNativePicker: function () {
        const platform = globalThis.twDevice.getPlatform();
        return platform === 'ios' || platform === 'android';
    }
};

// Sidebar: viewport check for whether the mobile drawer's focus trap and background inert-ing
// should be armed. Matches Tailwind's "lg" breakpoint (1024px) - below it the sidebar is a modal
// drawer; above it, a persistent panel beside usable page content, where trapping focus is wrong.
globalThis.twSidebar = {
    isMobileViewport: function () {
        try {
            return !window.matchMedia('(min-width: 1024px)').matches;
        } catch (err) {
            console.error('twSidebar.isMobileViewport error', err);
            return true;
        }
    },

    scrollToTop: function (el) {
        if (el) {
            el.scrollTop = 0;
        }
    },

    // The skip link's own href would be resolved against <base href>, sending the user to the site
    // root, so the link moves focus itself. The main region is focusable, so the next Tab continues
    // from the top of the page content.
    focusMain: function (el) {
        if (!el || typeof el.focus !== 'function') return;
        el.focus();
        if (typeof el.scrollIntoView === 'function') el.scrollIntoView({ block: 'start' });
    },

    focusById: function (id) {
        const el = id ? document.getElementById(id) : null;
        if (el && typeof el.focus === 'function') el.focus();
    },

    // Below the "lg" breakpoint the open sidebar is a drawer over the page, so the page content behind
    // it is made inert: it can't be tabbed into or read while the drawer covers it. On a wider
    // viewport the sidebar sits beside the content, which must stay usable. The state is re-applied
    // when the viewport crosses the breakpoint, so widening the window never leaves the content inert.
    // Returns whether the drawer is currently acting as a modal.
    //
    // `content` is everything beside the sidebar (the top bar and the page), `nav` the sidebar itself. As a
    // drawer the sidebar traps Tab and owns Escape, like any other modal surface; the top bar it covers is
    // inert along with the page, so nothing hidden behind the drawer can take focus.
    syncDrawer: function (content, nav, isOpen, dotnetRef) {
        if (!content) return false;

        content.__twSidebarOpen = !!isOpen;

        const isModal = function () {
            return content.__twSidebarOpen && globalThis.twSidebar.isMobileViewport();
        };

        const apply = function (viewportChanged) {
            const modal = isModal();
            if (modal) {
                content.setAttribute('inert', '');
                if (nav) {
                    globalThis.twDialog.trapFocus(nav);
                    // The window was narrowed (or zoomed) with the sidebar open: it has just become a
                    // drawer over the page, so focus has to come with it.
                    if (viewportChanged === true && !nav.contains(document.activeElement)) {
                        globalThis.twDialog.focusSurface(nav);
                    }
                }
            } else {
                content.removeAttribute('inert');
                if (nav) globalThis.twDialog.releaseFocusTrap(nav);
            }
            return modal;
        };

        if (!content.__twSidebarMediaHandler && typeof window.matchMedia === 'function') {
            try {
                const query = window.matchMedia('(min-width: 1024px)');
                const onChange = function () { apply(true); };
                content.__twSidebarMediaHandler = onChange;
                content.__twSidebarMediaQuery = query;
                query.addEventListener?.('change', onChange);
            } catch (err) {
                console.error('twSidebar.syncDrawer error', err);
            }
        }

        if (nav && dotnetRef && !globalThis.twDialog._escapeStack.some(function (entry) { return entry.surface === nav; })) {
            globalThis.twDialog._pushEscape({
                surface: nav,
                dotnetRef: dotnetRef,
                method: 'CloseDrawerFromEscape',
                isOpen: isModal,
                // Escape in a search field that has text clears the text. Closing the drawer is the next press.
                declines: function (e) {
                    return e.target instanceof HTMLInputElement && e.target.type === 'search' && e.target.value !== '';
                }
            });
        }

        return apply(false);
    },

    releaseDrawer: function (content, nav) {
        if (content?.__twSidebarMediaHandler) {
            content.__twSidebarMediaQuery?.removeEventListener?.('change', content.__twSidebarMediaHandler);
            delete content.__twSidebarMediaHandler;
            delete content.__twSidebarMediaQuery;
            content.removeAttribute('inert');
        }
        if (nav) {
            globalThis.twDialog.releaseFocusTrap(nav);
            globalThis.twDialog.unregisterEscape(nav);
        }
    }
};

// Drawer: a panel that slides in from an edge of the screen. The panel stays on the page while closed so CSS can
// animate it both ways; this only manages what CSS can't: focus, Escape, and for a modal drawer the focus trap, the
// inert page behind it and the page's scroll lock.
globalThis.twDrawer = {
    _scrollLocks: 0,

    // Hiding the page's scrollbar would shift the layout sideways, so its gutter is kept while it is locked.
    _lockScroll: function () {
        const html = document.documentElement;
        if (globalThis.twDrawer._scrollLocks++ > 0) return;
        html.__twDrawerScroll = { overflow: html.style.overflow, gutter: html.style.scrollbarGutter };
        if (window.innerWidth - html.clientWidth > 0) html.style.scrollbarGutter = 'stable';
        html.style.overflow = 'hidden';
    },

    _unlockScroll: function () {
        const html = document.documentElement;
        if (globalThis.twDrawer._scrollLocks === 0 || --globalThis.twDrawer._scrollLocks > 0) return;
        const saved = html.__twDrawerScroll ?? { overflow: '', gutter: '' };
        html.style.overflow = saved.overflow;
        html.style.scrollbarGutter = saved.gutter;
        delete html.__twDrawerScroll;
    },

    // Focus goes to an element marked data-tw-autofocus, otherwise the first control in the body or footer, otherwise
    // the panel itself, so screen readers start by reading the drawer's name. The close button is skipped: landing on
    // it first would make a stray Enter close the drawer.
    _focusInitial: function (panel) {
        // A component can put the marker on its wrapper rather than on the control itself.
        const marked = panel.querySelector('[data-tw-autofocus]');
        const preferred = marked?.matches(globalThis.twDialog._focusableSelector)
            ? marked
            : globalThis.twDialog.getFocusableElements(marked)[0];
        if (preferred) {
            preferred.focus();
            return;
        }
        const first = globalThis.twDialog.getFocusableElements(panel)
            .find(function (el) { return !el.closest('[data-tw-drawer-close]'); });
        (first ?? panel).focus();
    },

    open: function (root, panel, dotnetRef, options) {
        if (!root || !panel || panel.__twDrawer) return;
        const opts = options || {};
        const owner = 'tw-drawer-' + crypto.getRandomValues(new Uint32Array(2)).join('');
        panel.__twDrawer = {
            owner: owner,
            modal: !!opts.modal,
            focusToken: globalThis.twDialog.captureFocus()
        };

        if (opts.modal) {
            globalThis.twDialog.setBackgroundInert(root, owner);
            globalThis.twDialog.trapFocus(panel);
            globalThis.twDrawer._lockScroll();
        }

        if (opts.closeOnEscape && dotnetRef) {
            globalThis.twDialog.registerEscape(panel, dotnetRef);
        }

        globalThis.twDrawer._focusInitial(panel);
    },

    // Focus is only returned when it is still in the drawer (or was lost with it). If the user clicked somewhere
    // else on the page beside a non-modal drawer, it stays there.
    close: function (panel, returnFocus) {
        const state = panel?.__twDrawer;
        if (!state) return;
        delete panel.__twDrawer;

        globalThis.twDialog.unregisterEscape(panel);
        if (state.modal) {
            globalThis.twDialog.releaseFocusTrap(panel);
            globalThis.twDialog.clearBackgroundInert(state.owner);
            globalThis.twDrawer._unlockScroll();
        }

        const active = document.activeElement;
        const focusLost = !active || active === document.body || panel.contains(active);
        if (returnFocus && focusLost) {
            globalThis.twDialog.restoreFocus(state.focusToken);
        } else if (state.focusToken) {
            globalThis.twDialog._focusMap.delete(state.focusToken);
            document.querySelector('[data-tw-focus-token="' + state.focusToken + '"]')?.removeAttribute('data-tw-focus-token');
        }
    }
};

// Roving-focus lists (TwTreeList, TwPickList): the arrow keys, Home and End move focus between the
// items, so only one item is a Tab stop. Runs client-side because a server round trip per arrow key
// would lag, and because Space and the arrows must not also scroll the page.
globalThis.twRoving = {
    _items: function (container, selector) {
        return Array.from(container.querySelectorAll(selector)).filter(function (el) {
            return el.getClientRects().length > 0 && el.getAttribute('aria-disabled') !== 'true';
        });
    },

    _mark: function (container, selector, item) {
        container.querySelectorAll(selector).forEach(function (el) {
            el.setAttribute('tabindex', el === item ? '0' : '-1');
            if (el === item) el.dataset.twRovingCurrent = 'true';
            else delete el.dataset.twRovingCurrent;
        });
    },

    // Makes sure exactly one enabled item is in the Tab order. Called after every render, since a
    // re-render resets each item's tabindex and can remove the item that held it. When the item that
    // had focus is gone (it was moved to the other list), focus goes to its neighbour instead of
    // being dropped on the page body.
    sync: function (container, selector, restoreFocus) {
        if (!container) return;
        const enabled = globalThis.twRoving._items(container, selector);
        const active = document.activeElement;
        const current = (enabled.includes(active) ? active : null)
            ?? enabled.find(function (el) { return el.dataset.twRovingCurrent === 'true'; })
            ?? enabled[0]
            ?? null;
        globalThis.twRoving._mark(container, selector, current);
        if (restoreFocus && current && (active === document.body || active === null)) {
            current.focus();
        }
    },

    attach: function (container, selector, mode) {
        if (!container) return;
        if (container.__twRovingHandler) {
            globalThis.twRoving.sync(container, selector, false);
            return;
        }

        const handler = function (e) {
            const item = e.target instanceof Element ? e.target.closest(selector) : null;
            // Keys pressed in a control nested inside an item (a tree row's checkbox) belong to it.
            if (!item || item !== e.target || !container.contains(item)) return;

            const items = globalThis.twRoving._items(container, selector);
            const index = items.indexOf(item);
            let target = null;

            switch (e.key) {
                case 'ArrowDown':
                    target = items[Math.min(index + 1, items.length - 1)];
                    break;
                case 'ArrowUp':
                    target = items[Math.max(index - 1, 0)];
                    break;
                case 'Home':
                    target = items[0];
                    break;
                case 'End':
                    target = items.at(-1);
                    break;
                case 'ArrowRight':
                case 'ArrowLeft': {
                    if (mode !== 'tree') return;
                    const expanded = item.getAttribute('aria-expanded');
                    // In a right to left tree the children sit to the left, so the keys swap roles.
                    const inwardKey = globalThis.twDirection.isRtl(container) ? 'ArrowLeft' : 'ArrowRight';
                    // Expanding and collapsing is done by the component itself; this only moves focus.
                    if (e.key === inwardKey) {
                        if (expanded === 'true') target = items[index + 1] ?? null;
                    } else if (expanded !== 'true') {
                        target = item.parentElement?.closest(selector) ?? null;
                    }
                    break;
                }
                case ' ':
                    // Blazor handles the activation; this only stops the page scrolling.
                    e.preventDefault();
                    return;
                default:
                    return;
            }

            e.preventDefault();
            if (target && target !== item) {
                globalThis.twRoving._mark(container, selector, target);
                target.focus();
            }
        };

        const onFocusIn = function (e) {
            const item = e.target instanceof Element ? e.target.closest(selector) : null;
            if (!item || item !== e.target) return;
            globalThis.twRoving._mark(container, selector, item);
        };

        container.__twRovingHandler = handler;
        container.__twRovingFocusIn = onFocusIn;
        container.addEventListener('keydown', handler);
        container.addEventListener('focusin', onFocusIn);
        globalThis.twRoving.sync(container, selector, false);
    },

    detach: function (container) {
        if (!container?.__twRovingHandler) return;
        container.removeEventListener('keydown', container.__twRovingHandler);
        container.removeEventListener('focusin', container.__twRovingFocusIn);
        delete container.__twRovingHandler;
        delete container.__twRovingFocusIn;
    }
};

// Carousel: Left and Right change slide, but not while the user is typing or operating a control
// inside a slide that uses those keys itself.
globalThis.twCarousel = {
    _arrowKeyOwners: 'input, textarea, select, [contenteditable="true"], [role="slider"], [role="tab"], ' +
        '[role="listbox"], [role="grid"], [role="tree"], [role="spinbutton"], [role="combobox"]',

    _ownsArrowKeys: function (target) {
        if (!(target instanceof Element)) return false;
        return target.closest(globalThis.twCarousel._arrowKeyOwners) !== null;
    },

    attach: function (el, dotnetRef) {
        if (!el || el.__twCarouselHandler) return;
        const handler = function (e) {
            if (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight') return;
            if (e.defaultPrevented || globalThis.twCarousel._ownsArrowKeys(e.target)) return;
            e.preventDefault();
            // The previous button sits on the right in a right to left layout, so the keys follow it there.
            const previousKey = globalThis.twDirection.isRtl(el) ? 'ArrowRight' : 'ArrowLeft';
            void globalThis.twPicker._invokeSafely(dotnetRef, e.key === previousKey ? 'PreviousSlideFromKey' : 'NextSlideFromKey');
        };
        el.__twCarouselHandler = handler;
        el.addEventListener('keydown', handler);
    },

    detach: function (el) {
        if (!el?.__twCarouselHandler) return;
        el.removeEventListener('keydown', el.__twCarouselHandler);
        delete el.__twCarouselHandler;
    },

    prefersReducedMotion: function () {
        try {
            return window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        } catch {
            return false;
        }
    }
};

// Select: keyboard navigation and highlighting for the desktop single-select listbox. Focus stays on
// the listbox itself and the highlighted option is exposed through aria-activedescendant (the ARIA
// listbox pattern), so this runs entirely client-side - a server round trip per arrow key would lag -
// and only calls back into .NET (SelectOption) once an option is committed.
globalThis.twSelect = {
    _typeaheadResetMs: 500,

    // Deselects every option of a native <select multiple>. Removing an option's selected attribute does not
    // deselect an option the user picked, so clearing has to set the property.
    deselectAll: function (select) {
        if (!select?.options) return;
        Array.from(select.options).forEach(function (option) { option.selected = false; });
    },

    attachListbox: function (listbox, dotnetRef, selectedOptionId, commitMethod) {
        if (!listbox || listbox.__twSelectAttached) return;
        listbox.__twSelectAttached = true;

        const options = function () {
            return Array.from(listbox.querySelectorAll('[role="option"]'));
        };

        const setActive = function (option) {
            options().forEach(function (o) { delete o.dataset.active; });
            if (!option) {
                listbox.removeAttribute('aria-activedescendant');
                return;
            }
            option.dataset.active = 'true';
            listbox.setAttribute('aria-activedescendant', option.id);
            option.scrollIntoView({ block: 'nearest' });
        };

        const activeIndex = function () {
            return options().findIndex(function (o) { return o.dataset.active === 'true'; });
        };

        const commit = function (option) {
            if (!option) return;
            void globalThis.twPicker._invokeSafely(dotnetRef, commitMethod || 'SelectOption', Number.parseInt(option.dataset.value, 10));
        };

        let typeahead = '';
        let typeaheadTimer;

        listbox.addEventListener('keydown', function (e) {
            const all = options();
            if (all.length === 0) return;
            const current = activeIndex();

            switch (e.key) {
                case 'ArrowDown':
                    setActive(all[Math.min(current + 1, all.length - 1)]);
                    break;
                case 'ArrowUp':
                    setActive(all[Math.max(current - 1, 0)]);
                    break;
                case 'Home':
                    setActive(all[0]);
                    break;
                case 'End':
                    setActive(all.at(-1));
                    break;
                case 'Enter':
                case ' ':
                    commit(all[current]);
                    break;
                case 'Tab':
                    // Tab closes the list and puts focus back on the field, so the next Tab moves on.
                    // The focus trap would otherwise swallow the key and leave the user stuck here.
                    e.stopPropagation();
                    void globalThis.twPicker._invokeSafely(dotnetRef, 'Close');
                    break;
                default: {
                    if (e.key.length !== 1 || e.ctrlKey || e.metaKey || e.altKey) return;
                    typeahead += e.key.toLowerCase();
                    clearTimeout(typeaheadTimer);
                    typeaheadTimer = setTimeout(function () { typeahead = ''; }, globalThis.twSelect._typeaheadResetMs);
                    // Searching from just after the current option lets repeated presses of one letter cycle.
                    const ordered = all.slice(current + 1).concat(all.slice(0, current + 1));
                    const match = ordered.find(function (o) {
                        return o.textContent.trim().toLowerCase().startsWith(typeahead);
                    });
                    if (match) setActive(match);
                    return;
                }
            }

            e.preventDefault();
        });

        listbox.addEventListener('pointermove', function (e) {
            const option = e.target.closest('[role="option"]');
            if (option && option.dataset.active !== 'true') {
                setActive(option);
            }
        });

        const initial = (selectedOptionId && document.getElementById(selectedOptionId)) || options()[0];
        setActive(initial);
        listbox.focus({ preventScroll: true });
    }
};

// Autocomplete: keyboard navigation for the suggestions list. Unlike twSelect, focus stays in the text
// field so the user can keep typing, and the highlighted suggestion is exposed through the field's
// aria-activedescendant (the APG combobox pattern). The list is found through the field's aria-controls,
// which is only set while it is shown. Runs client-side so an arrow key never waits on a server round trip.
globalThis.twAutocomplete = {
    _listbox: function (input) {
        const id = input.getAttribute('aria-controls');
        return id ? document.getElementById(id) : null;
    },

    _options: function (listbox) {
        return listbox ? Array.from(listbox.querySelectorAll('[role="option"]')) : [];
    },

    _setActive: function (input, listbox, option) {
        globalThis.twAutocomplete._options(listbox).forEach(function (o) { delete o.dataset.active; });
        if (!option) {
            input.removeAttribute('aria-activedescendant');
            return;
        }
        option.dataset.active = 'true';
        input.setAttribute('aria-activedescendant', option.id);
        option.scrollIntoView?.({ block: 'nearest' });
    },

    // The field's list, its options and the index of the highlighted one (-1 when none is).
    _state: function (input) {
        const listbox = globalThis.twAutocomplete._listbox(input);
        const all = globalThis.twAutocomplete._options(listbox);
        const activeId = input.getAttribute('aria-activedescendant');
        return { listbox, all, current: all.findIndex(function (o) { return o.id === activeId; }) };
    },

    _keyHandlers: {
        ArrowDown: function (input, dotnetRef, e, state) {
            e.preventDefault();
            if (state.all.length === 0) {
                // Alt + Arrow Down opens the list without moving into it.
                void globalThis.twPicker._invokeSafely(dotnetRef, 'OpenFromKeyboard', e.altKey ? null : 'first');
            } else if (!e.altKey) {
                globalThis.twAutocomplete._setActive(input, state.listbox, state.all[(state.current + 1) % state.all.length]);
            }
        },

        ArrowUp: function (input, dotnetRef, e, state) {
            e.preventDefault();
            if (state.all.length === 0) {
                void globalThis.twPicker._invokeSafely(dotnetRef, 'OpenFromKeyboard', 'last');
                return;
            }
            const previous = state.current <= 0 ? state.all.length - 1 : state.current - 1;
            globalThis.twAutocomplete._setActive(input, state.listbox, state.all[previous]);
        },

        Enter: function (input, dotnetRef, e, state) {
            // With nothing highlighted Enter keeps its default, so it still submits a form.
            if (state.current < 0) return;
            e.preventDefault();
            void globalThis.twPicker._invokeSafely(dotnetRef, 'SelectOption', Number.parseInt(state.all[state.current].dataset.value, 10));
        }
    },

    attach: function (input, dotnetRef) {
        if (!input || input.__twAutocomplete) return;

        const keydown = function (e) {
            if (e.ctrlKey || e.metaKey || input.readOnly || input.disabled) return;
            const handler = Object.hasOwn(globalThis.twAutocomplete._keyHandlers, e.key) ? globalThis.twAutocomplete._keyHandlers[e.key] : null;
            handler?.(input, dotnetRef, e, globalThis.twAutocomplete._state(input));
        };

        input.__twAutocomplete = { keydown };
        input.addEventListener('keydown', keydown);
    },

    // Called after each render while the list is open, and once after it closes. Options that were filtered
    // out take the highlight with them, and `highlight` ('first', 'last' or 'reset') moves it on purpose.
    refresh: function (input, highlight) {
        if (!input) return;
        const self = globalThis.twAutocomplete;
        const listbox = self._listbox(input);
        if (!listbox) {
            input.removeAttribute('aria-activedescendant');
            return;
        }

        if (!listbox.__twAutocompletePointer) {
            listbox.__twAutocompletePointer = true;
            listbox.addEventListener('pointermove', function (e) {
                const option = e.target.closest?.('[role="option"]');
                if (option && option.dataset.active !== 'true') {
                    self._setActive(input, listbox, option);
                }
            });
        }

        const all = self._options(listbox);
        if (highlight === 'first') {
            self._setActive(input, listbox, all[0]);
        } else if (highlight === 'last') {
            self._setActive(input, listbox, all.at(-1));
        } else if (highlight === 'reset') {
            self._setActive(input, listbox, null);
        } else {
            const activeId = input.getAttribute('aria-activedescendant');
            self._setActive(input, listbox, all.find(function (o) { return o.id === activeId; }) ?? null);
        }
    },

    detach: function (input) {
        if (!input?.__twAutocomplete) return;
        input.removeEventListener('keydown', input.__twAutocomplete.keydown);
        delete input.__twAutocomplete;
    }
};

// Keyboard: shared checks for key handlers.
globalThis.twKeyboard = {
    // Whether a key press belongs to IME composition (such as typing Japanese), which the IME must handle. Safari
    // reports the key that ends a composition with isComposing false, so keyCode 229, its only sign, is checked too.
    isComposing: function (e) {
        return e.isComposing || e.keyCode === 229; // NOSONAR
    }
};

// Tag input: the keys and paste that turn typed text into tags. Enter and the separator keys are stopped here, so
// Enter never submits the form and a comma is never typed into the field, and the field's text is handed to .NET to
// become a tag. Enter on a highlighted suggestion is handled by twAutocomplete (attached first), which prevents its
// default, so it is skipped here. Pasted text holding a separator or a line break is split in .NET instead of being
// inserted, since a single-line field would otherwise strip the line breaks. Keys typed during IME composition are
// left to the IME.
globalThis.twTagInput = {
    // Whether `text` holds anything that splits it into more than one tag.
    _splits: function (text, separators) {
        if (/[\r\n\t]/.test(text)) return true;
        for (const separator of separators) {
            if (text.includes(separator)) return true;
        }
        return false;
    },

    attach: function (input, dotnetRef, separators) {
        if (!input || input.__twTagInput) return;

        const state = { separators: separators || '' };

        const keydown = function (e) {
            if (globalThis.twKeyboard.isComposing(e) || e.ctrlKey || e.metaKey || e.altKey) return;
            if (input.readOnly || input.disabled || e.defaultPrevented) return;

            const isSeparator = e.key.length === 1 && state.separators.includes(e.key);
            if (e.key !== 'Enter' && !isSeparator) return;

            // Enter in an empty field keeps its default, so it still submits a form.
            if (e.key === 'Enter' && input.value.trim() === '') return;

            e.preventDefault();
            if (input.value.trim() !== '') {
                void globalThis.twPicker._invokeSafely(dotnetRef, 'CommitText', input.value);
            }
        };

        const paste = function (e) {
            if (input.readOnly || input.disabled) return;
            const pasted = e.clipboardData?.getData('text') ?? '';
            if (!globalThis.twTagInput._splits(pasted, state.separators)) return;

            e.preventDefault();
            const start = input.selectionStart ?? input.value.length;
            const end = input.selectionEnd ?? input.value.length;
            const combined = input.value.slice(0, start) + pasted + input.value.slice(end);
            void globalThis.twPicker._invokeSafely(dotnetRef, 'PasteText', combined);
        };

        input.__twTagInput = { keydown, paste, state };
        input.addEventListener('keydown', keydown);
        input.addEventListener('paste', paste);
    },

    update: function (input, separators) {
        if (!input?.__twTagInput) return;
        input.__twTagInput.state.separators = separators || '';
    },

    detach: function (input) {
        if (!input?.__twTagInput) return;
        input.removeEventListener('keydown', input.__twTagInput.keydown);
        input.removeEventListener('paste', input.__twTagInput.paste);
        delete input.__twTagInput;
    }
};

// Text editor: the editing area of TwTextEditor, a contenteditable element. Formatting runs through the browser's own
// editing commands (document.execCommand), so typing, undo and redo, spell checking and screen reader support behave as
// in any editable field. Everything that enters the area (a value from .NET, pasted or dropped content) and everything
// handed back to .NET goes through an allowlist sanitizer, so only the tags the editor can produce survive and links
// keep only safe addresses. The selection is remembered while focus is in the toolbar, so a command applies to the text
// that was selected before a toolbar control took focus.
globalThis.twTextEditor = {
    // Tags kept as they are, by the name they are written out with.
    _allowed: new Set(['P', 'BR', 'STRONG', 'EM', 'U', 'S', 'H1', 'H2', 'H3', 'UL', 'OL', 'LI', 'BLOCKQUOTE', 'PRE', 'CODE', 'A']),

    // Tags written out under another name: the browser's <b> and <i> become <strong> and <em>, and headings below the
    // third level become third level headings.
    _renamed: { B: 'STRONG', I: 'EM', STRIKE: 'S', DEL: 'S', H4: 'H3', H5: 'H3', H6: 'H3', DIV: 'P' },

    // Tags dropped with everything inside them. Any other tag is unwrapped, keeping its text.
    _dropped: new Set(['SCRIPT', 'STYLE', 'TEMPLATE', 'NOSCRIPT', 'IFRAME', 'FRAME', 'FRAMESET', 'OBJECT', 'EMBED', 'APPLET',
        'SVG', 'MATH', 'HEAD', 'TITLE', 'META', 'LINK', 'BASE', 'TEXTAREA', 'SELECT', 'OPTION', 'BUTTON', 'INPUT', 'FORM',
        'IMG', 'PICTURE', 'VIDEO', 'AUDIO', 'SOURCE', 'TRACK', 'CANVAS', 'MAP', 'AREA']),

    // Elements that hold inline content, so a run of loose text at the top level is wrapped in a paragraph.
    _blocks: new Set(['P', 'H1', 'H2', 'H3', 'UL', 'OL', 'BLOCKQUOTE', 'PRE']),

    _marks: { Bold: 'bold', Italic: 'italic', Underline: 'underline', Strikethrough: 'strikeThrough', BulletList: 'insertUnorderedList', NumberedList: 'insertOrderedList' },

    _blockTags: { Paragraph: 'P', Heading1: 'H1', Heading2: 'H2', Heading3: 'H3', Blockquote: 'BLOCKQUOTE', CodeBlock: 'PRE' },

    _commands: { Undo: 'undo', Redo: 'redo', ClearFormatting: 'removeFormat', SelectAll: 'selectAll' },

    // Returns the address when it is safe to link to (http, https, mailto, tel, or a relative address), otherwise null.
    // Control characters and white space are removed first, since browsers ignore them inside "java\nscript:".
    safeHref: function (href) {
        if (typeof href !== 'string') return null;
        const trimmed = href.trim();
        if (trimmed === '') return null;
        const compact = trimmed.replace(/[\u0000- \u007f-\u009f]/g, '');
        const scheme = /^([a-z][a-z0-9+.-]*):/i.exec(compact);
        if (!scheme) return trimmed;
        return ['http', 'https', 'mailto', 'tel'].includes(scheme[1].toLowerCase()) ? trimmed : null;
    },

    // Parses HTML in an inert document (nothing in it runs or loads) and rebuilds it from the allowed tags only.
    sanitize: function (html) {
        if (!html) return '';
        const source = new DOMParser().parseFromString('<body>' + html + '</body>', 'text/html').body;
        const doc = document.implementation.createHTMLDocument('');
        const root = doc.createElement('div');
        this._copyChildren(source, root, doc, true);
        this._wrapLooseInline(root, doc);
        return root.innerHTML;
    },

    _copyChildren: function (source, target, doc, atRoot) {
        for (const child of Array.from(source.childNodes)) {
            if (child.nodeType === 3) {
                target.appendChild(doc.createTextNode(child.nodeValue));
            } else if (child.nodeType === 1) {
                this._copyElement(child, target, doc, atRoot);
            }
        }
    },

    // Copies one element: an allowed tag is rebuilt without its attributes (a link keeps a safe address), a dropped tag
    // is skipped with what is inside it, and any other tag is unwrapped, keeping its text.
    _copyElement: function (child, target, doc, atRoot) {
        const name = child.tagName.toUpperCase();
        if (this._dropped.has(name)) return;

        const tag = this._tagFor(name, target, atRoot);
        const href = tag === 'A' ? this.safeHref(child.getAttribute('href')) : null;
        if (!tag || (tag === 'A' && !href)) {
            this._copyChildren(child, target, doc, atRoot);
            return;
        }

        const el = doc.createElement(tag.toLowerCase());
        if (href) el.setAttribute('href', href);
        target.appendChild(el);
        this._copyChildren(child, el, doc, false);
    },

    // The tag an element is written out as, or null when it is unwrapped. A <div> is only a paragraph at the top level
    // or in a quote; elsewhere, such as in a list item, it is unwrapped so paragraphs never nest.
    _tagFor: function (name, target, atRoot) {
        if (name === 'DIV' && !(atRoot || target.tagName === 'BLOCKQUOTE')) return null;
        const tag = this._renamed[name] || name;
        return this._allowed.has(tag) ? tag : null;
    },

    // Wraps each run of text and inline elements sitting directly in `root` in a paragraph.
    _wrapLooseInline: function (root, doc) {
        let paragraph = null;
        for (const child of Array.from(root.childNodes)) {
            const isBlock = child.nodeType === 1 && this._blocks.has(child.tagName);
            if (isBlock) {
                paragraph = null;
                continue;
            }
            if (child.nodeType === 3 && child.nodeValue.trim() === '' && !paragraph) {
                child.remove();
                continue;
            }
            if (!paragraph) {
                paragraph = doc.createElement('p');
                child.before(paragraph);
            }
            paragraph.appendChild(child);
        }
    },

    // The content as sanitized HTML, or an empty string when there is no text, so an empty editor binds as empty.
    getHtml: function (editor) {
        if (!editor) return '';
        if ((editor.textContent || '').trim() === '') return '';
        return this.sanitize(editor.innerHTML);
    },

    // The content as plain text, with a line break between paragraphs, list items and line breaks.
    getText: function (editor) {
        if (!editor) return '';
        const state = { lines: [], line: '' };
        this._collectText(editor, state);
        if (state.line !== '') state.lines.push(state.line);
        return state.lines.join('\n');
    },

    // Adds the text inside `node` to `state`, ending a line at each line break and around each block.
    _collectText: function (node, state) {
        const endLine = () => {
            if (state.line !== '') {
                state.lines.push(state.line);
                state.line = '';
            }
        };

        for (const child of Array.from(node.childNodes)) {
            if (child.nodeType === 3) {
                state.line += child.nodeValue;
            } else if (child.nodeType === 1 && child.tagName === 'BR') {
                state.lines.push(state.line);
                state.line = '';
            } else if (child.nodeType === 1) {
                const isBlock = this._blocks.has(child.tagName) || child.tagName === 'LI' || child.tagName === 'DIV';
                if (isBlock) endLine();
                this._collectText(child, state);
                if (isBlock) endLine();
            }
        }
    },

    // The number of characters, not counting line breaks.
    getLength: function (editor) {
        return editor ? (editor.textContent || '').length : 0;
    },

    setHtml: function (editor, html) {
        if (!editor) return '';
        editor.innerHTML = this.sanitize(html);
        this._updateEmpty(editor);
        const state = editor.__twTextEditor;
        const value = this.getHtml(editor);
        if (state) {
            state.lastHtml = value;
            state.range = null;
        }
        return value;
    },

    // Marks the area as empty so its placeholder shows. A list, quote or heading with no text yet is not empty, so the
    // placeholder never sits over a bullet.
    _updateEmpty: function (editor) {
        const empty = (editor.textContent || '') === '' && !editor.querySelector('li,blockquote,pre,h1,h2,h3');
        editor.toggleAttribute('data-empty', empty);
    },

    // Whether the area can be edited: it is contenteditable and not read-only or disabled.
    _editable: function (editor) {
        if (typeof editor.isContentEditable === 'boolean') return editor.isContentEditable;
        return editor.getAttribute('contenteditable') === 'true';
    },

    _inEditor: function (editor, node) {
        return !!node && (node === editor || editor.contains(node));
    },

    // Puts focus back in the area with the selection it had, or the caret at the end when it never had one.
    // The selection is read before focusing, since focusing an editable element can move the caret to its start.
    _restore: function (editor) {
        const state = editor.__twTextEditor;
        const selection = document.getSelection();
        let range = null;
        if (selection && selection.rangeCount > 0 && this._inEditor(editor, selection.getRangeAt(0).commonAncestorContainer)) {
            range = selection.getRangeAt(0).cloneRange();
        } else if (state?.range && this._inEditor(editor, state.range.commonAncestorContainer)) {
            range = state.range;
        } else {
            range = document.createRange();
            range.selectNodeContents(editor);
            range.collapse(false);
        }

        if (document.activeElement !== editor) editor.focus({ preventScroll: true });
        if (!selection) return;
        selection.removeAllRanges();
        selection.addRange(range);
    },

    _exec: function (command, value) {
        if (!('execCommand' in document)) return false;
        try {
            // No standard API replaces execCommand for editable content yet, and every browser still supports it.
            return document.execCommand(command, false, value); // NOSONAR
        } catch {
            return false;
        }
    },

    _queryState: function (command) {
        if (!('queryCommandState' in document)) return null;
        try {
            // The browser's own state is the only way to know about formatting turned on at an empty caret.
            return document.queryCommandState(command); // NOSONAR
        } catch {
            return null;
        }
    },

    // The innermost paragraph-level tag around `node`, or P when the text is not inside one.
    _blockOf: function (editor, node) {
        for (let n = node; n && n !== editor; n = n.parentNode) {
            if (n.nodeType === 1 && ['P', 'H1', 'H2', 'H3', 'BLOCKQUOTE', 'PRE'].includes(n.tagName)) return n.tagName;
        }
        return 'P';
    },

    // The formats at the selection, by their TextEditorFormat names, with where the selection is, or null when the
    // selection is outside the area.
    getState: function (editor) {
        const selection = document.getSelection();
        if (!editor || !selection || selection.rangeCount === 0) return null;
        const range = selection.getRangeAt(0);
        if (!this._inEditor(editor, range.commonAncestorContainer)) return null;

        const ancestors = this._ancestors(editor, range.startContainer);
        const link = ancestors.find(el => el.tagName === 'A')?.getAttribute('href') ?? null;
        const list = ancestors.find(el => el.tagName === 'UL' || el.tagName === 'OL');

        const formats = this._marksAt(new Set(ancestors.map(el => el.tagName)));
        const block = this._blockOf(editor, range.startContainer);
        formats.push(Object.keys(this._blockTags).find(k => this._blockTags[k] === block));
        if (list) formats.push(list.tagName === 'UL' ? 'BulletList' : 'NumberedList');
        if (link !== null) formats.push('Link');

        const before = document.createRange();
        before.selectNodeContents(editor);
        before.setEnd(range.startContainer, range.startOffset);

        return { index: before.toString().length, length: range.toString().length, formats, link };
    },

    // The elements from `node` up to the area, innermost first.
    _ancestors: function (editor, node) {
        const elements = [];
        for (let n = node; n && n !== editor; n = n.parentNode) {
            if (n.nodeType === 1) elements.push(n);
        }
        return elements;
    },

    // The marks at the selection. The browser's own state comes first, since it knows about bold turned on at an empty
    // caret; the elements around the selection are the fallback where the browser has no state.
    _marksAt: function (tags) {
        const marks = [
            ['Bold', 'bold', ['STRONG', 'B']],
            ['Italic', 'italic', ['EM', 'I']],
            ['Underline', 'underline', ['U']],
            ['Strikethrough', 'strikeThrough', ['S', 'STRIKE', 'DEL']]
        ];
        return marks
            .filter(([, command, elements]) => {
                const queried = this._queryState(command);
                return queried === true || (queried === null && elements.some(t => tags.has(t)));
            })
            .map(([name]) => name);
    },

    // Applies a TextEditorFormat or command by name to the selection. A quote or code block applied to one turns it back
    // into a paragraph. Focus goes back to the toolbar control that ran the command, so keyboard users stay there.
    format: function (editor, name) {
        const state = editor?.__twTextEditor;
        if (!state || !this._editable(editor)) return;
        if (!this._marks[name] && !this._blockTags[name] && !this._commands[name]) return;

        const previous = document.activeElement;
        this._restore(editor);

        // A picker that is still open, such as the text style list while it handles the choice, keeps focus inside its
        // panel, and the browser only runs editing commands while the area has focus. Wait for the picker to close.
        if (document.activeElement !== editor) {
            this._whenFocused(editor, () => this._apply(editor, name, previous));
            return;
        }

        this._apply(editor, name, previous);
    },

    // Runs `action` once the area can take focus, trying again on each animation frame for about a second.
    _whenFocused: function (editor, action) {
        const next = typeof requestAnimationFrame === 'function' ? requestAnimationFrame : (f => setTimeout(f, 16));
        let tries = 0;
        const attempt = () => {
            if (!editor.isConnected || !editor.__twTextEditor) return;
            this._restore(editor);
            if (document.activeElement === editor) {
                action();
            } else if (++tries < 60) {
                next(attempt);
            }
        };
        next(attempt);
    },

    _apply: function (editor, name, previous) {
        if (this._marks[name]) {
            this._exec(this._marks[name]);
        } else if (this._blockTags[name]) {
            const selection = document.getSelection();
            const current = selection && selection.rangeCount > 0 ? this._blockOf(editor, selection.getRangeAt(0).startContainer) : 'P';
            const tag = this._blockTags[name];
            const toggleOff = current === tag && (tag === 'BLOCKQUOTE' || tag === 'PRE');
            this._exec('formatBlock', '<' + (toggleOff ? 'p' : tag.toLowerCase()) + '>');
        } else {
            this._exec(this._commands[name]);
            if (name === 'ClearFormatting') this._exec('unlink');
        }

        this._changed(editor, true);
        this._returnFocus(editor, previous);
    },

    _returnFocus: function (editor, previous) {
        const toolbar = this._toolbar(editor);
        if (toolbar && previous && previous !== editor && toolbar.contains(previous) && previous.isConnected) {
            previous.focus({ preventScroll: true });
        }
    },

    _toolbar: function (editor) {
        const id = editor.__twTextEditor?.toolbarId;
        return id ? document.getElementById(id) : null;
    },

    // Links the selection to `url`, changing the link the caret is in, or inserts the address as linked text when
    // nothing is selected.
    link: function (editor, url) {
        const state = editor?.__twTextEditor;
        const href = this.safeHref(url);
        if (!state || !href || !this._editable(editor)) return;

        this._restore(editor);
        const selection = document.getSelection();
        const range = selection.getRangeAt(0);
        const anchor = this._closest(editor, range.startContainer, 'A');

        if (anchor) {
            anchor.setAttribute('href', href);
        } else if (range.collapsed) {
            const a = document.createElement('a');
            a.setAttribute('href', href);
            a.textContent = url.trim();
            if (!this._exec('insertHTML', a.outerHTML)) {
                range.insertNode(a);
                range.setStartAfter(a);
                range.collapse(true);
                selection.removeAllRanges();
                selection.addRange(range);
            }
        } else if (!this._exec('createLink', href)) {
            const a = document.createElement('a');
            a.setAttribute('href', href);
            a.appendChild(range.extractContents());
            range.insertNode(a);
        }
        this._changed(editor, true);
    },

    // Removes the link the caret is in, or the links in the selection.
    unlink: function (editor) {
        const state = editor?.__twTextEditor;
        if (!state || !this._editable(editor)) return;

        this._restore(editor);
        const selection = document.getSelection();
        const range = selection.getRangeAt(0);
        const anchor = this._closest(editor, range.startContainer, 'A');
        if (range.collapsed && anchor) {
            const whole = document.createRange();
            whole.selectNodeContents(anchor);
            selection.removeAllRanges();
            selection.addRange(whole);
        }
        if (!this._exec('unlink') && anchor) {
            anchor.replaceWith(...anchor.childNodes);
        }
        this._changed(editor, true);
    },

    _closest: function (editor, node, tag) {
        for (let n = node; n && n !== editor; n = n.parentNode) {
            if (n.nodeType === 1 && n.tagName === tag) return n;
        }
        return null;
    },

    focus: function (editor) {
        if (editor) this._restore(editor);
    },

    // Moves focus to the toolbar's control that holds its Tab stop, or its first control.
    focusToolbar: function (editor) {
        const toolbar = this._toolbar(editor);
        if (!toolbar) return false;
        const target = toolbar.querySelector('[tabindex="0"]:not([disabled])')
            || toolbar.querySelector('button:not([disabled]):not([tabindex="-1"]), input:not([disabled]), select:not([disabled])');
        if (!target) return false;
        target.focus();
        return true;
    },

    // Called after any change: refreshes the placeholder, and sends the content to .NET, at once when `flush` is set,
    // otherwise once typing pauses for the debounce interval.
    _changed: function (editor, flush) {
        const state = editor.__twTextEditor;
        if (!state) return;
        this._updateEmpty(editor);
        clearTimeout(state.timer);
        if (flush || state.debounce <= 0) {
            this._emit(editor);
        } else {
            state.timer = setTimeout(() => this._emit(editor), state.debounce);
        }
        this._emitState(editor);
    },

    _emit: function (editor) {
        const state = editor.__twTextEditor;
        if (!state) return;
        clearTimeout(state.timer);
        state.timer = null;
        const html = this.getHtml(editor);
        if (html === state.lastHtml) return;
        state.lastHtml = html;
        void globalThis.twPicker._invokeSafely(state.dotnetRef, 'NotifyInput', html, this.getText(editor), this.getLength(editor));
    },

    _emitState: function (editor) {
        const state = editor.__twTextEditor;
        const current = this.getState(editor);
        if (!state || !current) return;
        state.range = document.getSelection().getRangeAt(0).cloneRange();
        const key = JSON.stringify(current);
        if (key === state.lastState) return;
        state.lastState = key;
        void globalThis.twPicker._invokeSafely(state.dotnetRef, 'NotifyState', current);
    },

    // The format or command a shortcut runs, from the key pressed with Ctrl (or Cmd on a Mac), or null.
    _shortcut: function (e) {
        if (!(e.ctrlKey || e.metaKey)) return null;
        if (e.altKey && !e.shiftKey) {
            return { Digit0: 'Paragraph', Digit1: 'Heading1', Digit2: 'Heading2', Digit3: 'Heading3' }[e.code] ?? null;
        }
        if (e.shiftKey && !e.altKey) {
            return { Digit7: 'NumberedList', Digit8: 'BulletList', Digit9: 'Blockquote', KeyX: 'Strikethrough' }[e.code] ?? null;
        }
        if (e.altKey) return null;
        return { b: 'Bold', i: 'Italic', u: 'Underline', k: 'Link', '\\': 'ClearFormatting' }[(e.key || '').toLowerCase()] ?? null;
    },

    attach: function (editor, dotnetRef, options) {
        if (!editor || editor.__twTextEditor) return;
        const state = {
            dotnetRef,
            toolbarId: options?.toolbarId || null,
            debounce: options?.debounce ?? 0,
            lastHtml: this.getHtml(editor),
            lastState: null,
            range: null,
            timer: null
        };

        const input = () => { this._changed(editor, false); };

        const selectionchange = () => {
            const selection = document.getSelection();
            if (!selection || selection.rangeCount === 0) return;
            if (!this._inEditor(editor, selection.getRangeAt(0).commonAncestorContainer)) return;
            this._emitState(editor);
        };

        const keydown = (e) => {
            if (globalThis.twKeyboard.isComposing(e)) return;

            if (e.altKey && e.key === 'F10') {
                if (this.focusToolbar(editor)) e.preventDefault();
                return;
            }

            if (!this._editable(editor)) return;
            const name = this._shortcut(e);
            if (!name) return;
            e.preventDefault();
            if (name === 'Link') {
                const current = document.getSelection();
                if (current && current.rangeCount > 0) state.range = current.getRangeAt(0).cloneRange();
                void globalThis.twPicker._invokeSafely(dotnetRef, 'OpenLinkPanel');
                return;
            }
            this.format(editor, name);
        };

        const paste = (e) => {
            if (!this._editable(editor)) return;
            e.preventDefault();
            const html = e.clipboardData?.getData('text/html') ?? '';
            const text = e.clipboardData?.getData('text/plain') ?? '';
            const clean = html ? this.sanitize(html) : '';
            if (!(clean !== '' && this._exec('insertHTML', clean)) && text) this._exec('insertText', text);
            this._changed(editor, false);
        };

        // Dropped content is inserted as plain text at the drop point, so markup from another page never reaches the
        // area unsanitized.
        const drop = (e) => {
            if (!this._editable(editor)) return;
            e.preventDefault();
            const text = e.dataTransfer?.getData('text/plain') ?? '';
            if (!text) return;
            let range = null;
            const position = typeof document.caretPositionFromPoint === 'function'
                ? document.caretPositionFromPoint(e.clientX, e.clientY)
                : null;
            if (position) {
                range = document.createRange();
                range.setStart(position.offsetNode, position.offset);
            }
            editor.focus({ preventScroll: true });
            if (range && this._inEditor(editor, range.startContainer)) {
                const selection = document.getSelection();
                selection.removeAllRanges();
                selection.addRange(range);
            }
            this._exec('insertText', text);
            this._changed(editor, false);
        };

        const focus = () => {
            // New paragraphs are <p> rather than <div>, and formatting is written as tags rather than inline styles.
            this._exec('defaultParagraphSeparator', 'p');
            this._exec('styleWithCSS', false);
            void globalThis.twPicker._invokeSafely(dotnetRef, 'NotifyFocus');
        };

        const blur = () => {
            if (state.timer) this._emit(editor);
            void globalThis.twPicker._invokeSafely(dotnetRef, 'NotifyBlur');
        };

        editor.__twTextEditor = Object.assign(state, { input, selectionchange, keydown, paste, drop, focus, blur });
        editor.addEventListener('input', input);
        editor.addEventListener('keydown', keydown);
        editor.addEventListener('paste', paste);
        editor.addEventListener('drop', drop);
        editor.addEventListener('focus', focus);
        editor.addEventListener('blur', blur);
        document.addEventListener('selectionchange', selectionchange);
        this._updateEmpty(editor);
    },

    update: function (editor, options) {
        const state = editor?.__twTextEditor;
        if (!state) return;
        state.toolbarId = options?.toolbarId || null;
        state.debounce = options?.debounce ?? 0;
    },

    // Sends any change still waiting for the debounce interval to .NET straight away.
    flush: function (editor) {
        if (editor?.__twTextEditor?.timer) this._emit(editor);
    },

    detach: function (editor) {
        const state = editor?.__twTextEditor;
        if (!state) return;
        clearTimeout(state.timer);
        editor.removeEventListener('input', state.input);
        editor.removeEventListener('keydown', state.keydown);
        editor.removeEventListener('paste', state.paste);
        editor.removeEventListener('drop', state.drop);
        editor.removeEventListener('focus', state.focus);
        editor.removeEventListener('blur', state.blur);
        document.removeEventListener('selectionchange', state.selectionchange);
        delete editor.__twTextEditor;
    },

    // The link address field: Enter applies the link (without submitting a surrounding form) and Escape cancels. The
    // field is focused with its text selected, so a link being changed can be retyped at once.
    bindLinkInput: function (id, dotnetRef) {
        const input = id ? document.getElementById(id) : null;
        if (!input) return;
        if (!input.__twTextEditorLink) {
            input.__twTextEditorLink = true;
            input.addEventListener('keydown', function (e) {
                if (globalThis.twKeyboard.isComposing(e)) return;
                if (e.key === 'Enter') {
                    e.preventDefault();
                    void globalThis.twPicker._invokeSafely(dotnetRef, 'ApplyLink', input.value);
                } else if (e.key === 'Escape') {
                    e.preventDefault();
                    e.stopPropagation();
                    void globalThis.twPicker._invokeSafely(dotnetRef, 'CloseLinkPanel');
                }
            });
        }
        input.focus();
        if (typeof input.select === 'function') input.select();
    }
};

// Color picker: touch events. Blazor's TouchEventArgs only gives viewport-relative clientX/clientY
// (unlike MouseEventArgs' element-relative offsetX/offsetY), so these helpers translate a touch
// point the same way the mouse handlers already do via e.OffsetX/e.OffsetY.
globalThis.twColorPicker = {
    relativePosition: function (el, clientX, clientY) {
        if (!el) return [0, 0];
        const rect = el.getBoundingClientRect();
        return [clientX - rect.left, clientY - rect.top];
    },
    // Measures actual rendered size so drag math uses real layout instead of a hardcoded guess -
    // stays correct across responsive breakpoints, zoom, or an overridden dialog width.
    getSize: function (el) {
        if (!el) return [0, 0];
        const rect = el.getBoundingClientRect();
        return [rect.width, rect.height];
    },
    // Feature-detects the EyeDropper API (Chromium-only) so the pick-from-screen button can be
    // omitted where unsupported instead of showing one that throws on click.
    supportsEyeDropper: function () {
        return typeof EyeDropper !== 'undefined';
    },
    // Opens the native eyedropper, resolving to the picked hex color or null if unavailable or
    // cancelled (Escape/click-away raises AbortError, a normal cancellation here).
    openEyeDropper: async function () {
        if (typeof EyeDropper === 'undefined') return null;
        try {
            const result = await new EyeDropper().open();
            return result.sRGBHex;
        } catch (err) {
            // AbortError = user cancelled, not worth logging; anything else is unexpected.
            if (err?.name !== 'AbortError') {
                console.error('twColorPicker.openEyeDropper error', err);
            }
            return null;
        }
    }
};

// Skeleton: measures a TwSkeleton's hidden ChildContent so C# can generate placeholder blocks
// shaped like it, instead of one generic box. A ResizeObserver re-measures on any layout change
// (render, breakpoints, image load, resize) and reports via dotnetRef; no separate "measure once"
// entry point is needed since ResizeObserver already fires immediately on observe().
globalThis.twSkeleton = {
    _observers: new WeakMap(),

    // Elements with no visible element children are "leaves" that get a placeholder box; elements
    // with visible children are structural wrappers (e.g. TwCard's container div) and are walked
    // into instead, so the skeleton follows real content down to its actual text/image/icon boxes.
    _isVisible: function (el, rect) {
        const style = getComputedStyle(el);
        if (style.display === 'none' || style.visibility === 'collapse') return false;
        rect = rect || el.getBoundingClientRect();
        return rect.width > 0 && rect.height > 0;
    },

    _hasVisibleElementChildren: function (el) {
        // Wrapped because Array.some's callback also passes (index, array), which would leak into
        // _isVisible's optional "rect" parameter if passed directly.
        return Array.from(el.children).some(function (child) {
            return globalThis.twSkeleton._isVisible(child);
        });
    },

    // "Round" means every corner's border-radius covers at least half the shorter side - catches
    // both a circular avatar and a "rounded-full" badge without special-casing classes or tags.
    _isRound: function (el, rect) {
        const style = getComputedStyle(el);
        const radii = [
            style.borderTopLeftRadius,
            style.borderTopRightRadius,
            style.borderBottomLeftRadius,
            style.borderBottomRightRadius
        ];
        const minSide = Math.min(rect.width, rect.height);
        return radii.every(function (radius) {
            return Number.parseFloat(radius) >= (minSide / 2) - 1;
        });
    },

    // One skeleton bar per wrapped visual line, not one box per paragraph - Range.getClientRects()
    // gives exactly that, one rect per line a text node wraps onto.
    _textLineRects: function (el, containerRect) {
        const rects = [];
        const walker = document.createTreeWalker(el, NodeFilter.SHOW_TEXT, {
            acceptNode: function (node) {
                return node.textContent.trim().length > 0 ? NodeFilter.FILTER_ACCEPT : NodeFilter.FILTER_REJECT;
            }
        });

        let node;
        while ((node = walker.nextNode())) {
            const range = document.createRange();
            range.selectNodeContents(node);
            const clientRects = range.getClientRects();
            for (const lineRect of clientRects) {
                if (lineRect.width <= 0 || lineRect.height <= 0) continue;
                rects.push({
                    top: lineRect.top - containerRect.top,
                    left: lineRect.left - containerRect.left,
                    width: lineRect.width,
                    height: lineRect.height,
                    shape: 'text'
                });
            }
        }

        return rects;
    },

    _walk: function (el, containerRect, out) {
        const rect = el.getBoundingClientRect();
        if (!globalThis.twSkeleton._isVisible(el, rect)) return;

        if (globalThis.twSkeleton._hasVisibleElementChildren(el)) {
            Array.from(el.children).forEach(function (child) {
                globalThis.twSkeleton._walk(child, containerRect, out);
            });
            return;
        }

        // A round leaf (e.g. an avatar with initials) is always one circle, even with text content -
        // splitting "JD" into its own text line would misrepresent it.
        if (globalThis.twSkeleton._isRound(el, rect)) {
            out.push({
                top: rect.top - containerRect.top,
                left: rect.left - containerRect.left,
                width: rect.width,
                height: rect.height,
                shape: 'circle'
            });
            return;
        }

        const hasText = el.textContent && el.textContent.trim().length > 0;
        if (hasText) {
            const lines = globalThis.twSkeleton._textLineRects(el, containerRect);
            if (lines.length > 0) {
                out.push(...lines);
                return;
            }
        }

        out.push({
            top: rect.top - containerRect.top,
            left: rect.left - containerRect.left,
            width: rect.width,
            height: rect.height,
            shape: 'rect'
        });
    },

    _measure: function (container) {
        const containerRect = container.getBoundingClientRect();
        const out = [];
        Array.from(container.children).forEach(function (child) {
            globalThis.twSkeleton._walk(child, containerRect, out);
        });
        return out;
    },

    observe: function (container, dotnetRef) {
        if (!container || globalThis.twSkeleton._observers.has(container)) return;

        const emit = function () {
            try {
                dotnetRef.invokeMethodAsync('OnRectsMeasured', globalThis.twSkeleton._measure(container));
            } catch (err) {
                console.error('twSkeleton emit error', err);
            }
        };

        const observer = new ResizeObserver(emit);
        observer.observe(container);
        globalThis.twSkeleton._observers.set(container, observer);
        emit();
    },

    unobserve: function (container) {
        if (!container) return;
        const observer = globalThis.twSkeleton._observers.get(container);
        if (observer) {
            observer.disconnect();
            globalThis.twSkeleton._observers.delete(container);
        }
    }
};

// Tooltips: a touch screen has no hover and a tap does not give keyboard focus, so the hover and focus
// styles never reveal a bubble there. One document listener opens the tooltip under a touch or pen tap by
// marking its wrapper (the theme reveals the bubble for a marked wrapper) and closes it on the next tap
// anywhere, so at most one is open. Mouse input is left to the hover styles.
// A bubble is absolutely positioned inside its wrapper, so a scrolling ancestor such as a table's scroll area would
// cut it off. While a bubble inside one is showing it is fixed to the viewport instead, next to its control.
globalThis.twTooltip = {
    _wrapperSelector: '[data-tw-tooltip]',
    _openAttribute: 'data-tw-tooltip-open',
    _edgeMargin: 8,
    _gap: 8,
    _registered: false,
    _floating: new Set(),
    _savedStyles: new WeakMap(),

    _parts: function (wrapper) {
        const bubble = Array.from(wrapper.children).find(child => child.getAttribute('role') === 'tooltip') ?? null;
        const arrow = bubble ? Array.from(bubble.children).find(child => child.getAttribute('aria-hidden') === 'true') ?? null : null;
        return { bubble, arrow };
    },

    // A bubble is centered on its control, so one near the edge of the screen would be cut off and make the
    // page scroll sideways. Slides it back inside, and the arrow the other way so it still points at the control.
    _fit: function (wrapper) {
        const { bubble, arrow } = globalThis.twTooltip._parts(wrapper);
        if (!bubble) return;

        const margin = globalThis.twTooltip._edgeMargin;
        const rect = bubble.getBoundingClientRect();
        const viewportWidth = document.documentElement.clientWidth;

        let shift = 0;
        if (rect.right > viewportWidth - margin) {
            shift = viewportWidth - margin - rect.right;
        }
        if (rect.left + shift < margin) {
            shift = margin - rect.left;
        }
        if (shift === 0) return;

        bubble.style.marginLeft = `${shift}px`;
        if (arrow) arrow.style.marginLeft = `${-shift}px`;
    },

    // Whether a computed style value is set to something other than 'none'.
    _isSet: function (value) {
        return !!value && value !== 'none';
    },

    // Whether an element makes itself the containing block of fixed descendants, so a fixed bubble below it is
    // placed relative to it rather than the viewport and is still clipped by whatever clips it.
    _trapsFixed: function (style) {
        const set = globalThis.twTooltip._isSet;
        return set(style.transform) || set(style.translate) || set(style.scale) || set(style.rotate)
            || set(style.perspective) || set(style.filter) || set(style.backdropFilter)
            || /paint|layout|strict|content/.test(style.contain || '')
            || /transform|perspective|filter/.test(style.willChange || '');
    },

    // Whether an ancestor between the wrapper and the page clips its overflow, which would cut the bubble off, in a
    // way a fixed bubble can escape. A transformed wrapper or ancestor met first would hold a fixed bubble inside the
    // same clip, so the bubble is then left where it is.
    _isClipped: function (wrapper) {
        const tooltip = globalThis.twTooltip;
        for (let el = wrapper; el && el !== document.body && el !== document.documentElement; el = el.parentElement) {
            const style = getComputedStyle(el);
            if (tooltip._trapsFixed(style)) return false;
            if (el === wrapper) continue;
            const clips = [style.overflow, style.overflowX, style.overflowY].some(function (value) { return value && value !== 'visible'; });
            if (clips) return true;
        }
        return false;
    },

    _reset: function (wrapper) {
        const tooltip = globalThis.twTooltip;
        tooltip._floating.delete(wrapper);
        const { bubble, arrow } = tooltip._parts(wrapper);
        if (bubble) {
            // Puts back the component's own inline style (such as a chart's anchored left and bottom) that floating replaced.
            if (tooltip._savedStyles.has(bubble)) {
                const saved = tooltip._savedStyles.get(bubble);
                tooltip._savedStyles.delete(bubble);
                if (saved === null) {
                    bubble.removeAttribute('style');
                } else {
                    bubble.setAttribute('style', saved);
                }
            } else {
                bubble.style.marginLeft = '';
            }
        }
        if (arrow) arrow.style.marginLeft = '';
    },

    // Fixes a showing bubble to the viewport on its placement's side of the wrapper, kept on screen.
    _float: function (wrapper) {
        const tooltip = globalThis.twTooltip;
        const { bubble, arrow } = tooltip._parts(wrapper);
        if (!bubble) return false;

        if (!tooltip._savedStyles.has(bubble)) {
            tooltip._savedStyles.set(bubble, bubble.getAttribute('style'));
        }
        bubble.style.position = 'fixed';
        bubble.style.inset = '0 auto auto 0';
        bubble.style.margin = '0';
        bubble.style.translate = 'none';
        bubble.style.transform = 'none';
        if (arrow) arrow.style.marginLeft = '';

        const size = bubble.getBoundingClientRect();
        if (size.width === 0 && size.height === 0) {
            tooltip._reset(wrapper);
            return false;
        }

        const rect = wrapper.getBoundingClientRect();
        const gap = tooltip._gap;
        const rtl = globalThis.twDirection.isRtl(wrapper);
        const placement = (bubble.dataset.twPlacement || 'top').toLowerCase();
        const centreX = rect.left + (rect.width - size.width) / 2;
        const centreY = rect.top + (rect.height - size.height) / 2;
        const before = rect.left - size.width - gap;
        const after = rect.right + gap;

        let left = centreX;
        let top = rect.top - size.height - gap;
        if (placement === 'bottom') {
            top = rect.bottom + gap;
        } else if (placement === 'left') {
            left = rtl ? after : before;
            top = centreY;
        } else if (placement === 'right') {
            left = rtl ? before : after;
            top = centreY;
        }

        const margin = tooltip._edgeMargin;
        const viewportWidth = document.documentElement.clientWidth;
        const fitted = viewportWidth > 0 ? Math.max(margin, Math.min(left, viewportWidth - margin - size.width)) : left;
        // Pinned at 0,0 the bubble sits on its containing block's corner, which is the viewport's unless an ancestor
        // outside the clip is transformed, so this offset keeps it on its control either way.
        bubble.style.left = (fitted - size.left) + 'px';
        bubble.style.top = (top - size.top) + 'px';
        if (arrow && fitted !== left && (placement === 'top' || placement === 'bottom')) {
            arrow.style.marginLeft = (left - fitted) + 'px';
        }
        tooltip._floating.add(wrapper);
        return true;
    },

    // Called when a wrapper may have started showing its bubble. The hover or focus styles may not apply until the
    // next frame, so a bubble that is not showing yet is tried once more then.
    _show: function (wrapper) {
        const tooltip = globalThis.twTooltip;
        if (!tooltip._isClipped(wrapper)) return;
        if (tooltip._float(wrapper)) return;
        const schedule = globalThis.requestAnimationFrame ?? function (fn) { return setTimeout(fn, 0); };
        schedule(function () {
            if (wrapper.isConnected) tooltip._float(wrapper);
        });
    },

    open: function (wrapper) {
        wrapper.setAttribute(globalThis.twTooltip._openAttribute, '');
        if (globalThis.twTooltip._isClipped(wrapper)) {
            globalThis.twTooltip._float(wrapper);
        } else {
            globalThis.twTooltip._fit(wrapper);
        }
    },

    close: function (wrapper) {
        wrapper.removeAttribute(globalThis.twTooltip._openAttribute);
        globalThis.twTooltip._reset(wrapper);
    },

    _wrapperOf: function (target) {
        return target?.closest?.(globalThis.twTooltip._wrapperSelector) ?? null;
    },

    _onEnter: function (e) {
        const tooltip = globalThis.twTooltip;
        const wrapper = tooltip._wrapperOf(e.target);
        if (wrapper && !(e.relatedTarget instanceof Node && wrapper.contains(e.relatedTarget))) {
            tooltip._show(wrapper);
        }
    },

    _onLeave: function (e) {
        const tooltip = globalThis.twTooltip;
        const wrapper = tooltip._wrapperOf(e.target);
        if (!wrapper || !tooltip._floating.has(wrapper)) return;
        if (e.relatedTarget instanceof Node && wrapper.contains(e.relatedTarget)) return;
        if (wrapper.hasAttribute(tooltip._openAttribute)) return;
        tooltip._reset(wrapper);
    },

    // A fixed bubble does not move with its control, so it follows it on any scroll or resize.
    _onViewportChange: function () {
        globalThis.twTooltip._floating.forEach(function (wrapper) {
            if (wrapper.isConnected) {
                globalThis.twTooltip._float(wrapper);
            } else {
                globalThis.twTooltip._floating.delete(wrapper);
            }
        });
    },

    _onPointerDown: function (e) {
        if (e.pointerType === 'mouse') return;

        const tooltip = globalThis.twTooltip;
        const wrapper = e.target?.closest?.(tooltip._wrapperSelector) ?? null;
        const opened = document.querySelector(`[${tooltip._openAttribute}]`);

        if (opened) tooltip.close(opened);
        if (wrapper && wrapper !== opened) tooltip.open(wrapper);
    },

    // A tooltip wrapped around a control that is already focusable (a button, a link) must not add a
    // second Tab stop, and its text has to describe that control, not the wrapper. Returns whether such
    // a control was found, so the component can drop the wrapper's own tabindex.
    describeControl: function (wrapper, tooltipId) {
        if (!wrapper || !tooltipId) return false;
        const { bubble } = globalThis.twTooltip._parts(wrapper);
        const control = globalThis.twDialog.getFocusableElements(wrapper).find(function (el) {
            return el !== wrapper && !bubble?.contains(el);
        });
        if (!control) return false;

        const ids = (control.getAttribute('aria-describedby') ?? '').split(' ').filter(Boolean);
        if (!ids.includes(tooltipId)) {
            ids.push(tooltipId);
            control.setAttribute('aria-describedby', ids.join(' '));
        }
        return true;
    },

    register: function () {
        if (globalThis.twTooltip._registered || typeof document === 'undefined') return;
        const tooltip = globalThis.twTooltip;
        document.addEventListener('pointerdown', tooltip._onPointerDown);
        document.addEventListener('pointerover', tooltip._onEnter);
        document.addEventListener('focusin', tooltip._onEnter);
        document.addEventListener('pointerout', tooltip._onLeave);
        document.addEventListener('focusout', tooltip._onLeave);
        document.addEventListener('scroll', tooltip._onViewportChange, true);
        globalThis.addEventListener?.('resize', tooltip._onViewportChange);
        tooltip._registered = true;
    }
};

globalThis.twTooltip.register();

// Avatar: reports whether a picture has already failed to load. An image that fails before Blazor attaches
// its error handler never raises that event again, so TwAvatar asks once after rendering. decode() is used
// instead of naturalWidth because a vector image without its own dimensions can report a width of zero.
globalThis.twAvatar = {
    isBroken: async function (img) {
        if (!img?.complete) return false;
        if (typeof img.decode !== 'function') return img.naturalWidth === 0;

        try {
            await img.decode();
            return false;
        } catch {
            return true;
        }
    }
};

// Checkbox: the "mixed" state only exists as a DOM property, which markup can't set.
globalThis.twCheckbox = {
    setIndeterminate: function (el, value) {
        if (el) el.indeterminate = !!value;
    }
};

// Focus hand-off for controls that remove themselves (a dismissed alert, a removed file chip). Without
// it focus falls back to the page body and the keyboard user starts again from the top.
globalThis.twFocus = {
    // Moves focus to the nearest focusable element after `el`, or failing that the nearest before it.
    moveToNeighbour: function (el) {
        if (!el) return;
        const all = globalThis.twDialog.getFocusableElements(document.body).filter(function (candidate) {
            return !el.contains(candidate);
        });
        const following = all.find(function (candidate) {
            return (el.compareDocumentPosition(candidate) & Node.DOCUMENT_POSITION_FOLLOWING) !== 0;
        });
        const target = following ?? all.at(-1);
        if (target) target.focus();
    },

    // Focuses the first element matching `selector`, making it programmatically focusable first if it
    // is not (a heading). Used after a client-side navigation, where the new page's heading is both where
    // the keyboard should continue from and what a screen reader should read out. Returns whether an
    // element was found.
    focusBySelector: function (selector) {
        const el = selector ? document.querySelector(selector) : null;
        if (!el || typeof el.focus !== 'function') return false;
        if (!el.hasAttribute('tabindex')) el.setAttribute('tabindex', '-1');
        el.focus();
        return true;
    },

    focusById: function (id) {
        const el = id ? document.getElementById(id) : null;
        if (el && typeof el.focus === 'function') el.focus();
    }
};

// Read-only slider: stops the keys that would change a native range input's value, without touching Tab.
globalThis.twSliderLock = {
    _keys: ['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Home', 'End', 'PageUp', 'PageDown'],

    _handler: function (e) {
        if (globalThis.twSliderLock._keys.includes(e.key)) e.preventDefault();
    },

    set: function (el, locked) {
        if (!el) return;
        if (locked && !el.__twSliderLocked) {
            el.addEventListener('keydown', globalThis.twSliderLock._handler);
            el.__twSliderLocked = true;
        } else if (!locked && el.__twSliderLocked) {
            el.removeEventListener('keydown', globalThis.twSliderLock._handler);
            el.__twSliderLocked = false;
        }
    }
};

// Scroll containers (a wide table, a long code sample) have to be focusable for the keyboard to scroll
// them, but only while they actually overflow. A container whose content fits would otherwise be a Tab
// stop that does nothing. The markup ships focusable and named, so it works without script; this takes
// the Tab stop, role and name away while there is nothing to scroll and puts them back when there is.
globalThis.twScrollRegion = {
    _observers: new WeakMap(),

    _overflows: function (el) {
        return el.scrollWidth > el.clientWidth + 1 || el.scrollHeight > el.clientHeight + 1;
    },

    _sync: function (el) {
        if (globalThis.twScrollRegion._overflows(el)) {
            el.setAttribute('tabindex', '0');
            el.setAttribute('role', 'group');
            if (el.dataset.twScrollLabel) el.setAttribute('aria-label', el.dataset.twScrollLabel);
        } else {
            el.removeAttribute('tabindex');
            el.removeAttribute('role');
            el.removeAttribute('aria-label');
        }
    },

    observe: function (el) {
        if (!el || globalThis.twScrollRegion._observers.has(el)) return;
        el.dataset.twScrollLabel = el.getAttribute('aria-label') ?? '';
        globalThis.twScrollRegion._sync(el);
        if (typeof ResizeObserver === 'undefined') return;
        const observer = new ResizeObserver(function () { globalThis.twScrollRegion._sync(el); });
        observer.observe(el);
        // The content can outgrow the container without the container itself resizing.
        Array.from(el.children).forEach(function (child) { observer.observe(child); });
        globalThis.twScrollRegion._observers.set(el, observer);
    },

    unobserve: function (el) {
        const observer = el ? globalThis.twScrollRegion._observers.get(el) : null;
        if (!observer) return;
        observer.disconnect();
        globalThis.twScrollRegion._observers.delete(el);
    }
};

// Table column resizing: a focusable separator on the border at the end of each resizable column's header. The
// separators live in a layer after the table rather than inside the header cells, so their names do not become part
// of the column headings. They are rebuilt from the <col> elements, so they always follow the columns' order.
globalThis.twTable = {
    _keyStep: 16,
    _largeKeyStep: 64,

    _layer: function (wrapper) {
        return wrapper ? wrapper.querySelector(':scope > [data-tw-resize-layer]') : null;
    },

    // The table's <col> elements with the index of the first column each covers.
    _columns: function (wrapper) {
        const table = wrapper?.querySelector(':scope > table');
        if (!table) return [];
        let index = 0;
        return Array.from(table.querySelectorAll(':scope > colgroup > col')).map(function (col) {
            const entry = { col: col, index: index };
            index += Math.max(1, col.span || 1);
            return entry;
        });
    },

    // The header cell in the first header row that starts at a column index, counting colspans.
    _headerCell: function (wrapper, columnIndex) {
        const row = wrapper.querySelector(':scope > table > thead > tr');
        if (!row) return null;
        let index = 0;
        for (const cell of row.children) {
            if (index === columnIndex) return cell;
            index += Math.max(1, cell.colSpan || 1);
            if (index > columnIndex) return null;
        }
        return null;
    },

    _format: function (format, value) {
        return (format || '{0}').replace('{0}', value);
    },

    // Creates, removes and positions the separators to match the current columns.
    layoutResize: function (wrapper) {
        const layer = globalThis.twTable._layer(wrapper);
        if (!layer) return;

        const resizable = globalThis.twTable._columns(wrapper).filter(function (entry) {
            return entry.col.dataset.twResizable === 'true' && entry.col.id;
        });
        const existing = new Map(Array.from(layer.children).map(function (handle) { return [handle.dataset.twResizeKey, handle]; }));
        const wrapperRect = wrapper.getBoundingClientRect();
        const rtl = globalThis.twDirection.isRtl(wrapper);
        let order = 0;
        if (wrapper.__twTableResize?.resized) globalThis.twTable._fitTable(wrapper);

        resizable.forEach(function (entry) {
            const key = entry.col.id;
            let handle = existing.get(key);
            existing.delete(key);
            if (!handle) {
                handle = document.createElement('div');
                handle.dataset.twResizeKey = key;
                handle.setAttribute('role', 'separator');
                handle.setAttribute('aria-orientation', 'vertical');
                handle.setAttribute('tabindex', '0');
            }
            handle.className = layer.dataset.handleClass || '';
            // Keeps the separators in column order, which is their Tab order. A separator already in place is left
            // alone: moving the one being dragged would drop its pointer capture.
            const place = layer.children[order++] ?? null;
            if (place === null) {
                layer.append(handle);
            } else if (place !== handle) {
                place.before(handle);
            }

            const label = entry.col.dataset.twLabel || String(entry.index + 1);
            handle.setAttribute('aria-label', globalThis.twTable._format(layer.dataset.labelFormat, label));
            handle.setAttribute('aria-valuemin', entry.col.dataset.twMin || '48');
            handle.setAttribute('aria-valuemax', entry.col.dataset.twMax || '2000');

            const cell = globalThis.twTable._headerCell(wrapper, entry.index);
            if (!cell) {
                handle.hidden = true;
                return;
            }

            handle.hidden = false;
            const rect = cell.getBoundingClientRect();
            const edge = rtl ? rect.left : rect.right;
            handle.style.left = (edge - wrapperRect.left + wrapper.scrollLeft) + 'px';
            handle.style.top = (rect.top - wrapperRect.top + wrapper.scrollTop) + 'px';
            handle.style.height = rect.height + 'px';

            const width = Math.round(rect.width);
            handle.setAttribute('aria-valuenow', String(width));
            handle.setAttribute('aria-valuetext', globalThis.twTable._format(layer.dataset.valueFormat, width));
        });

        existing.forEach(function (handle) { handle.remove(); });
    },

    _table: function (wrapper) {
        return wrapper?.querySelector(':scope > table') ?? null;
    },

    // A full width table shares any spare width between its columns, so the other columns would grow or shrink as
    // one is resized and the border would drift away from the pointer. Once resized, the table is exactly as wide
    // as its columns.
    _fitTable: function (wrapper) {
        const table = globalThis.twTable._table(wrapper);
        if (!table) return;
        let total = 0;
        const sized = globalThis.twTable._columns(wrapper).every(function (entry) {
            const width = Number.parseFloat(entry.col.style.width);
            if (!entry.col.style.width.endsWith('px') || Number.isNaN(width)) return false;
            total += width;
            return true;
        });
        const fitted = sized && total > 0;
        table.style.width = fitted ? total + 'px' : '';
        if (wrapper.__twTableResize) wrapper.__twTableResize.resized = fitted;
    },

    // Gives every column its current width in pixels, so resizing one does not reflow the others, and returns them.
    _freezeWidths: function (wrapper) {
        const widths = {};
        const measured = globalThis.twTable._columns(wrapper).map(function (entry) {
            const cell = globalThis.twTable._headerCell(wrapper, entry.index);
            return { entry: entry, width: cell ? Math.round(cell.getBoundingClientRect().width) : null };
        });
        measured.forEach(function (item) {
            if (item.width === null || !item.entry.col.id) return;
            item.entry.col.style.width = item.width + 'px';
            widths[item.entry.col.id] = item.width;
        });
        globalThis.twTable._fitTable(wrapper);
        return widths;
    },

    _resize: function (wrapper, handle, width) {
        const col = globalThis.twTable._columns(wrapper).find(function (entry) { return entry.col.id === handle.dataset.twResizeKey; })?.col;
        if (!col) return null;
        const min = Number(col.dataset.twMin || 48);
        const max = Number(col.dataset.twMax || 2000);
        const clamped = Math.min(max, Math.max(min, Math.round(width)));
        col.style.width = clamped + 'px';
        globalThis.twTable._fitTable(wrapper);
        return clamped;
    },

    _commit: function (wrapper, widths) {
        globalThis.twTable.layoutResize(wrapper);
        const dotnetRef = wrapper.__twTableResize?.dotnetRef;
        if (dotnetRef) {
            void globalThis.twPicker._invokeSafely(dotnetRef, 'CommitColumnWidths', widths);
        }
    },

    attachResize: function (wrapper, dotnetRef) {
        if (!wrapper || wrapper.__twTableResize) return;

        const handleFor = function (e) {
            const handle = e.target?.closest?.('[data-tw-resize-key]') ?? null;
            return handle && wrapper.contains(handle) ? handle : null;
        };

        const onPointerDown = function (e) {
            const handle = handleFor(e);
            if (!handle || e.button !== 0) return;
            e.preventDefault();

            const widths = globalThis.twTable._freezeWidths(wrapper);
            const key = handle.dataset.twResizeKey;
            const startX = e.clientX;
            const startWidth = widths[key] ?? 0;
            const pointerId = e.pointerId;
            // The separator sits on the column's end border, so dragging towards the end widens it either way round.
            const towardsEnd = globalThis.twDirection.isRtl(wrapper) ? -1 : 1;
            try {
                handle.setPointerCapture?.(pointerId);
            } catch {
                // The pointer is already gone; the document listeners below still end the drag.
            }

            // Pointer events can arrive many times a frame, so the column is resized once per frame at the latest position.
            const schedule = globalThis.requestAnimationFrame ?? function (fn) { return setTimeout(fn, 0); };
            const cancel = globalThis.cancelAnimationFrame ?? clearTimeout;
            let latestX = startX;
            let frame = 0;
            const apply = function () {
                frame = 0;
                const width = globalThis.twTable._resize(wrapper, handle, startWidth + (latestX - startX) * towardsEnd);
                if (width !== null) {
                    widths[key] = width;
                    globalThis.twTable.layoutResize(wrapper);
                }
            };

            const root = document.documentElement;
            const previousCursor = root.style.cursor;
            const previousSelect = root.style.userSelect;
            root.style.cursor = 'col-resize';
            root.style.userSelect = 'none';
            handle.dataset.twResizing = '';

            const onMove = function (ev) {
                if (ev.pointerId !== pointerId) return;
                latestX = ev.clientX;
                if (!frame) frame = schedule(apply);
            };
            // Listening on the document, not the separator, still ends the drag if pointer capture is lost.
            const onEnd = function (ev) {
                if (ev.pointerId !== undefined && ev.pointerId !== pointerId) return;
                document.removeEventListener('pointermove', onMove);
                document.removeEventListener('pointerup', onEnd);
                document.removeEventListener('pointercancel', onEnd);
                if (frame) {
                    cancel(frame);
                    frame = 0;
                }
                if (ev.type !== 'pointercancel' && ev.clientX !== undefined) latestX = ev.clientX;
                apply();
                root.style.cursor = previousCursor;
                root.style.userSelect = previousSelect;
                delete handle.dataset.twResizing;
                if (handle.hasPointerCapture?.(pointerId)) handle.releasePointerCapture(pointerId);
                globalThis.twTable._commit(wrapper, widths);
            };

            document.addEventListener('pointermove', onMove);
            document.addEventListener('pointerup', onEnd);
            document.addEventListener('pointercancel', onEnd);
        };

        const onKeyDown = function (e) {
            const handle = handleFor(e);
            if (!handle || (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight')) return;
            e.preventDefault();

            const widths = globalThis.twTable._freezeWidths(wrapper);
            const key = handle.dataset.twResizeKey;
            const step = e.shiftKey ? globalThis.twTable._largeKeyStep : globalThis.twTable._keyStep;
            // Arrow Right widens in a left to right layout and Arrow Left in a right to left one: the key always
            // moves the border the way it points.
            const widens = (e.key === 'ArrowRight') !== globalThis.twDirection.isRtl(wrapper);
            const width = globalThis.twTable._resize(wrapper, handle, (widths[key] ?? 0) + (widens ? step : -step));
            if (width === null) return;
            widths[key] = width;
            globalThis.twTable._commit(wrapper, widths);
        };

        let frame = 0;
        const relayout = function () {
            if (frame) return;
            const schedule = globalThis.requestAnimationFrame ?? function (fn) { return setTimeout(fn, 0); };
            frame = schedule(function () {
                frame = 0;
                globalThis.twTable.layoutResize(wrapper);
            });
        };

        let observer = null;
        if (typeof ResizeObserver !== 'undefined') {
            observer = new ResizeObserver(relayout);
            observer.observe(wrapper);
            const table = wrapper.querySelector(':scope > table');
            if (table) observer.observe(table);
        }

        wrapper.addEventListener('pointerdown', onPointerDown);
        wrapper.addEventListener('keydown', onKeyDown);
        wrapper.__twTableResize = { dotnetRef: dotnetRef, onPointerDown: onPointerDown, onKeyDown: onKeyDown, observer: observer };
        globalThis.twTable.layoutResize(wrapper);
    },

    detachResize: function (wrapper) {
        const state = wrapper?.__twTableResize;
        if (!state) return;
        wrapper.removeEventListener('pointerdown', state.onPointerDown);
        wrapper.removeEventListener('keydown', state.onKeyDown);
        state.observer?.disconnect();
        delete wrapper.__twTableResize;
        const layer = globalThis.twTable._layer(wrapper);
        if (layer) layer.replaceChildren();
    }
};

// Menu (TwMenu, TwContextMenu): moves focus between a menu's items and opens and closes its submenus, following the
// ARIA menu pattern. TwMenu positions the open menu against its button; TwContextMenu (twContextMenu below) places it
// at the pointer. Escape and clicks outside are handled by twPicker.registerOutsideClick (TwMenu) or twContextMenu, and
// the shared Escape stack; choosing an item is a click on its <button>, handled in .NET.
//
// A submenu (TwSubmenu) is rendered inside the menu that holds it: a wrapper with the item that opens it and, after
// that item, its own role="menu" panel, hidden until it opens. Opening and closing a submenu happens here alone, so
// hovering an item never waits on a round trip to the server.
globalThis.twMenu = {
    _itemSelector: '[role="menuitem"], [role="menuitemcheckbox"], [role="menuitemradio"]',

    // How long (ms) the pointer rests on an item before its submenu opens, or a sibling's submenu closes. Long enough
    // that crossing another item on the way into an open submenu does not close it.
    _hoverDelay: 120,

    // The menu (or submenu) an element belongs to.
    _owner: function (el) {
        return el instanceof Element ? el.closest('[role="menu"]') : null;
    },

    // The items of one menu that can take focus: not disabled, not hidden, and not inside one of its submenus.
    _items: function (menu) {
        return Array.from(menu.querySelectorAll(globalThis.twMenu._itemSelector)).filter(function (item) {
            return item.getAttribute('aria-disabled') !== 'true' && !item.hidden && globalThis.twMenu._owner(item) === menu;
        });
    },

    _text: function (item) {
        return (item.textContent || '').trim().toLowerCase();
    },

    // Moves focus to the next item whose text starts with the typed character, after the focused one and wrapping.
    _typeahead: function (items, current, character) {
        const start = items.indexOf(current);
        for (let offset = 1; offset <= items.length; offset++) {
            const item = items[(start + offset) % items.length];
            if (globalThis.twMenu._text(item).startsWith(character)) return item;
        }
        return null;
    },

    _isSubmenuTrigger: function (item) {
        return item instanceof Element && item.getAttribute('aria-haspopup') === 'menu' && item.closest('[data-tw-submenu]') !== null;
    },

    // The submenu panel an item opens, which follows the item inside their shared wrapper.
    _submenuOf: function (trigger) {
        return trigger.parentElement?.querySelector(':scope > [role="menu"]') ?? null;
    },

    // The item that opened a submenu panel.
    _triggerOf: function (panel) {
        return panel.parentElement?.querySelector(':scope > [aria-haspopup="menu"]') ?? null;
    },

    _focusFirst: function (menu) {
        const first = globalThis.twMenu._items(menu)[0];
        (first ?? menu).focus();
    },

    openSubmenu: function (trigger, focusFirst) {
        if (!globalThis.twMenu._isSubmenuTrigger(trigger) || trigger.getAttribute('aria-disabled') === 'true') return;
        const panel = globalThis.twMenu._submenuOf(trigger);
        if (!panel) return;

        const owner = globalThis.twMenu._owner(trigger);
        if (owner) globalThis.twMenu.closeSubmenus(owner, trigger);

        if (trigger.getAttribute('aria-expanded') !== 'true') {
            // Shown but invisible first: a hidden panel has no size to measure.
            panel.style.visibility = 'hidden';
            panel.hidden = false;
            trigger.setAttribute('aria-expanded', 'true');
            globalThis.twPopover.position(trigger, panel, 'end', 'start', 0);
            panel.style.visibility = '';
        }

        if (focusFirst) globalThis.twMenu._focusFirst(panel);
    },

    // Closes a submenu and any submenus open inside it. Focus goes back to its item when asked, or when it was inside
    // the submenu, so it is never lost.
    closeSubmenu: function (trigger, refocus) {
        if (!trigger) return;
        const panel = globalThis.twMenu._submenuOf(trigger);
        trigger.setAttribute('aria-expanded', 'false');
        if (!panel) return;
        globalThis.twMenu.closeSubmenus(panel, null);
        const hadFocus = panel.contains(document.activeElement);
        panel.hidden = true;
        if (refocus || hadFocus) trigger.focus();
    },

    // Closes the open submenus of one menu, except the one opened by keep.
    closeSubmenus: function (menu, keep) {
        menu.querySelectorAll('[aria-haspopup="menu"][aria-expanded="true"]').forEach(function (trigger) {
            if (trigger !== keep && globalThis.twMenu._isSubmenuTrigger(trigger) && globalThis.twMenu._owner(trigger) === menu) {
                globalThis.twMenu.closeSubmenu(trigger, false);
            }
        });
    },

    focus: function (el) {
        if (!el) return;
        const target = el.matches?.('button, [tabindex]') ? el : el.querySelector('button, [tabindex]');
        target?.focus();
    },

    // Moves focus into a menu that has just opened: its first or last item, or the menu itself ("menu"), from where
    // the arrow keys reach the items.
    focusInitial: function (menu, focusWhich) {
        if (!menu) return;
        if (focusWhich === 'menu') {
            menu.focus();
            return;
        }
        const items = globalThis.twMenu._items(menu);
        const first = focusWhich === 'last' ? items.at(-1) : items[0];
        (first ?? menu).focus();
    },

    // The arrows that move into and out of a submenu, in the layout direction.
    _arrows: function (owner) {
        const rtl = globalThis.twDirection.isRtl(owner);
        return { inward: rtl ? 'ArrowLeft' : 'ArrowRight', outward: rtl ? 'ArrowRight' : 'ArrowLeft' };
    },

    // Whether a key is a printable, unmodified character to typeahead on.
    _isTypeaheadKey: function (e) {
        return e.key.length === 1 && !e.ctrlKey && !e.metaKey && !e.altKey && e.key.trim() !== '';
    },

    // The item an arrow key or a typed character moves focus to, or null when the key leaves focus alone.
    _nextTarget: function (items, current, e) {
        switch (e.key) {
            case 'ArrowDown': return items[(current + 1) % items.length];
            case 'ArrowUp': return items[(current - 1 + items.length) % items.length];
            case 'Home': return items[0];
            case 'End': return items.at(-1);
        }
        if (!globalThis.twMenu._isTypeaheadKey(e)) return null;
        return globalThis.twMenu._typeahead(items, items[current] ?? null, e.key.toLowerCase());
    },

    _onKeyDown: function (menu, dotnetRef, tabMethod, e) {
        const twMenu = globalThis.twMenu;
        const owner = twMenu._owner(e.target) ?? menu;
        const nested = owner !== menu;
        const arrows = twMenu._arrows(owner);
        const items = twMenu._items(owner);
        const current = items.indexOf(document.activeElement);

        // Escape and the outward arrow close only the submenu focus is in. Escape is marked as handled, so the shared
        // Escape stack leaves the menu around it open.
        if (e.key === 'Escape' || e.key === arrows.outward) {
            if (!nested) return;
            e.preventDefault();
            twMenu.closeSubmenu(twMenu._triggerOf(owner), true);
            return;
        }

        if (e.key === arrows.inward) {
            const item = items[current];
            if (!twMenu._isSubmenuTrigger(item)) return;
            e.preventDefault();
            twMenu.openSubmenu(item, true);
            return;
        }

        if (items.length === 0) return;

        // Tab leaves the menu: close it and let the browser carry focus on. A menu item is a <button>, so Space clicks
        // it; this only stops the page scrolling.
        if (e.key === 'Tab') {
            if (dotnetRef) void globalThis.twPicker._invokeSafely(dotnetRef, tabMethod);
            return;
        }

        if (e.key === ' ') return;

        const target = twMenu._nextTarget(items, current, e);
        if (!target) return;

        e.preventDefault();
        target.focus();
        // A submenu opened by hovering closes once focus moves on from its item.
        twMenu.closeSubmenus(owner, target);
    },

    // A click on a submenu's item opens it. From the keyboard (Enter or Space, which report no clicks in detail) focus
    // moves into the submenu; from a pointer it stays on the item.
    _onClick: function (menu, e) {
        const trigger = e.target instanceof Element ? e.target.closest('[aria-haspopup="menu"]') : null;
        if (!trigger || trigger === menu || !menu.contains(trigger)) return;
        globalThis.twMenu.openSubmenu(trigger, e.detail === 0);
    },

    // Resting the pointer on an item opens its submenu and closes the other submenus of the same menu. Moving into an
    // open submenu cancels a pending close, so crossing another item on the way there does not shut it.
    _onPointerOver: function (menu, state, e) {
        if (e.pointerType === 'touch') return;
        const twMenu = globalThis.twMenu;
        const owner = twMenu._owner(e.target);
        if (!owner || !menu.contains(owner)) return;
        const item = e.target.closest(twMenu._itemSelector);
        const trigger = item && twMenu._owner(item) === owner && twMenu._isSubmenuTrigger(item) ? item : null;

        clearTimeout(state.hoverTimer);
        state.hoverTimer = setTimeout(function () {
            if (!owner.isConnected) return;
            twMenu.closeSubmenus(owner, trigger);
            if (trigger) twMenu.openSubmenu(trigger, false);
        }, twMenu._hoverDelay);
    },

    // Adds the keyboard, click and hover handling to an open menu. tabMethod is the .NET method Tab calls to close it
    // without moving focus back.
    attach: function (menu, dotnetRef, tabMethod) {
        if (!menu || menu.__twMenu) return;
        const state = { hoverTimer: 0 };
        state.onKeyDown = function (e) { globalThis.twMenu._onKeyDown(menu, dotnetRef, tabMethod || 'CloseFromTab', e); };
        state.onClick = function (e) { globalThis.twMenu._onClick(menu, e); };
        state.onPointerOver = function (e) { globalThis.twMenu._onPointerOver(menu, state, e); };
        menu.addEventListener('keydown', state.onKeyDown);
        menu.addEventListener('click', state.onClick);
        menu.addEventListener('pointerover', state.onPointerOver);
        menu.__twMenu = state;
    },

    detach: function (menu) {
        const state = menu?.__twMenu;
        if (!state) return;
        clearTimeout(state.hoverTimer);
        menu.removeEventListener('keydown', state.onKeyDown);
        menu.removeEventListener('click', state.onClick);
        menu.removeEventListener('pointerover', state.onPointerOver);
        delete menu.__twMenu;
    },

    open: function (menu, anchor, dotnetRef, focusWhich) {
        if (!menu) return;

        // Fixed positioning keeps the menu clear of a scrolling container such as a table. On desktop a page scroll
        // closes it; on touch devices it follows its button instead.
        if (anchor) {
            globalThis.twPicker.registerScrollReposition(anchor, menu, false, dotnetRef);
        }

        globalThis.twMenu.attach(menu, dotnetRef, 'CloseFromTab');
        globalThis.twMenu.focusInitial(menu, focusWhich);
    },

    close: function (menu) {
        if (!menu) return;
        globalThis.twPicker.unregisterScrollReposition(menu);
        globalThis.twMenu.detach(menu);
    }
};

// Context menu (TwContextMenu): an area that opens a menu at the pointer on a right-click, or against the focused
// element on Shift+F10 or the Menu key. The menu is placed with fixed positioning and kept inside the viewport: it
// opens towards the end of the line and down, and flips to the other side of the point where there is no room. A press
// outside the menu, a scroll or a resize close it without moving focus; Escape closes it and returns focus to where it
// was before the menu opened.
globalThis.twContextMenu = {
    _isOpenKey: function (e) {
        return e.key === 'ContextMenu' || (e.key === 'F10' && e.shiftKey && !e.ctrlKey && !e.altKey && !e.metaKey);
    },

    _enabled: function (area) {
        return area.dataset.twContextMenu !== 'disabled';
    },

    // Where a menu opened from the keyboard goes: under the focused element's starting edge, or under the area's.
    _keyboardPoint: function (area) {
        const active = document.activeElement;
        const from = active instanceof Element && area.contains(active) ? active : area;
        const rect = from.getBoundingClientRect();
        return { x: globalThis.twDirection.isRtl(area) ? rect.right : rect.left, y: rect.bottom };
    },

    // Places the panel's corner at the point, flipping it to the other side of the point on an axis where it would
    // overflow and fits the other way, then keeps it inside the viewport. A panel taller than the viewport is capped so
    // it scrolls.
    place: function (area, panel, x, y) {
        if (!panel) return;
        const gap = globalThis.twPicker._panelEdgeGapPx;
        const clamp = globalThis.twPopover._clamp;
        const viewport = globalThis.twPopover._viewport();

        panel.style.position = 'fixed';
        panel.style.maxHeight = '';
        const block = globalThis.twPicker._fixedContainingBlock(panel);
        panel.style.left = '0px';
        panel.style.top = '0px';
        panel.style.right = 'auto';
        panel.style.bottom = 'auto';

        const room = Math.max(viewport.height - 2 * gap, 0);
        let size = panel.getBoundingClientRect();
        if (room > 0 && size.height > room) {
            panel.style.maxHeight = room + 'px';
            size = panel.getBoundingClientRect();
        }

        // The other side of the point is used only where the panel fits there; otherwise it is clamped in place.
        const rtl = globalThis.twDirection.isRtl(area);
        const fitsAfter = x + size.width <= viewport.width - gap;
        const fitsBefore = x - size.width >= gap;
        let left = rtl ? x - size.width : x;
        if (rtl && !fitsBefore && fitsAfter) left = x;
        if (!rtl && !fitsAfter && fitsBefore) left = x - size.width;
        let top = y;
        if (y + size.height > viewport.height - gap && y - size.height >= gap) top = y - size.height;

        left = clamp(left, gap, viewport.width - size.width - gap);
        top = clamp(top, gap, viewport.height - size.height - gap);

        panel.style.left = (left - block.left) + 'px';
        panel.style.top = (top - block.top) + 'px';
        panel.style.visibility = '';
    },

    // Called once the area is on the page. Its listeners stay for as long as it is, so a right-click can open the menu.
    attach: function (area, dotnetRef) {
        if (!area || area.__twContextMenu) return;

        const state = { dotnetRef: dotnetRef, menu: null, returnFocus: null, closing: false, keyboardAt: -Infinity };

        state.onContextMenu = function (e) {
            if (!globalThis.twContextMenu._enabled(area)) return;
            // A nested area handles its own right-click, so an outer one does not open as well.
            e.preventDefault();
            e.stopPropagation();
            // The Menu key also raises contextmenu, on key up, after keydown below has already opened the menu.
            if (performance.now() - state.keyboardAt < 1000) return;
            void globalThis.twPicker._invokeSafely(dotnetRef, 'OpenAt', e.clientX, e.clientY, false);
        };

        state.onKeyDown = function (e) {
            if (!globalThis.twContextMenu._isOpenKey(e) || !globalThis.twContextMenu._enabled(area)) return;
            e.preventDefault();
            e.stopPropagation();
            state.keyboardAt = performance.now();
            const point = globalThis.twContextMenu._keyboardPoint(area);
            void globalThis.twPicker._invokeSafely(dotnetRef, 'OpenAt', point.x, point.y, true);
        };

        area.addEventListener('contextmenu', state.onContextMenu);
        area.addEventListener('keydown', state.onKeyDown);
        area.__twContextMenu = state;
    },

    // Shows the menu at the point, or moves it there if it is already open.
    open: function (area, menu, dotnetRef, x, y, focusWhich) {
        const state = area?.__twContextMenu;
        if (!state || !menu) return;

        if (state.menu !== menu) {
            globalThis.twContextMenu._release(area, state);
            state.menu = menu;
            state.closing = false;

            const active = document.activeElement;
            state.returnFocus = active instanceof HTMLElement && active !== document.body && !menu.contains(active) ? active : null;

            const close = function (method) {
                if (state.closing || !menu.isConnected) return;
                state.closing = true;
                void globalThis.twPicker._invokeSafely(dotnetRef, method);
            };

            // A press outside the menu closes it. A right-click inside the area is left to its contextmenu event,
            // which moves the menu to the new point instead.
            state.onPointerDown = function (e) {
                const target = e.target;
                if (target instanceof Node && menu.contains(target)) return;
                if (e.button === 2 && target instanceof Node && area.contains(target)) return;
                close('Dismiss');
            };

            // The page moving away from the menu closes it. A scroll inside the menu is someone using it.
            state.onScroll = function (e) {
                if (e?.target instanceof Node && menu.contains(e.target)) return;
                close('Dismiss');
            };

            // The browser's own context menu never opens over this one.
            state.onMenuContextMenu = function (e) { e.preventDefault(); };

            document.addEventListener('pointerdown', state.onPointerDown, true);
            document.addEventListener('scroll', state.onScroll, true);
            window.addEventListener('resize', state.onScroll);
            menu.addEventListener('contextmenu', state.onMenuContextMenu);

            globalThis.twDialog._pushEscape({
                surface: menu,
                dotnetRef: dotnetRef,
                method: 'Close',
                isOpen: function () { return menu.isConnected; }
            });
            globalThis.twMenu.attach(menu, dotnetRef, 'Dismiss');
        } else {
            globalThis.twMenu.closeSubmenus(menu, null);
        }

        globalThis.twContextMenu.place(area, menu, x, y);
        globalThis.twMenu.focusInitial(menu, focusWhich);
    },

    _release: function (area, state) {
        const menu = state.menu;
        if (!menu) return;
        document.removeEventListener('pointerdown', state.onPointerDown, true);
        document.removeEventListener('scroll', state.onScroll, true);
        window.removeEventListener('resize', state.onScroll);
        menu.removeEventListener('contextmenu', state.onMenuContextMenu);
        globalThis.twDialog.unregisterEscape(menu);
        globalThis.twMenu.detach(menu);
        state.menu = null;
    },

    // Removes the open menu's listeners and, when asked, puts focus back where it was before the menu opened: the
    // element that had it, or else the area when it can take focus.
    close: function (area, menu, returnFocus) {
        const state = area?.__twContextMenu;
        if (!state) return;
        if (!menu || state.menu === menu) globalThis.twContextMenu._release(area, state);
        const previous = state.returnFocus;
        state.returnFocus = null;
        if (!returnFocus) return;
        if (previous?.isConnected) {
            previous.focus();
        } else if (area.hasAttribute('tabindex')) {
            area.focus();
        }
    },

    detach: function (area) {
        const state = area?.__twContextMenu;
        if (!state) return;
        globalThis.twContextMenu._release(area, state);
        area.removeEventListener('contextmenu', state.onContextMenu);
        area.removeEventListener('keydown', state.onKeyDown);
        delete area.__twContextMenu;
    }
};

// Popover: a floating panel anchored to its trigger. The panel is fixed, so a scrolling or clipping container
// cannot cut it off. It opens on the requested side, flips to the opposite side when that has more room, and is
// kept inside the viewport along the other axis.
globalThis.twPopover = {
    _clamp: function (value, min, max) {
        return max < min ? min : Math.min(Math.max(value, min), max);
    },

    _viewport: function () {
        const height = (typeof window !== 'undefined' && window.visualViewport)
            ? window.visualViewport.height
            : document.documentElement.clientHeight;
        return { width: document.documentElement.clientWidth, height: height };
    },

    // Places the panel against the anchor and returns the side it ended up on. Start and end follow the layout
    // direction, so a right to left page opens "start" on the right.
    position: function (anchor, panel, placement, align, offset) {
        if (!anchor || !panel) return null;

        const gap = globalThis.twPicker._panelEdgeGapPx;
        const space = Number(offset) || 0;
        const viewport = globalThis.twPopover._viewport();
        const rtl = globalThis.twDirection.isRtl(anchor);

        panel.style.position = 'fixed';
        panel.style.maxHeight = '';
        panel.style.maxWidth = Math.max(viewport.width - 2 * gap, 0) + 'px';
        const block = globalThis.twPicker._fixedContainingBlock(panel);
        panel.style.left = '0px';
        panel.style.top = '0px';
        panel.style.right = 'auto';
        panel.style.bottom = 'auto';

        const a = anchor.getBoundingClientRect();
        const size = panel.getBoundingClientRect();
        const room = {
            top: a.top - space,
            bottom: viewport.height - a.bottom - space,
            left: a.left - space,
            right: viewport.width - a.right - space
        };
        const side = globalThis.twPopover._fitSide(
            globalThis.twPopover._physicalSide(placement, rtl), room, size.width, size.height);

        const context = { anchor: a, size: size, room: room, align: align, gap: gap, space: space, viewport: viewport, rtl: rtl };
        const point = side === 'top' || side === 'bottom'
            ? globalThis.twPopover._placeAboveOrBelow(panel, side, context)
            : globalThis.twPopover._placeBeside(side, context);

        panel.style.left = (point.x - block.left) + 'px';
        panel.style.top = (point.y - block.top) + 'px';
        panel.dataset.twSide = side;
        return side;
    },

    // Turns start and end into the physical side for the layout direction.
    _physicalSide: function (placement, rtl) {
        const side = placement || 'bottom';
        if (side === 'start') return rtl ? 'right' : 'left';
        if (side === 'end') return rtl ? 'left' : 'right';
        return side;
    },

    // Flips to the opposite side when the panel does not fit and the other side has more room.
    _fitSide: function (side, room, width, height) {
        const opposite = { top: 'bottom', bottom: 'top', left: 'right', right: 'left' };
        const needed = side === 'top' || side === 'bottom' ? height : width;
        return room[side] < needed && room[opposite[side]] > room[side] ? opposite[side] : side;
    },

    // Picks the start, centre or end position along the edge the panel opens against.
    _aligned: function (align, start, center, end) {
        if (align === 'center') return center;
        if (align === 'end') return end;
        return start;
    },

    // Above or below the anchor, lined up along it. A panel taller than the room left is capped so it scrolls
    // instead of spilling off the screen.
    _placeAboveOrBelow: function (panel, side, c) {
        const a = c.anchor;
        const width = c.size.width;
        const start = c.rtl ? a.right - width : a.left;
        const end = c.rtl ? a.left : a.right - width;
        const x = globalThis.twPopover._clamp(
            globalThis.twPopover._aligned(c.align, start, a.left + (a.width - width) / 2, end),
            c.gap, c.viewport.width - width - c.gap);

        const available = c.room[side] - c.gap;
        let shown = c.size.height;
        if (available > 0 && shown > available) {
            panel.style.maxHeight = available + 'px';
            shown = available;
        }
        const y = side === 'bottom' ? a.bottom + c.space : a.top - c.space - shown;
        return { x: x, y: y };
    },

    // Beside the anchor, lined up along its height and kept on screen.
    _placeBeside: function (side, c) {
        const a = c.anchor;
        const height = c.size.height;
        const x = side === 'right' ? a.right + c.space : a.left - c.space - c.size.width;
        const y = globalThis.twPopover._clamp(
            globalThis.twPopover._aligned(c.align, a.top, a.top + (a.height - height) / 2, a.bottom - height),
            c.gap, c.viewport.height - height - c.gap);
        return { x: x, y: y };
    },

    open: function (root, anchor, panel, dotnetRef, options) {
        if (!root || !anchor || !panel) return;
        const settings = options || {};
        const place = function () {
            globalThis.twPopover.position(anchor, panel, settings.placement, settings.align, settings.offset);
        };
        // The panel is rendered fixed and hidden, so the page never paints it in the wrong place while the render
        // and this call are a round trip apart. Show it once it is in position.
        place();
        panel.style.visibility = '';

        // The panel follows its trigger as the page scrolls or resizes. A scroll inside the panel is left alone.
        const reposition = function (e) {
            if (e && e.target instanceof Node && panel.contains(e.target)) return;
            if (panel.isConnected) place();
        };
        document.addEventListener('scroll', reposition, true);
        window.addEventListener('resize', reposition);
        panel.__twPopoverReposition = reposition;

        if (settings.closeOnOutsideClick !== false) {
            globalThis.twPicker.registerOutsideClick(root, dotnetRef, null);
        }

        // Escape returns focus to the trigger, so it has its own entry rather than the outside click's.
        globalThis.twDialog._pushEscape({
            surface: root,
            dotnetRef: dotnetRef,
            method: 'CloseFromEscape',
            isOpen: function () { return panel.isConnected; }
        });

        // Tabbing out of the popover closes it. A click on nothing focusable leaves relatedTarget empty, and is
        // handled as an outside click instead.
        const onFocusOut = function (e) {
            const next = e.relatedTarget;
            if (next instanceof Node && !root.contains(next) && panel.isConnected) {
                void globalThis.twPicker._invokeSafely(dotnetRef, 'CloseFromFocusOut');
            }
        };
        root.addEventListener('focusout', onFocusOut);
        root.__twPopoverFocusOut = onFocusOut;

        if (settings.autoFocus !== false) {
            globalThis.twDialog.focusPanel(panel);
        }
    },

    close: function (root, panel) {
        if (panel?.__twPopoverReposition) {
            document.removeEventListener('scroll', panel.__twPopoverReposition, true);
            window.removeEventListener('resize', panel.__twPopoverReposition);
            delete panel.__twPopoverReposition;
        }
        if (!root) return;
        globalThis.twPicker.unregisterOutsideClick(root, null);
        globalThis.twDialog.unregisterEscape(root);
        if (root.__twPopoverFocusOut) {
            root.removeEventListener('focusout', root.__twPopoverFocusOut);
            delete root.__twPopoverFocusOut;
        }
    }
};

// On this page: marks the link to the section currently being read with aria-current="location".
globalThis.twOnThisPage = {
    _stops: new Map(),

    observe: function (key, nav, ids, offset) {
        globalThis.twOnThisPage.dispose(key);
        if (!nav || !ids || ids.length === 0) return;

        const update = function (event) {
            const scroller = event?.target instanceof Element ? event.target : null;
            const atBottom = scroller !== null &&
                scroller.scrollTop > 0 &&
                scroller.scrollTop + scroller.clientHeight >= scroller.scrollHeight - 2;

            let active = ids[0];

            ids.forEach(function (id) {
                const section = document.getElementById(id);
                if (section && section.getBoundingClientRect().top <= offset) {
                    active = id;
                }
            });

            // The last section can be too short to ever reach the offset line.
            if (atBottom) {
                active = ids[ids.length - 1];
            }

            nav.querySelectorAll('[data-tw-section-id]').forEach(function (link) {
                if (link.dataset.twSectionId === active) {
                    link.setAttribute('aria-current', 'location');
                } else {
                    link.removeAttribute('aria-current');
                }
            });
        };

        // Scroll events don't bubble, and the content may scroll inside its own container rather than the
        // window, so listen in the capture phase on the document.
        document.addEventListener('scroll', update, { capture: true, passive: true });
        update();

        globalThis.twOnThisPage._stops.set(key, function () {
            document.removeEventListener('scroll', update, { capture: true });
        });
    },

    dispose: function (key) {
        const stop = globalThis.twOnThisPage._stops.get(key);
        if (!stop) return;
        stop();
        globalThis.twOnThisPage._stops.delete(key);
    }
};

globalThis.twDataTable = {
    loadState: function (key) {
        try {
            return globalThis.localStorage.getItem(key);
        } catch {
            // Storage is blocked (private browsing, a sandboxed frame); the table starts from its parameters.
            return null;
        }
    },

    saveState: function (key, json) {
        try {
            globalThis.localStorage.setItem(key, json);
        } catch {
            // Storage is blocked or full; the table still works, it just will not be restored next time.
        }
    },

    focus: function (id) {
        const el = document.getElementById(id);
        if (el) {
            el.focus();
        }
    },

    // Column filter: a dialog positioned under its filter button. A press that starts and ends outside both closes it,
    // Escape closes it through the shared Escape stack, and Tab stays inside it while it is open.
    openFilter: function (panel, anchorId, dotnetRef) {
        if (!panel || panel.__twDataTableFilter) return;

        const anchor = document.getElementById(anchorId);
        if (anchor) {
            globalThis.twPicker.registerScrollReposition(anchor, panel, false, dotnetRef);
        }

        const inside = function (target) {
            return target instanceof Node && (panel.contains(target) || (anchor?.contains(target) ?? false));
        };
        let downTarget = null;
        const onPointerDown = function (e) { downTarget = e.target; };
        const onPointerUp = function (e) {
            const target = downTarget;
            downTarget = null;
            if (target && !inside(target) && !inside(e.target)) {
                void globalThis.twPicker._invokeSafely(dotnetRef, 'Close');
            }
        };

        document.addEventListener('pointerdown', onPointerDown);
        document.addEventListener('pointerup', onPointerUp);
        panel.__twDataTableFilter = { onPointerDown: onPointerDown, onPointerUp: onPointerUp };
        globalThis.twDialog._pushEscape({ surface: panel, dotnetRef: dotnetRef, method: 'Close' });
        globalThis.twDialog.trapFocus(panel);
        globalThis.twDialog.focusPanel(panel);
    },

    closeFilter: function (panel) {
        const state = panel?.__twDataTableFilter;
        if (!state) return;
        document.removeEventListener('pointerdown', state.onPointerDown);
        document.removeEventListener('pointerup', state.onPointerUp);
        delete panel.__twDataTableFilter;
        globalThis.twPicker.unregisterScrollReposition(panel);
        globalThis.twDialog.unregisterEscape(panel);
        globalThis.twDialog.releaseFocusTrap(panel);
    },

    // Kept for callers of the data table's own name; every export now saves through twDownload.
    download: function (fileName, contentType, streamReference) {
        return globalThis.twDownload.save(fileName, contentType, streamReference);
    }
};

// Download: saves a file a component exported (a data table's CSV or Excel file, a text editor's document). The bytes
// arrive as a .NET stream reference, become a Blob, and are saved through a temporary link.
globalThis.twDownload = {
    save: async function (fileName, contentType, streamReference) {
        const buffer = await streamReference.arrayBuffer();
        const url = URL.createObjectURL(new Blob([buffer], { type: contentType }));
        const link = document.createElement('a');
        link.href = url;
        link.download = fileName;
        link.style.display = 'none';
        document.body.appendChild(link);
        link.click();
        link.remove();
        // Revoking straight away can cancel the download in some browsers, so wait a turn.
        setTimeout(function () { URL.revokeObjectURL(url); }, 0);
    }
};

// Form: after a failed submit, focus goes to the first field marked invalid, so keyboard and screen reader users
// land on the problem instead of staying on the submit button.
globalThis.twForm = {
    focusFirstInvalid: function (formId) {
        const form = formId ? document.getElementById(formId) : null;
        if (!form) return false;
        const field = Array.from(form.querySelectorAll('[aria-invalid="true"]')).find(function (el) {
            return !el.disabled && typeof el.focus === 'function';
        });
        if (!field) return false;
        globalThis.twForm.focusField(field);
        return true;
    },

    // Focuses a field the error summary links to. A group of options (a radio group's fieldset) cannot take focus
    // itself, so its checked option, or else its first control, is focused instead.
    focusField: function (target) {
        const el = typeof target === 'string' ? document.getElementById(target) : target;
        if (!el) return false;
        const focusable = el.matches('input, select, textarea, button, [tabindex]:not([tabindex="-1"])')
            ? el
            : el.querySelector('input:checked:not([disabled])') ?? globalThis.twDialog.getFocusableElements(el)[0];
        if (!focusable) return false;
        focusable.focus();
        if (typeof focusable.scrollIntoView === 'function') focusable.scrollIntoView({ block: 'center' });
        return true;
    }
};

// Gantt chart (TwGanttChart): moving and resizing bars, dragging their progress and drawing dependencies. The chart
// draws an overlay with one [data-gantt-bar] outline per bar that can be dragged, positioned in percentages of the
// plot, with the gestures it allows in data-flags. The outlines take no pointer events, so hovering a row still
// shows its tooltip; this script hit-tests them from the plot's own pointer events instead.
//
// Nothing here changes a bar. A dashed outline previews the gesture, and at the end .NET is told what was dragged
// where; it raises the chart's event, and the bar moves once the app passes the changed task back in.
globalThis.twGanttChart = {
    _edge: 6,
    _threshold: 4,
    _linkReach: 18,
    _cursors: { move: 'grab', 'resize-start': 'ew-resize', 'resize-end': 'ew-resize', progress: 'col-resize', 'link-start': 'crosshair', 'link-end': 'crosshair' },

    _overlay: function (plot) {
        return plot?.querySelector(':scope > [data-gantt-overlay]') ?? null;
    },

    _bars: function (plot) {
        const overlay = globalThis.twGanttChart._overlay(plot);
        return overlay ? Array.from(overlay.querySelectorAll(':scope > [data-gantt-bar]')) : [];
    },

    // Finds the bar under a point and what grabbing it there does. Bars are thin, so each is grabbed a few pixels
    // above and below its outline too.
    hit: function (plot, x, y) {
        const self = globalThis.twGanttChart;
        for (const bar of self._bars(plot)) {
            const flags = new Set((bar.dataset.flags || '').split(' '));
            const r = bar.getBoundingClientRect();
            const reach = flags.has('link') ? self._linkReach : 0;
            const inReach = y >= r.top - self._edge && y <= r.bottom + self._edge && x >= r.left - reach && x <= r.right + reach;
            const zone = inReach ? self._zone(flags, bar, r, x, y) : null;
            if (zone) return { bar: bar, zone: zone, rect: r };
        }
        return null;
    },

    // What grabbing a bar at a point does, given the gestures the bar allows: its link dots sit outside it, its
    // resize handles on its edges and its progress grip on its lower half.
    _zone: function (flags, bar, r, x, y) {
        const edge = globalThis.twGanttChart._edge;
        if (flags.has('link') && x < r.left - 2) return 'link-start';
        if (flags.has('link') && x > r.right + 2) return 'link-end';
        if (flags.has('resize') && x - r.left <= edge) return 'resize-start';
        if (flags.has('resize') && r.right - x <= edge) return 'resize-end';
        const grip = r.left + r.width * Number(bar.dataset.progress || 0);
        if (flags.has('progress') && y >= r.top + r.height / 2 && Math.abs(x - grip) <= edge) return 'progress';
        return flags.has('move') ? 'move' : null;
    },

    // Any bar under a point, whatever it allows: a dependency can be drawn to a bar that cannot itself be dragged.
    _anyBarAt: function (plot, x, y) {
        for (const bar of globalThis.twGanttChart._bars(plot)) {
            const r = bar.getBoundingClientRect();
            if (x >= r.left && x <= r.right && y >= r.top - 6 && y <= r.bottom + 6) return { bar: bar, zone: 'move', rect: r };
        }
        return null;
    },

    _setActive: function (plot, bar) {
        const state = plot.__twGantt;
        if (state.active === bar) return;
        if (state.active) delete state.active.dataset.ganttActive;
        state.active = bar;
        if (bar) bar.dataset.ganttActive = '';
    },

    _ghost: function (plot, bar, left, width) {
        const state = plot.__twGantt;
        if (!state.ghost) {
            const overlay = globalThis.twGanttChart._overlay(plot);
            state.ghost = document.createElement('div');
            state.ghost.className = overlay?.dataset.ghostClass || '';
            state.ghost.dataset.ganttGhost = '';
            overlay?.appendChild(state.ghost);
        }
        state.ghost.style.top = bar.style.top;
        state.ghost.style.height = bar.style.height;
        state.ghost.style.transform = bar.style.transform;
        state.ghost.style.left = left + '%';
        state.ghost.style.width = Math.max(0, width) + '%';
    },

    _line: function (plot, x1, y1, x2, y2) {
        const state = plot.__twGantt;
        if (!state.line) {
            state.line = document.createElement('div');
            state.line.className = globalThis.twGanttChart._overlay(plot)?.dataset.lineClass || '';
            state.line.dataset.ganttLine = '';
            document.body.appendChild(state.line);
        }
        state.line.style.left = x1 + 'px';
        state.line.style.top = y1 + 'px';
        state.line.style.width = Math.hypot(x2 - x1, y2 - y1) + 'px';
        state.line.style.transform = 'rotate(' + Math.atan2(y2 - y1, x2 - x1) + 'rad)';
    },

    _clearPreview: function (plot) {
        const state = plot.__twGantt;
        if (!state) return;
        state.ghost?.remove();
        state.line?.remove();
        state.ghost = null;
        state.line = null;
    },

    // The result of a drag from where it started to where the pointer is now, in plot percentages (or, for
    // progress, a fraction of the bar).
    result: function (hit, plotWidth, startX, x) {
        const left = Number(hit.bar.dataset.left);
        const width = Number(hit.bar.dataset.width);
        const delta = (x - startX) / plotWidth * 100;
        switch (hit.zone) {
            case 'resize-start':
                return { start: Math.min(left + delta, left + width), end: left + width };
            case 'resize-end':
                return { start: left, end: Math.max(left, left + width + delta) };
            case 'progress':
                return { progress: Math.min(1, Math.max(0, (x - hit.rect.left) / Math.max(1, hit.rect.width))) };
            default:
                return { start: left + delta, end: left + width + delta };
        }
    },

    _anchorOf: function (target, x) {
        if (target.zone === 'link-start' || target.zone === 'resize-start') return 'start';
        if (target.zone === 'link-end' || target.zone === 'resize-end') return 'end';
        return x < target.rect.left + target.rect.width / 2 ? 'start' : 'end';
    },

    _commit: async function (plot, hit, plotWidth, startX, ev) {
        const self = globalThis.twGanttChart;
        const dotnetRef = plot.__twGantt.dotnetRef;
        const key = hit.bar.dataset.key;
        if (hit.zone.startsWith('link')) {
            const target = self.hit(plot, ev.clientX, ev.clientY) ?? self._anyBarAt(plot, ev.clientX, ev.clientY);
            if (target && target.bar !== hit.bar) {
                await globalThis.twPicker._invokeSafely(dotnetRef, 'CommitLink', key, hit.zone === 'link-start' ? 'start' : 'end', target.bar.dataset.key, self._anchorOf(target, ev.clientX));
            }
            return;
        }
        const result = self.result(hit, plotWidth, startX, ev.clientX);
        if (result.progress !== undefined) {
            await globalThis.twPicker._invokeSafely(dotnetRef, 'CommitProgressDrag', key, result.progress);
        } else {
            await globalThis.twPicker._invokeSafely(dotnetRef, 'CommitBarDrag', key, hit.zone, result.start, result.end);
        }
    },

    attach: function (plot, dotnetRef) {
        if (!plot || plot.__twGantt) return;
        const self = globalThis.twGanttChart;
        const state = { dotnetRef: dotnetRef, active: null, ghost: null, line: null, drag: null, suppressClick: false };
        plot.__twGantt = state;

        state.onHover = function (e) {
            if (state.drag) return;
            const hit = self.hit(plot, e.clientX, e.clientY);
            self._setActive(plot, hit?.bar ?? null);
            plot.style.cursor = hit ? self._cursors[hit.zone] : '';
        };

        state.onLeave = function () {
            if (state.drag) return;
            self._setActive(plot, null);
            plot.style.cursor = '';
        };

        state.onDown = function (e) {
            if (e.button !== 0) return;
            const hit = self.hit(plot, e.clientX, e.clientY);
            if (!hit) return;
            const plotWidth = plot.getBoundingClientRect().width || 1;
            const drag = { x: e.clientX, y: e.clientY, started: false, pointerId: e.pointerId };
            state.drag = drag;

            const onMove = function (ev) {
                if (ev.pointerId !== drag.pointerId) return;
                if (!drag.started && Math.hypot(ev.clientX - drag.x, ev.clientY - drag.y) < self._threshold) return;
                drag.started = true;
                ev.preventDefault();
                if (hit.zone.startsWith('link')) {
                    const anchorX = hit.zone === 'link-start' ? hit.rect.left : hit.rect.right;
                    self._line(plot, anchorX, hit.rect.top + hit.rect.height / 2, ev.clientX, ev.clientY);
                    return;
                }
                const result = self.result(hit, plotWidth, drag.x, ev.clientX);
                if (result.progress !== undefined) {
                    const left = Number(hit.bar.dataset.left);
                    self._ghost(plot, hit.bar, left, Number(hit.bar.dataset.width) * result.progress);
                } else {
                    self._ghost(plot, hit.bar, result.start, result.end - result.start);
                }
            };

            const onEnd = async function (ev) {
                if (ev.pointerId !== undefined && ev.pointerId !== drag.pointerId) return;
                document.removeEventListener('pointermove', onMove);
                document.removeEventListener('pointerup', onEnd);
                document.removeEventListener('pointercancel', onEnd);
                state.drag = null;
                if (!drag.started || ev.type === 'pointercancel') {
                    self._clearPreview(plot);
                    return;
                }

                // The pointer was dragged, so the click that follows is not a click on the row.
                state.suppressClick = true;
                state.line?.remove();
                state.line = null;
                try {
                    await self._commit(plot, hit, plotWidth, drag.x, ev);
                } finally {
                    // Kept until .NET answers, so an accepted change does not flash back before the bar moves.
                    self._clearPreview(plot);
                }
            };

            document.addEventListener('pointermove', onMove);
            document.addEventListener('pointerup', onEnd);
            document.addEventListener('pointercancel', onEnd);
        };

        state.onClick = function (e) {
            if (!state.suppressClick) return;
            state.suppressClick = false;
            e.stopPropagation();
            e.preventDefault();
        };

        plot.addEventListener('pointermove', state.onHover);
        plot.addEventListener('pointerleave', state.onLeave);
        plot.addEventListener('pointerdown', state.onDown);
        plot.addEventListener('click', state.onClick, true);
    },

    detach: function (plot) {
        const state = plot?.__twGantt;
        if (!state) return;
        plot.removeEventListener('pointermove', state.onHover);
        plot.removeEventListener('pointerleave', state.onLeave);
        plot.removeEventListener('pointerdown', state.onDown);
        plot.removeEventListener('click', state.onClick, true);
        globalThis.twGanttChart._clearPreview(plot);
        plot.style.cursor = '';
        delete plot.__twGantt;
    },

    // Scrolls a zoomed-in plot so a point (0 to 1 across it) sits a little after the start of the view.
    scrollTo: function (scroller, fraction) {
        if (!scroller) return;
        const max = Math.max(0, scroller.scrollWidth - scroller.clientWidth);
        const target = Math.min(max, Math.max(0, fraction * scroller.scrollWidth - scroller.clientWidth * 0.15));
        // The plot is drawn left to right either way, but a right to left scroller counts back from its right edge.
        scroller.scrollLeft = globalThis.twDirection.isRtl(scroller) ? target - max : target;
    }
};

// Sheets (TwSpreadsheet): the parts of the spreadsheet that must happen in the browser at once. The grid keeps focus and
// points at the active cell with aria-activedescendant, while .NET decides what each key does; this module stops the
// browser's own handling of those keys (scrolling the page), turns pointer presses and drags into cell coordinates,
// by mouse or by finger, and collects the characters typed into the grid until the cell's field is ready, so fast typing is never lost on
// Blazor Server. Pasting reads the clipboard here and hands the text to .NET.
globalThis.twSpreadsheet = {
    // Keys .NET handles in the grid, whose default the browser must not run. Tab is left alone, so it leaves the grid.
    _gridKeys: new Set(['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Home', 'End', 'PageUp', 'PageDown', 'Enter', 'F2', 'Delete', 'Backspace', 'Escape']),

    // Keys handled with Ctrl or Cmd in the grid. V is left alone, since the paste event carries the text.
    _shortcutKeys: new Set(['a', 'b', 'i', 'u', 'z', 'y', 'c', 'x', ' ']),

    _state: function (grid) {
        return grid?.__twSpreadsheet ?? null;
    },

    // The cell, column heading, row heading or corner an element is in, as a zero based row and column, with -1
    // standing for a heading. Returns null for anything else.
    _target: function (grid, element) {
        const cell = element?.closest?.('td, th');
        if (!cell || !grid.contains(cell)) return null;
        const row = cell.parentElement;
        const inBody = row.parentElement?.tagName === 'TBODY';
        return { row: inBody ? row.sectionRowIndex : -1, column: cell.cellIndex - 1 };
    },

    _onGridKeyDown: function (grid, state, e) {
        if (globalThis.twKeyboard.isComposing(e)) return;
        if (e.ctrlKey || e.metaKey) {
            if (globalThis.twSpreadsheet._shortcutKeys.has(e.key.toLowerCase())) e.preventDefault();
            return;
        }

        if (globalThis.twSpreadsheet._gridKeys.has(e.key) || (e.key === ' ' && e.shiftKey)) {
            e.preventDefault();
            return;
        }

        // A printable character starts editing the cell. It is kept until the cell's field is ready.
        if (e.key.length === 1 && !e.altKey && grid.dataset.readonly !== 'true') {
            e.preventDefault();
            state.buffer += e.key;
            if (!state.pending) {
                state.pending = true;
                void globalThis.twPicker._invokeSafely(state.dotnetRef, 'BeginTyping');
            }
        }
    },

    _onEditorKeyDown: function (grid, e) {
        if (globalThis.twKeyboard.isComposing(e)) return;
        const kind = e.target.dataset.twSpreadsheetEditor;
        if (e.key === 'Enter' || e.key === 'Escape' || e.key === 'F2' || (e.key === 'Tab' && kind !== 'rename')) {
            e.preventDefault();
            return;
        }

        // In a cell started by typing, the arrow keys finish the edit and move, instead of moving the caret.
        if (kind === 'cell' && grid.dataset.editing === 'enter' && e.key.startsWith('Arrow')) e.preventDefault();
    },

    // Resizes a column while its heading's edge is dragged, then hands the width to .NET. The <col> and the table are
    // resized here at once, so the drag follows the pointer without waiting on a round trip. The table's zoom scales
    // the pointer's movement, and the edge moves the other way in a right to left layout.
    _startResize: function (grid, dotnetRef, e, touch) {
        e.preventDefault();
        e.stopPropagation();
        const heading = e.target.closest('th');
        const col = grid.querySelectorAll(':scope > colgroup > col')[heading.cellIndex];
        if (!col) return;
        const column = heading.cellIndex - 1;
        const startX = (touch ? e.touches[0] : e).clientX;
        const startWidth = Number.parseFloat(col.style.width) || col.getBoundingClientRect().width;
        const startTable = Number.parseFloat(grid.style.width) || grid.getBoundingClientRect().width;
        const zoom = Number.parseFloat(grid.dataset.zoom) || 1;
        const direction = globalThis.twDirection.isRtl(grid) ? -1 : 1;
        let width = startWidth;

        document.documentElement.style.cursor = 'col-resize';
        globalThis.twSpreadsheet._follow(touch, function (point) {
            width = Math.min(1000, Math.max(24, Math.round(startWidth + ((point.clientX - startX) / zoom) * direction)));
            col.style.width = width + 'px';
            grid.style.width = (startTable + width - startWidth) + 'px';
        }, function () {
            document.documentElement.style.cursor = '';
            if (width !== startWidth) void globalThis.twPicker._invokeSafely(dotnetRef, 'ResizeColumn', column, width);
        });
    },

    // Resizes a row while its heading's bottom edge is dragged, then hands the height to .NET, the same way columns
    // are resized.
    _startRowResize: function (grid, dotnetRef, e, touch) {
        e.preventDefault();
        e.stopPropagation();
        const row = e.target.closest('tr');
        if (!row) return;
        const index = row.sectionRowIndex;
        const startY = (touch ? e.touches[0] : e).clientY;
        const startHeight = Number.parseFloat(row.style.height) || row.getBoundingClientRect().height;
        const zoom = Number.parseFloat(grid.dataset.zoom) || 1;
        let height = startHeight;

        document.documentElement.style.cursor = 'row-resize';
        globalThis.twSpreadsheet._follow(touch, function (point) {
            height = Math.min(400, Math.max(16, Math.round(startHeight + (point.clientY - startY) / zoom)));
            row.style.height = height + 'px';
        }, function () {
            document.documentElement.style.cursor = '';
            if (height !== startHeight) void globalThis.twPicker._invokeSafely(dotnetRef, 'ResizeRow', index, height);
        });
    },

    // Follows a drag on the document until the mouse button or the finger is lifted, handing each new point to move and
    // calling end once. A finger's moves are kept from scrolling the page while it drags.
    _follow: function (touch, move, end) {
        const moveType = touch ? 'touchmove' : 'mousemove';
        const endTypes = touch ? ['touchend', 'touchcancel'] : ['mouseup'];
        const onMove = function (ev) {
            const point = touch ? ev.touches[0] : ev;
            if (!point) return;
            if (touch && ev.cancelable) ev.preventDefault();
            move(point);
        };
        const onEnd = function () {
            document.removeEventListener(moveType, onMove);
            endTypes.forEach(function (type) { document.removeEventListener(type, onEnd); });
            end();
        };

        document.addEventListener(moveType, onMove, { passive: false });
        endTypes.forEach(function (type) { document.addEventListener(type, onEnd); });
    },

    // The nearest element around the grid that scrolls, or null.
    _scroller: function (grid) {
        for (let element = grid.parentElement; element && element !== document.body; element = element.parentElement) {
            if (/(auto|scroll)/.test(getComputedStyle(element).overflow)) return element;
        }
        return null;
    },

    // The part of the scrolling area that shows cells, in viewport coordinates: inside its borders and scrollbars, and
    // past the sticky column and row headings.
    _cellArea: function (grid, scroller) {
        const rect = scroller.getBoundingClientRect();
        const area = { left: rect.left + scroller.clientLeft, top: rect.top + scroller.clientTop };
        area.right = area.left + (scroller.clientWidth || rect.right - rect.left);
        area.bottom = area.top + (scroller.clientHeight || rect.bottom - rect.top);
        const corner = grid.tHead?.rows[0]?.cells[0]?.getBoundingClientRect();
        if (corner && corner.width > 0) {
            if (globalThis.twDirection.isRtl(grid)) area.right = Math.min(area.right, corner.left);
            else area.left = Math.max(area.left, corner.right);
            area.top = Math.max(area.top, corner.bottom);
        }
        return area;
    },

    // How many pixels to scroll in one frame for a finger this many pixels into the band at an edge, up to 24.
    _edgeSpeed: function (depth) {
        return Math.round(Math.min(24, 4 + depth / 2));
    },

    // How far to scroll along one axis in one frame for a finger at position, given where the cells start and end on
    // that axis: nothing outside the 32 pixel band at each edge, and faster the further into or past an edge it is.
    // Negative scrolls towards the start.
    _edgeStep: function (position, start, end) {
        const edge = 32;
        const sheets = globalThis.twSpreadsheet;
        if (position < start + edge) return -sheets._edgeSpeed(start + edge - position);
        if (position > end - edge) return sheets._edgeSpeed(position - end + edge);
        return 0;
    },

    // Scrolls by the given amounts and returns whether the scrolling area moved, which it does not at its ends.
    _scrollBy: function (scroller, x, y) {
        if ((x === 0 && y === 0) || typeof scroller.scrollBy !== 'function') return false;
        const left = scroller.scrollLeft;
        const top = scroller.scrollTop;
        scroller.scrollBy(x, y);
        return scroller.scrollLeft !== left || scroller.scrollTop !== top;
    },

    // Extends a finger's selection to the cell at a point, once per new cell. A heading is ignored.
    _extendTo: function (grid, dotnetRef, touch, x, y) {
        const target = globalThis.twSpreadsheet._target(grid, document.elementFromPoint(x, y));
        if (!target || target.row < 0 || target.column < 0) return;
        const key = target.row + ':' + target.column;
        if (key === touch.last) return;
        touch.last = key;
        void globalThis.twPicker._invokeSafely(dotnetRef, 'PointerExtend', target.row, target.column);
    },

    // Moves a finger's selection to the cell under it. Close to or past an edge of the cells, the grid scrolls that
    // way and the selection goes to the last cell in view, so it can reach cells out of view. Returns whether the grid
    // scrolled, so the caller keeps scrolling while the finger rests there.
    _dragTo: function (grid, dotnetRef, touch) {
        const sheets = globalThis.twSpreadsheet;
        let x = touch.point.clientX;
        let y = touch.point.clientY;
        let scrolled = false;
        const scroller = sheets._scroller(grid);
        if (scroller) {
            const area = sheets._cellArea(grid, scroller);
            scrolled = sheets._scrollBy(scroller, sheets._edgeStep(x, area.left, area.right), sheets._edgeStep(y, area.top, area.bottom));

            // A point past the cells, or over a heading, is moved onto the nearest cell in view.
            x = Math.min(Math.max(x, area.left + 1), area.right - 1);
            y = Math.min(Math.max(y, area.top + 1), area.bottom - 1);
        }

        sheets._extendTo(grid, dotnetRef, touch, x, y);
        return scrolled;
    },

    // Ends a finger's selection drag, and any scrolling it started.
    _stopTouch: function (state) {
        const frame = state.touch?.frame;
        if (frame) (globalThis.cancelAnimationFrame ?? clearTimeout)(frame);
        state.touch = null;
    },

    // Dialog (delete a sheet, insert a table, filter a column): keeps Tab inside it, closes it on Escape through the
    // shared Escape stack, and moves focus to the element marked data-autofocus, or else the first one in it.
    openDialog: function (panel, dotnetRef) {
        if (!panel || panel.__twSpreadsheetDialog) return;
        panel.__twSpreadsheetDialog = true;
        globalThis.twDialog._pushEscape({ surface: panel, dotnetRef: dotnetRef, method: 'CloseDialog' });
        globalThis.twDialog.trapFocus(panel);
        const target = panel.querySelector('[data-autofocus]') ?? globalThis.twDialog.getFocusableElements(panel)[0] ?? panel;
        target.focus();
    },

    closeDialog: function (panel) {
        if (!panel?.__twSpreadsheetDialog) return;
        delete panel.__twSpreadsheetDialog;
        globalThis.twDialog.unregisterEscape(panel);
        globalThis.twDialog.releaseFocusTrap(panel);
    },

    attach: function (grid, dotnetRef) {
        if (!grid || grid.__twSpreadsheet) return;
        const root = grid.closest('[data-tw-spreadsheet]') ?? grid;
        const state = { dotnetRef: dotnetRef, root: root, buffer: '', pending: false, dragging: false, last: null, touch: null };

        const onKeyDown = function (e) {
            if (e.target === grid) {
                globalThis.twSpreadsheet._onGridKeyDown(grid, state, e);
            } else if (e.target?.dataset?.twSpreadsheetEditor) {
                globalThis.twSpreadsheet._onEditorKeyDown(grid, e);
            } else if (e.key === 'Escape' && root.dataset.fullscreen === 'true' && !e.defaultPrevented
                && !e.target?.closest?.('[role="menu"], [data-tw-popover]')) {
                // Escape on the toolbar or the footer leaves full screen; the grid handles its own Escape in .NET,
                // and an open menu or list closes first.
                void globalThis.twPicker._invokeSafely(dotnetRef, 'ExitFullScreen');
            }
        };

        const onMouseDown = function (e) {
            if (e.target?.dataset?.twSpreadsheetEditor) return;
            if (e.button === 0 && e.target?.dataset?.twSpreadsheetResize !== undefined) {
                globalThis.twSpreadsheet._startResize(grid, dotnetRef, e, false);
                return;
            }

            if (e.button === 0 && e.target?.dataset?.twSpreadsheetRowResize !== undefined) {
                globalThis.twSpreadsheet._startRowResize(grid, dotnetRef, e, false);
                return;
            }

            // A table heading's filter button opens its filter on click, without moving the selection.
            if (e.target?.closest?.('[data-tw-spreadsheet-filter]')) return;

            const target = globalThis.twSpreadsheet._target(grid, e.target);
            if (!target) return;

            // A right-click selects the cell under the pointer first, unless it is already selected, so the context
            // menu acts on what was clicked.
            if (e.button === 2) {
                void globalThis.twPicker._invokeSafely(dotnetRef, 'PointerContext', target.row, target.column);
                return;
            }

            if (e.button !== 0) return;
            // Stops text selection, and keeps focus in a formula being typed so the click can add a reference to it.
            e.preventDefault();
            if (grid.dataset.pointing !== 'true') grid.focus({ preventScroll: true });
            state.dragging = true;
            state.last = target.row + ':' + target.column;
            void globalThis.twPicker._invokeSafely(dotnetRef, 'PointerDown', target.row, target.column, e.shiftKey);
        };

        const onMouseMove = function (e) {
            if (!state.dragging) return;
            if ((e.buttons & 1) === 0) {
                state.dragging = false;
                return;
            }
            const target = globalThis.twSpreadsheet._target(grid, document.elementFromPoint(e.clientX, e.clientY));
            if (!target) return;
            const key = target.row + ':' + target.column;
            if (key === state.last) return;
            state.last = key;
            void globalThis.twPicker._invokeSafely(dotnetRef, 'PointerExtend', target.row, target.column);
        };

        const onMouseUp = function () { state.dragging = false; };

        // Touch: a tap selects a cell through the mouse events the browser sends after it. A finger dragged from the
        // active cell or the selected range extends the selection instead of scrolling, and a heading's edge resizes
        // its column or row. A drag anywhere else scrolls the grid as usual.
        const onTouchStart = function (e) {
            globalThis.twSpreadsheet._stopTouch(state);
            if (e.touches.length !== 1 || e.target?.dataset?.twSpreadsheetEditor) return;
            if (e.target?.dataset?.twSpreadsheetResize !== undefined) {
                globalThis.twSpreadsheet._startResize(grid, dotnetRef, e, true);
                return;
            }

            if (e.target?.dataset?.twSpreadsheetRowResize !== undefined) {
                globalThis.twSpreadsheet._startRowResize(grid, dotnetRef, e, true);
                return;
            }

            if (grid.dataset.pointing === 'true' || e.target?.closest?.('[data-tw-spreadsheet-filter]')) return;
            const cell = e.target?.closest?.('td');
            const target = globalThis.twSpreadsheet._target(grid, e.target);
            if (!cell || !target) return;
            if (cell.getAttribute('aria-selected') !== 'true' && cell.id !== grid.getAttribute('aria-activedescendant')) return;
            state.touch = { last: target.row + ':' + target.column, moved: false, point: null, frame: 0 };
        };

        const onTouchMove = function (e) {
            if (!state.touch) return;
            if (e.touches.length !== 1) {
                globalThis.twSpreadsheet._stopTouch(state);
                return;
            }

            if (e.cancelable) e.preventDefault();
            const touch = state.touch;
            touch.moved = true;
            touch.point = { clientX: e.touches[0].clientX, clientY: e.touches[0].clientY };

            // While the grid is scrolling under a finger resting at an edge, each frame picks up the new point.
            if (touch.frame) return;
            const schedule = globalThis.requestAnimationFrame ?? function (fn) { return setTimeout(fn, 16); };
            const run = function () {
                touch.frame = 0;
                if (state.touch !== touch) return;
                if (globalThis.twSpreadsheet._dragTo(grid, dotnetRef, touch)) touch.frame = schedule(run);
            };
            if (globalThis.twSpreadsheet._dragTo(grid, dotnetRef, touch)) touch.frame = schedule(run);
        };

        // A finished drag is not a tap, so the browser must not follow it with a click that selects one cell.
        const onTouchEnd = function (e) {
            if (state.touch?.moved && e.cancelable) e.preventDefault();
            globalThis.twSpreadsheet._stopTouch(state);
        };

        const onDoubleClick = function (e) {
            if (e.target?.dataset?.twSpreadsheetEditor) return;

            // A double-click on a column or row edge fits it to its contents, as in a spreadsheet.
            if (e.target?.dataset?.twSpreadsheetResize !== undefined) {
                const column = e.target.closest('th').cellIndex - 1;
                const width = globalThis.twSpreadsheet.fitColumn(grid, column);
                if (width > 0) void globalThis.twPicker._invokeSafely(dotnetRef, 'ResizeColumn', column, width);
                return;
            }

            if (e.target?.dataset?.twSpreadsheetRowResize !== undefined) {
                const row = e.target.closest('tr').sectionRowIndex;
                const height = globalThis.twSpreadsheet.fitRow(grid, row);
                if (height > 0) void globalThis.twPicker._invokeSafely(dotnetRef, 'ResizeRow', row, height);
                return;
            }

            const target = globalThis.twSpreadsheet._target(grid, e.target);
            if (target && target.row >= 0 && target.column >= 0) {
                void globalThis.twPicker._invokeSafely(dotnetRef, 'PointerDoubleClick', target.row, target.column);
            }
        };

        const onPaste = function (e) {
            if (e.target !== grid) return;
            e.preventDefault();
            const text = e.clipboardData?.getData('text/plain') ?? '';
            if (text) void globalThis.twPicker._invokeSafely(dotnetRef, 'PasteText', text);
        };

        root.addEventListener('keydown', onKeyDown);
        grid.addEventListener('mousedown', onMouseDown);
        grid.addEventListener('dblclick', onDoubleClick);
        grid.addEventListener('paste', onPaste);
        document.addEventListener('mousemove', onMouseMove);
        document.addEventListener('mouseup', onMouseUp);
        grid.addEventListener('touchstart', onTouchStart, { passive: false });
        grid.addEventListener('touchmove', onTouchMove, { passive: false });
        grid.addEventListener('touchend', onTouchEnd);
        grid.addEventListener('touchcancel', onTouchEnd);
        state.handlers = {
            onKeyDown: onKeyDown, onMouseDown: onMouseDown, onDoubleClick: onDoubleClick, onPaste: onPaste, onMouseMove: onMouseMove, onMouseUp: onMouseUp,
            onTouchStart: onTouchStart, onTouchMove: onTouchMove, onTouchEnd: onTouchEnd
        };
        grid.__twSpreadsheet = state;
    },

    // Focuses a cell's or the formula bar's field, with the caret at the end. When the edit was started by typing, the
    // characters collected since are put in first, through an input event so .NET receives them in order.
    focusEditor: function (grid, id, takeTyped) {
        const input = document.getElementById(id);
        const state = globalThis.twSpreadsheet._state(grid);
        if (!input) {
            if (state) {
                state.buffer = '';
                state.pending = false;
            }
            return;
        }

        if (takeTyped && state) {
            input.value = state.buffer;
            state.buffer = '';
            state.pending = false;
            input.dispatchEvent(new Event('input', { bubbles: true }));
        }

        input.focus({ preventScroll: true });
        const end = input.value.length;
        try {
            input.setSelectionRange(end, end);
        } catch {
            // Some input types cannot place the caret; focus alone is enough.
        }
    },

    focus: function (grid) {
        if (grid && typeof grid.focus === 'function') grid.focus({ preventScroll: true });
    },

    // Marks the toolbar with data-overflowing while its controls do not fit on one line, so the theme can show the
    // More tools button only when it is needed. While the toolbar is expanded the mark is left as it is, since the
    // wrapped controls always fit.
    observeToolbar: function (grid) {
        const state = globalThis.twSpreadsheet._state(grid);
        if (!state) return;
        const items = state.root.querySelector('[data-tw-spreadsheet-toolbar-items]');
        if (state.toolbarItems === items) return;
        state.toolbarObserver?.disconnect();
        state.toolbarObserver = null;
        state.toolbarItems = items;
        if (!items) return;

        const toolbar = items.closest('[data-tw-spreadsheet-toolbar]') ?? items.parentElement;
        const measure = function () {
            if (toolbar.dataset.expanded === 'true') return;
            toolbar.toggleAttribute('data-overflowing', items.scrollWidth > items.clientWidth + 1);
        };

        if (typeof ResizeObserver === 'function') {
            state.toolbarObserver = new ResizeObserver(measure);
            state.toolbarObserver.observe(items);
        }

        measure();
    },

    // Full screen: stops the page behind from scrolling while the spreadsheet covers the window, and restores the
    // page's own overflow afterwards.
    setFullScreen: function (grid, on) {
        const state = globalThis.twSpreadsheet._state(grid);
        const html = document.documentElement;
        if (on) {
            if (state && state.previousOverflow === undefined) state.previousOverflow = html.style.overflow;
            html.style.overflow = 'hidden';
        } else {
            html.style.overflow = state?.previousOverflow ?? '';
            if (state) delete state.previousOverflow;
        }
    },

    // Scrolls a cell into view. The scrolling area's scroll padding keeps it clear of the sticky headings.
    scrollToCell: function (id) {
        const cell = id ? document.getElementById(id) : null;
        if (cell && typeof cell.scrollIntoView === 'function') cell.scrollIntoView({ block: 'nearest', inline: 'nearest' });
    },

    // The width a column needs for its widest content, heading included: each cell clips its text, so its scroll
    // width is the width of the text plus its padding. Returns 0 when the column is not there.
    fitColumn: function (grid, column) {
        const rows = Array.from(grid?.querySelectorAll(':scope > thead > tr, :scope > tbody > tr') ?? []);
        if (rows.length === 0 || column < 0) return 0;
        let widest = 0;
        rows.forEach(function (row) {
            const cell = row.cells[column + 1];
            if (cell && !row.hidden) widest = Math.max(widest, cell.scrollWidth);
        });
        return widest > 0 ? Math.min(1000, Math.max(24, Math.ceil(widest) + 4)) : 0;
    },

    // The height a row needs for its tallest text, found by letting the row size itself for a moment. Never less than
    // the standard 32 pixels, so plain text goes back to the standard height. Returns 0 when the row is not there.
    fitRow: function (grid, row) {
        const tr = grid?.tBodies?.[0]?.rows?.[row];
        if (!tr) return 0;
        const zoom = Number.parseFloat(grid.dataset.zoom) || 1;
        const previous = tr.style.height;
        tr.style.height = 'auto';
        const natural = tr.getBoundingClientRect().height / zoom;
        tr.style.height = previous;
        return Math.min(400, Math.max(32, Math.ceil(natural) + 8));
    },

    // Reads the clipboard for the context menu's Paste. Returns null when the browser refuses.
    readText: async function () {
        try {
            return await navigator.clipboard?.readText() ?? null;
        } catch {
            return null;
        }
    },

    copyText: async function (text) {
        try {
            await navigator.clipboard?.writeText(text);
        } catch {
            // Clipboard access was refused (an insecure page or no permission); copying within the sheet still works.
        }
    },

    detach: function (grid) {
        const state = globalThis.twSpreadsheet._state(grid);
        if (!state) return;
        const h = state.handlers;
        state.root.removeEventListener('keydown', h.onKeyDown);
        grid.removeEventListener('mousedown', h.onMouseDown);
        grid.removeEventListener('dblclick', h.onDoubleClick);
        grid.removeEventListener('paste', h.onPaste);
        document.removeEventListener('mousemove', h.onMouseMove);
        document.removeEventListener('mouseup', h.onMouseUp);
        grid.removeEventListener('touchstart', h.onTouchStart);
        grid.removeEventListener('touchmove', h.onTouchMove);
        grid.removeEventListener('touchend', h.onTouchEnd);
        grid.removeEventListener('touchcancel', h.onTouchEnd);
        globalThis.twSpreadsheet._stopTouch(state);
        state.toolbarObserver?.disconnect();
        delete grid.__twSpreadsheet;
    }
};
