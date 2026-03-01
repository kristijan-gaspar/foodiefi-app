import css from "@components/four-zero-four.module.css";
import {Link} from "react-router";
import {HeartCrack} from "lucide-react";

const FourZeroFour = () => {
  return (
    <div className={css.fourZeroFour}>
      <HeartCrack height="4em" width="4em"/>
      <h2>Someone ate our page</h2>
      <h1>404</h1>
      <Link to="/" className={css.link}>Home</Link>
    </div>
  )
}

export default FourZeroFour
