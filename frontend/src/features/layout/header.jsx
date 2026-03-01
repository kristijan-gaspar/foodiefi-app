import css from "@features/layout/header.module.css"
import clsx from "clsx";
import {NavLink} from "react-router";
import {LogOut, Moon, Sun} from "lucide-react";
import {isDarkMode, toggleDarkMode} from "@utils/darkmode.js";
import {useState} from "react";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";
import useLogout from "@/hooks/use-logout.js";

const getActiveClassName = ({isActive}) => clsx(isActive && css.active)

const Header = () => {
  const doLogout = useLogout();
  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)

  const [, setDarkModeClicked] = useState(0);

  const onClickDarkMode = () => {
    toggleDarkMode();
    setDarkModeClicked((previousState) => previousState + 1)
  }

  return (
    <nav className={css.header}>
      <div className={css.title}>
        <NavLink to="/" className={getActiveClassName}>FoodieFi</NavLink>
      </div>
      <div className={css.right}>
        {isLoggedIn ? (
          <>
            <NavLink to="/profile" className={getActiveClassName}>Profile</NavLink>
            <button className={css.button} onClick={() => doLogout()}>
              <LogOut height='1em' width='1em'/>
            </button>
          </>
        ) : (
          <>
            <NavLink to="/register" className={getActiveClassName}>Register</NavLink>
            <NavLink to="/login" className={getActiveClassName}>Login</NavLink>
          </>
        )}
        <button className={clsx(css.button, css.darkMode)} onClick={onClickDarkMode}>
          {isDarkMode() ? (
            <Sun height='1em' width='1em'/>
          ) : (
            <Moon height='1em' width='1em'/>
          )}
        </button>
      </div>
    </nav>
  )
}

export default Header
