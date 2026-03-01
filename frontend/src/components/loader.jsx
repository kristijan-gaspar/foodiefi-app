import css from "@components/loader.module.css";
import {LoaderCircle} from "lucide-react";

const Loader = () => {
  return (
    <LoaderCircle width="min(20vmin, 100%)" height="min(20vmin, 100%)" className={css.spinner}/>
  )
}

export default Loader
