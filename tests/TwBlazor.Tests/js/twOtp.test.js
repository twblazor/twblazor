// @vitest-environment jsdom

import { afterEach, describe, expect, test } from 'vitest';

// Load the script once - it assigns window.twOtp on evaluation.
await import('../../../src/TwBlazor/wwwroot/js/twblazor.js');

const otp = globalThis.twOtp;

// The markup TwOtp renders: a [data-tw-otp] field holding the slots and the native input laid over them.
function build(length = 6, value = '') {
    const field = document.createElement('div');
    field.setAttribute('data-tw-otp', '');

    const slots = document.createElement('div');
    for (let i = 0; i < length; i++) {
        const slot = document.createElement('div');
        slot.setAttribute('data-otp-slot', '');
        slots.appendChild(slot);
    }

    const input = document.createElement('input');
    input.type = 'text';
    input.value = value;

    field.append(slots, input);
    document.body.appendChild(field);
    return { field, input, slots: Array.from(slots.children) };
}

// Types the way a browser does: the text lands at the caret, then the input event fires.
function type(el, text) {
    const start = el.selectionStart;
    const end = el.selectionEnd;
    el.value = el.value.slice(0, start) + text + el.value.slice(end);
    el.setSelectionRange(start + text.length, start + text.length);
    el.dispatchEvent(new InputEvent('input', { bubbles: true, inputType: 'insertText', data: text }));
}

function paste(el, text) {
    const event = new Event('paste', { bubbles: true, cancelable: true });
    event.clipboardData = { getData: () => text };
    el.dispatchEvent(event);
    return event;
}

function key(el, name) {
    const event = new KeyboardEvent('keydown', { key: name, bubbles: true, cancelable: true });
    el.dispatchEvent(event);
    return event;
}

function active(slots) {
    return slots.map(slot => slot.getAttribute('data-active'));
}

