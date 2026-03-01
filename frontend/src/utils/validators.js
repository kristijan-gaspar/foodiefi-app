export const getErrorEmail = (email) => {
  const regex = /^(?!\.)(?!.*\.\.)([a-z0-9_'+\-\.]*)[a-z0-9_+-]@([a-z0-9][a-z0-9\-]*\.)+[a-z]{2,}$/i;

  if(!regex.test(email)){
    return 'Must be a valid email address'
  }
};

export const getErrorEndsWith = (text, ends) => {
  if(!text.endsWith(ends)){
    return `Must end with ${ends}`
  }
}

export const getErrorMinLength = (text, length) => {
  if(text.trim() !== text){
    return 'Can not start or end with a space'
  }
  if(text.length < length){
    return `Must be at least ${length} characters long`
  }
}
