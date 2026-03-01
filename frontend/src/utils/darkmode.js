const LS_KEY_DARKMODE = 'isDarkMode';

const CLASSNAME_DARKMODE = 'dark'

export const isDarkMode = () => localStorage.getItem(LS_KEY_DARKMODE) === 'true'

export const handleDarkMode = () => {
  if(isDarkMode()){
    document.querySelector('body').classList.add(CLASSNAME_DARKMODE);
    return;
  }
  document.querySelector('body').classList.remove(CLASSNAME_DARKMODE)
}

export const toggleDarkMode = () => {
  localStorage.setItem(LS_KEY_DARKMODE, `${!isDarkMode()}`)
  handleDarkMode();
}
