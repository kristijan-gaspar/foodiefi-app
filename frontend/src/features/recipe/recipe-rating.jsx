import useFetch from "@/hooks/use-fetch.js";
import css from "@features/recipe/recipe-rating.module.css"
import {useState} from "react";
import {Star} from "lucide-react";
import clsx from "clsx";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";

const STARS = [1,2,3,4,5]

const RecipeRating = ({rating: propertyRating, id: propertyId}) => {
  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)
  const doFetch = useFetch();
  const [rating, setRating] = useState(propertyRating || 0);
  const [isLoading, setIsLoading] = useState(false);

  const doRate = async (event, rating) => {
    event.preventDefault();
    event.stopPropagation();
    if (isLoading || !isLoggedIn) {
      return false;
    }
    setIsLoading(true)
    const response = await doFetch(
      `/api/recipe/${propertyId}/rate`,
      {method: 'POST', values: {score: rating}}
    );
    console.log('response.data', response.data);
    if (response?.success && response?.data?.success) {
      setRating(rating)
    }
    setIsLoading(false)
  };

  return (
    <div className={css.rating}>
      {STARS.map((star) => {
        let fillClass

        if(star <= rating){
          fillClass = css.filled
        }else if (star <= Math.ceil(rating)) {
          fillClass = css.half
        }

        return <Star onClick={(event) => doRate(event, star)} key={star} className={clsx(css.star, fillClass)}/>
      })}
    </div>
  )
}

export default RecipeRating
