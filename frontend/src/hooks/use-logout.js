import {useDispatch} from "react-redux";
import {logout} from "@features/auth/slice.js";
import {LS_KEY_TOKEN} from "@features/auth/user-loader.jsx";

const useLogout = () => {
  const dispatch = useDispatch()

  return () => {
    localStorage.setItem(LS_KEY_TOKEN, '');
    dispatch(logout())
  };

};


export default useLogout;
