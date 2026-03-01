import clsx from "clsx";
import css from "@components/button.module.css";
import {LoaderCircle} from "lucide-react";

const Button = ({
                  children,
                  color,
                  loading,
  className,
                  ...properties
                }) => {

  let buttonColor;

  if (color === 'primary') {
    buttonColor = css.primary
  }

  if (color === 'danger') {
    buttonColor = css.danger
  }

  return (
    <button className={clsx(css.button, buttonColor, loading && css.loading, className)} {...properties}>
      {loading ? <LoaderCircle className={css.loader}/> : children}
    </button>
  )
}

export default Button
