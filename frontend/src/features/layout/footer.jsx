import css from "@features/layout/footer.module.css"
import clsx from "clsx";
import {NavLink} from "react-router";

const getActiveClassName = ({isActive}) => clsx(isActive && css.active)

const Footer = () => {
  return (
    <footer className={css.footer}>
      <NavLink to={"/privacy"} className={getActiveClassName}>Privacy Policy</NavLink>
      <NavLink to={"/disclaimer"} className={getActiveClassName}>Disclaimer</NavLink>
      <NavLink to={"/terms"} className={getActiveClassName}>Terms & Conditions</NavLink>
      <em className={css.copyright}>
        © Kiki i ekipa - 2025
      </em>
    </footer>
  )
}

export default Footer
