// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import { ThemeSwitcherButtonElement, optionsFromDocument } from "theme-switcher";

document.addEventListener('DOMContentLoaded', function () {
    ThemeSwitcherButtonElement.configure(optionsFromDocument());
    customElements.define('theme-switcher', ThemeSwitcherButtonElement);
});