describe('twOtp', () => {
    afterEach(() => {
        document.body.innerHTML = '';
    });

    describe('_digit', () => {
        test('reads ASCII digits', () => {
            expect(otp._digit('0')).toBe('0');
            expect(otp._digit('7')).toBe('7');
        });

        test('turns the digits of other scripts into 0-9', () => {
            expect(otp._digit('٣')).toBe('3'); // Arabic-Indic
            expect(otp._digit('۹')).toBe('9'); // Persian
            expect(otp._digit('०')).toBe('0'); // Devanagari
            expect(otp._digit('৫')).toBe('5'); // Bengali
            expect(otp._digit('４')).toBe('4'); // Fullwidth
        });

        test('returns null for anything that is not a digit', () => {
            expect(otp._digit('a')).toBeNull();
            expect(otp._digit('-')).toBeNull();
            expect(otp._digit(' ')).toBeNull();
        });
    });

    describe('_filter', () => {
        test('keeps digits and drops spaces, dashes and letters', () => {
            expect(otp._filter('123 456', 'digits', 6)).toBe('123456');
            expect(otp._filter('12-3a4', 'digits', 6)).toBe('1234');
        });

        test('cuts the code to its length', () => {
            expect(otp._filter('123456789', 'digits', 6)).toBe('123456');
        });

        test('keeps only letters for a letter code', () => {
            expect(otp._filter('ab-12 cD', 'letters', 6)).toBe('abcD');
        });

        test('keeps letters and digits for an alphanumeric code', () => {
            expect(otp._filter('ab-12 cd', 'alphanumeric', 6)).toBe('ab12cd');
            expect(otp._filter('é1ü2', 'alphanumeric', 6)).toBe('12');
        });

        test('handles an empty or missing value', () => {
            expect(otp._filter('', 'digits', 6)).toBe('');
            expect(otp._filter(null, 'digits', 6)).toBe('');
        });
    });

    describe('_active', () => {
        test('marks nothing while the input does not have focus', () => {
            expect(otp._active(2, 6, 2, 2, false)).toEqual([-1, -1, false]);
        });

        test('shows the caret in the first empty slot', () => {
            expect(otp._active(2, 6, 2, 2, true)).toEqual([2, 2, true]);
        });

        test('marks a selected character without a caret', () => {
            expect(otp._active(4, 6, 1, 2, true)).toEqual([1, 1, false]);
        });

        test('marks the last slot of a full code', () => {
            expect(otp._active(6, 6, 6, 6, true)).toEqual([5, 5, false]);
        });

        test('marks every slot of a wider selection', () => {
            expect(otp._active(6, 6, 0, 6, true)).toEqual([0, 5, false]);
        });
    });

    describe('typing', () => {
        test('filters what is typed and keeps the caret after it', () => {
            const { input } = build();
            otp.attach(input, 'digits', 6);
            input.focus();

            type(input, '1a2');

            expect(input.value).toBe('12');
            expect(input.selectionStart).toBe(2);
            expect(input.selectionEnd).toBe(2);
        });

        test('never holds more than the code length', () => {
            const { input } = build(4, '1234');
            otp.attach(input, 'digits', 4);
            input.setSelectionRange(4, 4);

            type(input, '5');

            expect(input.value).toBe('1234');
        });

        test('typing over a selected character replaces it and selects the next one', () => {
            const { input } = build(6, '123456');
            otp.attach(input, 'digits', 6);
            input.focus();
            input.setSelectionRange(2, 3);

            type(input, '9');

            expect(input.value).toBe('129456');
            expect(input.selectionStart).toBe(3);
            expect(input.selectionEnd).toBe(4);
        });

        test('marks the slot being typed into', () => {
            const { input, slots } = build(4);
            otp.attach(input, 'digits', 4);
            input.focus();

            type(input, '1');

            expect(active(slots)).toEqual([null, 'caret', null, null]);
        });

        test('deleting leaves the caret where it is, without selecting', () => {
            const { input } = build(6, '1234');
            otp.attach(input, 'digits', 6);
            input.focus();
            input.value = '124';
            input.setSelectionRange(2, 2);

            input.dispatchEvent(new InputEvent('input', { bubbles: true, inputType: 'deleteContentBackward' }));

            expect(input.selectionStart).toBe(2);
            expect(input.selectionEnd).toBe(2);
        });

        test('ignores input while an IME composition is in progress', () => {
            const { input } = build();
            otp.attach(input, 'digits', 6);
            input.value = 'ab';

            input.dispatchEvent(new InputEvent('input', { bubbles: true, isComposing: true }));

            expect(input.value).toBe('ab');
        });
    });

    describe('pasting', () => {
        test('a whole code replaces what is there, dropping separators', () => {
            const { input } = build(6, '99');
            otp.attach(input, 'digits', 6);
            input.focus();
            let reported = null;
            input.addEventListener('input', () => reported = input.value);

            const event = paste(input, ' 123-456 ');

            expect(event.defaultPrevented).toBe(true);
            expect(input.value).toBe('123456');
            expect(reported).toBe('123456');
        });

        test('part of a code goes in at the caret', () => {
            const { input } = build(6, '12');
            otp.attach(input, 'digits', 6);
            input.focus();
            input.setSelectionRange(2, 2);

            paste(input, '34');

            expect(input.value).toBe('1234');
            expect(input.selectionStart).toBe(4);
        });

        test('pasting nothing usable changes nothing', () => {
            const { input } = build(6, '12');
            otp.attach(input, 'digits', 6);
            let fired = false;
            input.addEventListener('input', () => fired = true);

            paste(input, 'abc');

            expect(input.value).toBe('12');
            expect(fired).toBe(false);
        });

        test('a read-only code is not changed', () => {
            const { input } = build(6, '12');
            input.readOnly = true;
            otp.attach(input, 'digits', 6);

            paste(input, '123456');

            expect(input.value).toBe('12');
        });
    });

    describe('keyboard', () => {
        test('focus from the keyboard puts the caret in the first empty slot', () => {
            const { input, slots } = build(4, '12');
            otp.attach(input, 'digits', 4);

            input.focus();

            expect(input.selectionStart).toBe(2);
            expect(input.selectionEnd).toBe(2);
            expect(active(slots)).toEqual([null, null, 'caret', null]);
        });

        test('focus on a full code selects its last character', () => {
            const { input, slots } = build(4, '1234');
            otp.attach(input, 'digits', 4);

            input.focus();

            expect(input.selectionStart).toBe(3);
            expect(input.selectionEnd).toBe(4);
            expect(active(slots)).toEqual([null, null, null, 'char']);
        });

        test('the arrow keys move between slots, selecting each character', () => {
            const { input, slots } = build(4, '123');
            otp.attach(input, 'digits', 4);
            input.focus();

            expect(key(input, 'ArrowLeft').defaultPrevented).toBe(true);
            expect([input.selectionStart, input.selectionEnd]).toEqual([2, 3]);
            expect(active(slots)).toEqual([null, null, 'char', null]);

            key(input, 'ArrowLeft');
            key(input, 'ArrowLeft');
            key(input, 'ArrowLeft');
            expect([input.selectionStart, input.selectionEnd]).toEqual([0, 1]);

            key(input, 'ArrowRight');
            expect([input.selectionStart, input.selectionEnd]).toEqual([1, 2]);
        });

        test('Arrow Right stops at the first empty slot', () => {
            const { input } = build(6, '12');
            otp.attach(input, 'digits', 6);
            input.focus();

            key(input, 'ArrowRight');
            key(input, 'ArrowRight');

            expect([input.selectionStart, input.selectionEnd]).toEqual([2, 2]);
        });

        test('Home and End jump to the first slot and the first empty slot', () => {
            const { input } = build(6, '123');
            otp.attach(input, 'digits', 6);
            input.focus();

            key(input, 'Home');
            expect([input.selectionStart, input.selectionEnd]).toEqual([0, 1]);

            key(input, 'End');
            expect([input.selectionStart, input.selectionEnd]).toEqual([3, 3]);
        });

        test('leaves modified keys and other keys alone', () => {
            const { input } = build(6, '123');
            otp.attach(input, 'digits', 6);
            input.focus();

            const shifted = new KeyboardEvent('keydown', { key: 'ArrowLeft', shiftKey: true, cancelable: true });
            input.dispatchEvent(shifted);

            expect(shifted.defaultPrevented).toBe(false);
            expect(key(input, 'Backspace').defaultPrevented).toBe(false);
            expect(key(input, 'Tab').defaultPrevented).toBe(false);
        });

        test('blur clears the marked slot', () => {
            const { input, slots } = build(4, '1');
            otp.attach(input, 'digits', 4);
            input.focus();

            input.blur();

            expect(active(slots)).toEqual([null, null, null, null]);
        });
    });

    describe('pointer', () => {
        test('clicking a filled slot selects its character', () => {
            const { input, slots } = build(4, '1234');
            slots.forEach((slot, i) => {
                slot.getBoundingClientRect = () => ({ left: i * 50, right: i * 50 + 44 });
            });
            otp.attach(input, 'digits', 4);
            input.dispatchEvent(new Event('pointerdown'));
            input.focus();

            input.dispatchEvent(new MouseEvent('click', { clientX: 60 }));

            expect([input.selectionStart, input.selectionEnd]).toEqual([1, 2]);
            expect(active(slots)).toEqual([null, 'char', null, null]);
        });

        test('clicking past the code puts the caret in the first empty slot', () => {
            const { input, slots } = build(4, '1');
            slots.forEach((slot, i) => {
                slot.getBoundingClientRect = () => ({ left: i * 50, right: i * 50 + 44 });
            });
            otp.attach(input, 'digits', 4);
            input.focus();

            input.dispatchEvent(new MouseEvent('click', { clientX: 190 }));

            expect([input.selectionStart, input.selectionEnd]).toEqual([1, 1]);
        });

        test('a click in the gap between slots picks the nearest', () => {
            const { input, slots } = build(4, '1234');
            slots.forEach((slot, i) => {
                slot.getBoundingClientRect = () => ({ left: i * 50, right: i * 50 + 44 });
            });

            expect(otp._slotAt(input, 46)).toBe(0);
            expect(otp._slotAt(input, 49)).toBe(1);
            expect(otp._slotAt(input, 500)).toBe(3);
        });
    });

    describe('read-only', () => {
        test('focus marks no slot, since nothing can be typed', () => {
            const { input, slots } = build(4, '1234');
            input.readOnly = true;
            otp.attach(input, 'digits', 4);

            input.focus();

            expect(active(slots)).toEqual([null, null, null, null]);
        });

        test('a click neither moves the selection nor marks a slot', () => {
            const { input, slots } = build(4, '1234');
            slots.forEach((slot, i) => {
                slot.getBoundingClientRect = () => ({ left: i * 50, right: i * 50 + 44 });
            });
            input.readOnly = true;
            otp.attach(input, 'digits', 4);
            input.dispatchEvent(new Event('pointerdown'));
            input.focus();
            input.setSelectionRange(1, 1);

            input.dispatchEvent(new MouseEvent('click', { clientX: 160 }));

            expect([input.selectionStart, input.selectionEnd]).toEqual([1, 1]);
            expect(active(slots)).toEqual([null, null, null, null]);
        });

        test('leaves the arrow keys to the browser', () => {
            const { input } = build(4, '1234');
            input.readOnly = true;
            otp.attach(input, 'digits', 4);
            input.focus();

            expect(key(input, 'ArrowLeft').defaultPrevented).toBe(false);
            expect(key(input, 'Home').defaultPrevented).toBe(false);
        });
    });

    describe('pointer press', () => {
        test('marks nothing until the click says which slot was picked', () => {
            const { input, slots } = build(4, '12');
            slots.forEach((slot, i) => {
                slot.getBoundingClientRect = () => ({ left: i * 50, right: i * 50 + 44 });
            });
            otp.attach(input, 'digits', 4);

            input.dispatchEvent(new Event('pointerdown'));
            input.focus();
            input.setSelectionRange(2, 2);
            input.dispatchEvent(new Event('selectionchange'));
            expect(active(slots)).toEqual([null, null, null, null]);

            input.dispatchEvent(new MouseEvent('click', { clientX: 10 }));
            expect(active(slots)).toEqual(['char', null, null, null]);
        });

        test('a press that never becomes a click lets go once released', async () => {
            const { input, slots } = build(4, '12');
            otp.attach(input, 'digits', 4);
            input.dispatchEvent(new Event('pointerdown'));
            input.focus();
            input.setSelectionRange(2, 2);

            input.dispatchEvent(new Event('pointerup'));
            await new Promise(resolve => setTimeout(resolve, 0));

            expect(active(slots)).toEqual([null, null, 'caret', null]);
        });

        test('a cancelled press lets go at once', () => {
            const { input, slots } = build(4, '12');
            otp.attach(input, 'digits', 4);
            input.dispatchEvent(new Event('pointerdown'));
            input.focus();
            input.setSelectionRange(2, 2);

            input.dispatchEvent(new Event('pointercancel'));

            expect(active(slots)).toEqual([null, null, 'caret', null]);
        });
    });

    describe('lifecycle', () => {
        test('update changes the length without attaching twice', () => {
            const { input } = build(6);
            otp.attach(input, 'digits', 6);
            const handlers = input.__twOtp;

            otp.update(input, 'letters', 4);
            otp.attach(input, 'letters', 4);

            expect(input.__twOtp).toBe(handlers);
            expect(input.__twOtpState).toEqual({ characters: 'letters', length: 4 });
        });

        test('sync re-marks the active slot after the value changed from .NET', () => {
            const { input, slots } = build(4, '123');
            otp.attach(input, 'digits', 4);
            input.focus();

            input.value = '';
            input.setSelectionRange(0, 0);
            otp.sync(input);

            expect(active(slots)).toEqual(['caret', null, null, null]);
        });

        test('detach removes the listeners', () => {
            const { input } = build();
            otp.attach(input, 'digits', 6);

            otp.detach(input);
            type(input, 'ab');

            expect(input.value).toBe('ab');
            expect(input.__twOtp).toBeUndefined();
            expect(input.__twOtpState).toBeUndefined();
        });

        test('tolerates a missing element', () => {
            expect(() => otp.attach(null, 'digits', 6)).not.toThrow();
            expect(() => otp.update(null, 'digits', 6)).not.toThrow();
            expect(() => otp.sync(null)).not.toThrow();
            expect(() => otp.detach(null)).not.toThrow();
        });
    });
});
