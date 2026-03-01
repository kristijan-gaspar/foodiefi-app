import useFetch from "@/hooks/use-fetch.js";
import css from "@features/recipe/recipe-like.module.css"
import {useState} from "react";
import {Heart} from "lucide-react";
import clsx from "clsx";
import Button from "@components/button.jsx";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";

const RecipeLike = ({isLiked: propertyIsLiked, id: propertyId, className, onClick}) => {
  const doFetch = useFetch();
  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)
  const [isLiked, setIsLiked] = useState(propertyIsLiked || false);
  const [isLoadingLiked, setIsLoadingLiked] = useState(false);

  const toggleLike = async (event) => {
    event.preventDefault();
    event.stopPropagation();
    if (isLoadingLiked) {
      return false;
    }
    setIsLoadingLiked(true)
    const response = await doFetch(
      `/api/recipe/${propertyId}/like`,
      {method: isLiked ? 'DELETE' : 'POST'}
    );
    console.log('response.data', response.data.success);
    if (response?.success && response?.data?.success) {
      setIsLiked(!isLiked)
    }
    setIsLoadingLiked(false)
    if(typeof onClick === "function"){
      onClick(response?.data?.numberOfLikes || 0)
    }
  }

  if(!isLoggedIn){
    return;
  }

  return (
    <Button loading={isLoadingLiked} className={clsx(css.like, isLiked && css.liked, className)} onClick={toggleLike}>
      <Heart/>
    </Button>
  )
}

export default RecipeLike
